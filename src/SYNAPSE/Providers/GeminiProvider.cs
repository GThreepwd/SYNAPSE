using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;

using System.Net.Http.Json;
using System.Text.Json;

namespace SYNAPSE.Providers;

/// <summary>Erzeugt Textantworten über die Gemini REST API und erfasst deren Abbruchgrund und Tokenverbrauch.</summary>
public sealed class GeminiProvider : IAiProvider
{
  private readonly HttpClient _httpClient;
  private readonly GeminiOptions _options;
  private readonly ILogger<GeminiProvider> _logger;

  /// <summary>Technischer Name des Providers.</summary>
  public string Name => AiProviderNames.Gemini;

  /// <summary>Initialisiert HTTP-Client, Konfiguration und Protokollierung.</summary>
  public GeminiProvider(
    HttpClient httpClient,
    IOptions<GeminiOptions> options,
    ILogger<GeminiProvider> logger)
  {
    _httpClient = httpClient;
    _options = options.Value;
    _logger = logger;
  }

  /// <summary>Sendet den System-Prompt und Gesprächsverlauf. Bei MAX_TOKENS wird auch eine leere Teilantwort zurückgegeben.</summary>
  /// <param name="systemPrompt">Anweisungen für das Modell.</param>
  /// <param name="messages">Bisheriger Gesprächsverlauf.</param>
  /// <param name="cancellationToken">Ermöglicht den Abbruch der Anfrage.</param>
  /// <returns>Antwort inklusive Abschlussstatus und verfügbarer Tokenstatistik.</returns>
  public async Task<AiResponse> GenerateAsync(string systemPrompt, IReadOnlyList<AiMessage> messages, CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);
    ArgumentNullException.ThrowIfNull(messages);

    if(messages.Count == 0)
      throw new ArgumentException("At least one message is required.", nameof(messages));

    var generationConfig = new Dictionary<string, object>
    {
      ["maxOutputTokens"] = _options.MaxOutputTokens,
      ["candidateCount"] = 1
    };

    // Nur bei expliziter Konfiguration senden, da nicht jedes Modell diese Option unterstützt.
    if(!string.IsNullOrWhiteSpace(_options.ThinkingLevel))
    {
      var level = _options.ThinkingLevel.Trim().ToUpperInvariant();
      if(level is not ("MINIMAL" or "LOW" or "MEDIUM" or "HIGH"))
        throw new ArgumentException("Ungültiger Gemini ThinkingLevel.");

      generationConfig["thinkingConfig"] = new { thinkingLevel = level };
    }

    var payload = new
    {
      systemInstruction = new
      {
        parts = new[]
        {
          new { text = systemPrompt }
        }
      },

      contents = messages.Select(message => new
      {
        role = message.Role switch
        {
          AiRole.User => "user",
          AiRole.Assistant => "model",

          _ => throw new ArgumentOutOfRangeException(nameof(message.Role))
        },

        parts = new[]
        {
          new { text = message.Content }
        }

      }).ToArray(),

      generationConfig
    };

    var model = Uri.EscapeDataString(_options.Model);

    if(_options.MaxContinuations < 0)
      throw new ArgumentOutOfRangeException(nameof(GeminiOptions.MaxContinuations));

    var seen = new HashSet<string>(StringComparer.Ordinal);
    var text = new System.Text.StringBuilder();
    int? input = 0, output = 0, visible = 0, thinking = 0, total = 0;
    string? token = null;

