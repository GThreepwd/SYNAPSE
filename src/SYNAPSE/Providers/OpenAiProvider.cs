using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;

namespace SYNAPSE.Providers;

public sealed class OpenAiProvider : IAiProvider
{
  private readonly HttpClient _httpClient;
  private readonly OpenAiOptions _options;
  private readonly ILogger<OpenAiProvider> _logger;

  public string Name => AiProviderNames.OpenAI;

  public OpenAiProvider(
    HttpClient httpClient,
    IOptions<OpenAiOptions> options,
    ILogger<OpenAiProvider> logger)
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

    var payload = new Dictionary<string, object>
    {
      ["model"] = _options.Model,
      ["instructions"] = systemPrompt,
      ["max_output_tokens"] = _options.MaxOutputTokens,
      ["store"] = false,

      ["input"] = messages.Select(message => new
      {
        role = message.Role switch
        {
          AiRole.User => "user",
          AiRole.Assistant => "assistant",

          _ => throw new ArgumentOutOfRangeException(
            nameof(message.Role))
        },

        content = message.Content
      }).ToArray()
    };

    var effort = _options.ReasoningEffort?.Trim().ToLowerInvariant();
    if(!string.IsNullOrEmpty(effort))
    {
      // Die verfügbaren Stufen hängen vom gewählten Modell ab.
      if(effort is not ("none" or "minimal" or "low" or "medium" or "high" or "xhigh" or "max") ||
         (_options.Model.StartsWith("gpt-6.3-astra", StringComparison.OrdinalIgnoreCase) &&
          effort is "none" or "minimal"))
        throw new ArgumentException($"Ungültiger Wert für OpenAI:ReasoningEffort für {_options.Model}: {effort}");

      payload["reasoning"] = new { effort };
    }

    using var request = new HttpRequestMessage(HttpMethod.Post, "responses");

    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

    request.Content = JsonContent.Create(payload);

    _logger.LogInformation("Sending request to {Provider}, model {Model}, ReasoningEffort={Effort}",
      Name, _options.Model, string.IsNullOrEmpty(effort) ? "default" : effort);

    using var response = await _httpClient.SendAsync(request, cancellationToken);

    var json = await response.Content.ReadAsStringAsync(cancellationToken);

    if(!response.IsSuccessStatusCode)
    {
      _logger.LogError("OpenAI request failed: HTTP {StatusCode}\n{ResponseBody}", (int)response.StatusCode, json);

      throw new HttpRequestException($"OpenAI request failed: {response.StatusCode}", null, response.StatusCode);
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

    var status = root.GetProperty("status").GetString();

    if(status != "completed")
    {
      var reason = "Unknown";

      if(root.TryGetProperty("incomplete_details", out var details) &&
        details.ValueKind == JsonValueKind.Object &&
        details.TryGetProperty("reason", out var value))
      {
        reason = value.GetString() ?? reason;
      }

      throw new InvalidOperationException($"OpenAI response status: {status}, reason: {reason}");
    }

    var textParts = new List<string>();

    foreach(var item in root.GetProperty("output").EnumerateArray())
    {
      if(item.GetProperty("type").GetString() != "message")
        continue;

      foreach(var content in item.GetProperty("content").EnumerateArray())
      {
        if(content.GetProperty("type").GetString() == "output_text")
        {
          var text = content.GetProperty("text").GetString();

          if(!string.IsNullOrWhiteSpace(text))
            textParts.Add(text);
        }
      }
    }

    var responseText = string.Join(Environment.NewLine, textParts);

    if(string.IsNullOrWhiteSpace(responseText))
      throw new InvalidOperationException("OpenAI did not return a text response.");

    int? inputTokens = null;
    int? outputTokens = null;

    if(root.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object)
    {
      inputTokens = ReadTokenCount(usage, "input_tokens");
      outputTokens = ReadTokenCount(usage, "output_tokens");
    }

    var model = root.GetProperty("model").GetString() ?? _options.Model;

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
