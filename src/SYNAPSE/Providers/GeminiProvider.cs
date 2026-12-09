using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;

namespace SYNAPSE.Providers;

public sealed class GeminiProvider : IAiProvider
{
  private readonly HttpClient _httpClient;
  private readonly GeminiOptions _options;
  private readonly ILogger<GeminiProvider> _logger;

  public string Name => AiProviderNames.Gemini;

  public GeminiProvider(
    HttpClient httpClient,
    IOptions<GeminiOptions> options,
    ILogger<GeminiProvider> logger)
  {
    _httpClient = httpClient;
    _options = options.Value;
    _logger = logger;
  }

  public async Task<AiResponse> GenerateAsync(string systemPrompt, IReadOnlyList<AiMessage> messages, CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);
    ArgumentNullException.ThrowIfNull(messages);

    if(messages.Count == 0)
      throw new ArgumentException("At least one message is required.", nameof(messages));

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

      generationConfig = new
      {
        maxOutputTokens = _options.MaxOutputTokens,
        candidateCount = 1
      }
    };

    var model = Uri.EscapeDataString(_options.Model);

    using var request = new HttpRequestMessage(HttpMethod.Post, $"models/{model}:generateContent");

    request.Headers.Add("x-goog-api-key", _options.ApiKey);

    request.Content = JsonContent.Create(payload);

    _logger.LogInformation("Sending request to {Provider}, model {Model}", Name, _options.Model);

    using var response = await _httpClient.SendAsync(request, cancellationToken);

    var json = await response.Content.ReadAsStringAsync(cancellationToken);

    if(!response.IsSuccessStatusCode)
    {
      _logger.LogError("Gemini request failed: HTTP {StatusCode}\n{ResponseBody}", (int)response.StatusCode, json);

      throw new HttpRequestException($"Gemini request failed: {response.StatusCode}", null, response.StatusCode);
    }

    var result = ParseResponse(json);

    _logger.LogInformation(
      "Response received: Input={InputTokens}, " +
      "Output={OutputTokens}, Total={TotalTokens}",
      result.InputTokens,
      result.OutputTokens,
      result.TotalTokens);

    return result;
  }

  private AiResponse ParseResponse(string json)
  {
    using var document = JsonDocument.Parse(json);

    var root = document.RootElement;

    if(!root.TryGetProperty("candidates", out var candidates) || candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0)
    {
      var reason = "Unknown";

      if(root.TryGetProperty("promptFeedback", out var feedback) && feedback.TryGetProperty("blockReason", out var blockReason))
        reason = blockReason.GetString() ?? reason;

      throw new InvalidOperationException($"Gemini returned no candidates. Reason: {reason}");
    }

    var candidate = candidates[0];

    if(candidate.TryGetProperty("finishReason", out var finishReason))
    {
      var reason = finishReason.GetString();

      if(reason != "STOP")
        throw new InvalidOperationException($"Gemini response finished with reason: {reason}");
    }

    var textParts = new List<string>();

    if(candidate.TryGetProperty("content", out var content) && content.TryGetProperty("parts", out var parts))
    {
      foreach(var part in parts.EnumerateArray())
      {
        // Do not forward thought summaries.
        if(part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True)
          continue;

        if(part.TryGetProperty("text", out var text))
        {
          var value = text.GetString();

          if(!string.IsNullOrWhiteSpace(value))
            textParts.Add(value);
        }
      }
    }

    var responseText = string.Join(Environment.NewLine, textParts);

    if(string.IsNullOrWhiteSpace(responseText))
      throw new InvalidOperationException("Gemini did not return a text response.");

    int? inputTokens = null;
    int? outputTokens = null;

    if(root.TryGetProperty("usageMetadata", out var usage) && usage.ValueKind == JsonValueKind.Object)
    {
      inputTokens = ReadTokenCount(usage, "promptTokenCount");

      var candidateTokens = ReadTokenCount(usage, "candidatesTokenCount");

      var thoughtTokens = ReadTokenCount(usage, "thoughtsTokenCount");

      if(candidateTokens.HasValue || thoughtTokens.HasValue)
        outputTokens = (candidateTokens ?? 0) + (thoughtTokens ?? 0);
    }

    var model = _options.Model;

    if(root.TryGetProperty("modelVersion", out var modelVersion))
      model = modelVersion.GetString() ?? model;

    return new AiResponse(responseText, model, inputTokens, outputTokens);
  }

  private static int? ReadTokenCount(JsonElement usage, string propertyName)
  {
    return usage.TryGetProperty(propertyName, out var value) &&
      value.ValueKind == JsonValueKind.Number &&
      value.TryGetInt32(out var count)
      ? count
      : null;
  }
}