    // MaxOutputTokens gilt kumulativ. Der ursprüngliche Verlauf bleibt unverändert.
    while(true)
    {
      cancellationToken.ThrowIfCancellationRequested();
      object body = token is null ? payload : new
      {
        payload.systemInstruction,
        payload.contents,
        payload.generationConfig,
        continuationToken = token
      };

      var json = await SendSegmentAsync(model, body, cancellationToken);
      var part = ParseSegment(json);
      text.Append(part.Text);
      checked
      {
        input += part.Input;
        output += part.Output;
        total += part.Total;
        visible += part.Visible;
        thinking += part.Thinking;
      }

      _logger.LogInformation(
        "Gemini segment {Segment}: Finish={Reason}, Input={Input}, Visible={Visible}, Thinking={Thinking}, Output={Output}, Total={Total}",
        seen.Count + 1, part.Reason, part.Input, part.Visible, part.Thinking, part.Output, part.Total);

      var reason = part.Reason;

      if(reason == "CONTINUATION" && _options.AutoContinuation)
      {
        token = part.Token;

        if(seen.Count >= _options.MaxContinuations)
          _logger.LogWarning("Gemini MaxContinuations reached: {Limit}", _options.MaxContinuations);
        else if(output >= _options.MaxOutputTokens)
          _logger.LogWarning("Gemini output budget exhausted");
        else if(string.IsNullOrWhiteSpace(token) || !seen.Add(token))
          _logger.LogWarning("Missing or repeated Gemini continuation token");
        else
          continue;
      }

      var answer = text.ToString();

      if(reason == "STOP" && string.IsNullOrWhiteSpace(answer))
        reason = "EMPTY_RESPONSE";

      var result = new AiResponse(answer, part.Model, input, output)
      {
        FinishReason = reason,
        VisibleOutputTokens = visible,
        ThinkingTokens = thinking,
        ReportedTotalTokens = total
      };
      if(!result.IsComplete)
        _logger.LogWarning("Gemini returned an incomplete response: {FinishReason}", reason);
      return result;
    }
  }

  private async Task<string> SendSegmentAsync(string model, object body, CancellationToken cancellationToken)
  {
    using var request = new HttpRequestMessage(HttpMethod.Post, $"models/{model}:generateContent");

    request.Headers.Add("x-goog-api-key", _options.ApiKey);

    request.Content = JsonContent.Create(body);

    _logger.LogInformation("Sending request to {Provider}, model {Model}", Name, _options.Model);

    using var response = await _httpClient.SendAsync(request, cancellationToken);

    var json = await response.Content.ReadAsStringAsync(cancellationToken);

    if(!response.IsSuccessStatusCode)
    {
      _logger.LogError("Gemini request failed: HTTP {StatusCode}", (int)response.StatusCode);

      throw new HttpRequestException($"Gemini request failed: {response.StatusCode}", null, response.StatusCode);
    }

    return json;
  }

  private sealed record Segment(string Text, string Model, string Reason, string? Token,
    int? Input, int? Output, int? Visible, int? Thinking, int? Total);

  private Segment ParseSegment(string json)
  {
    using var document = JsonDocument.Parse(json);
    var root = document.RootElement;
    string? token = root.TryGetProperty("continuationToken", out var continuation) &&
      continuation.ValueKind == JsonValueKind.String ? continuation.GetString() : null;
    int? inputTokens = null, visibleTokens = null, thoughtTokens = null, totalTokens = null;

    if(root.TryGetProperty("usageMetadata", out var usage) && usage.ValueKind == JsonValueKind.Object)
    {
      inputTokens = ReadTokenCount(usage, "promptTokenCount");
      visibleTokens = ReadTokenCount(usage, "candidatesTokenCount");
      thoughtTokens = ReadTokenCount(usage, "thoughtsTokenCount");
      totalTokens = ReadTokenCount(usage, "totalTokenCount");
    }

    var reason = "NO_CANDIDATE";
    var textParts = new List<string>();
    if(root.TryGetProperty("candidates", out var candidates) &&
       candidates.ValueKind == JsonValueKind.Array && candidates.GetArrayLength() > 0)
    {
      var candidate = candidates[0];

      if(candidate.TryGetProperty("continuationToken", out var next) && next.ValueKind == JsonValueKind.String)
        token = next.GetString();

      reason = candidate.TryGetProperty("finishReason", out var finishReason)
        ? finishReason.GetString() ?? "UNKNOWN" : "UNKNOWN";

      if(candidate.TryGetProperty("content", out var content) &&
         content.ValueKind == JsonValueKind.Object && content.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array)
      {
        foreach(var part in parts.EnumerateArray())
        {
          if(part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True)
            continue;
          if(part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
            textParts.Add(text.GetString() ?? string.Empty);
        }
      }
    }
    else if(root.TryGetProperty("promptFeedback", out var feedback) &&
            feedback.TryGetProperty("blockReason", out var blockReason))
      reason = blockReason.GetString() ?? reason;

    // Der Gesamtwert der API ist massgebend, sofern keine widersprüchlichen Angaben vorliegen.
    int? outputTokens = null;
    if(totalTokens.HasValue && inputTokens.HasValue && totalTokens.Value >= inputTokens.Value)
      outputTokens = totalTokens.Value - inputTokens.Value;
    else if(visibleTokens.HasValue && (thoughtTokens.HasValue || reason == "STOP"))
      outputTokens = checked(visibleTokens.Value + (thoughtTokens ?? 0));
    else if(thoughtTokens.HasValue && reason == "MAX_TOKENS" && textParts.Count == 0)
      outputTokens = null; // Ohne Gesamtwert bleibt ein fehlender Kandidatenzähler unbekannt.

    // Manche reinen Denksegmente enthalten keinen sichtbaren Zähler.
    if(outputTokens.HasValue && outputTokens == thoughtTokens && textParts.All(string.IsNullOrEmpty))
      visibleTokens ??= 0;
    if(outputTokens.HasValue && outputTokens == visibleTokens)
      thoughtTokens ??= 0;

    var model = root.TryGetProperty("modelVersion", out var modelVersion)
      ? modelVersion.GetString() ?? _options.Model : _options.Model;

    return new Segment(string.Concat(textParts), model, reason, token,
      inputTokens, outputTokens, visibleTokens, thoughtTokens, totalTokens);
  }

  /// <summary>Liest einen nichtnegativen Tokenzähler oder liefert null bei fehlenden Angaben.</summary>
  private static int? ReadTokenCount(JsonElement usage, string propertyName)
  {
    return usage.TryGetProperty(propertyName, out var value) &&
      value.ValueKind == JsonValueKind.Number &&
      value.TryGetInt32(out var count) && count >= 0
      ? count
      : null;
  }
}
