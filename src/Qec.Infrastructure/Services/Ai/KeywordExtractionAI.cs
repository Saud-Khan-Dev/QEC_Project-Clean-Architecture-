using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Qec.Infrastructure.Configuration;

public class KeywordExtractionAI(
    IOptions<AiSettings> options,
    HttpClient http) : IKeywordExtractionAI
{
  public async Task<Dictionary<string, string>> ExtractKeywords(
      string text,
      List<string> keywords)
  {
    var systemPrompt = """
        You are an information extraction AI.

        You will receive:

        1. A document.
        2. A list of keywords.

        Your task is to extract ONLY the value corresponding to each keyword.

        Rules:

        - Return ONLY valid JSON.
        - Do not explain anything.
        - Do not use markdown.
        - Do not wrap the JSON in ```json.
        - Preserve the exact keyword names.
        - If a keyword is not found, return an empty string.


        """;

    var userPrompt = $"""
        Keywords:

        {JsonSerializer.Serialize(keywords)}

        Document:

        {text}
        """;

    var requestBody = new
    {
      model = options.Value.ModelName,
      messages = new object[]
        {
                new
                {
                    role = "system",
                    content = systemPrompt
                },
                new
                {
                    role = "user",
                    content = userPrompt
                }
        },
      temperature = 0.7
    };

    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        options.Value.BaseUrl);

    request.Headers.Authorization =
        new AuthenticationHeaderValue("Bearer", options.Value.Key);

    request.Content = JsonContent.Create(requestBody);

    var response = await http.SendAsync(request);

    if (!response.IsSuccessStatusCode)
    {
      var error = await response.Content.ReadAsStringAsync();
      throw new Exception($"AI API Error: {error}");
    }

    var responseString = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(responseString);

    var content = document
        .RootElement
        .GetProperty("choices")[0]
        .GetProperty("message")
        .GetProperty("content")
        .GetString();

    if (string.IsNullOrWhiteSpace(content))
      return [];

    var cleanedContent = content
        .Replace("```json", "")
        .Replace("```", "")
        .Trim();

    try
    {
      var result = JsonSerializer.Deserialize<Dictionary<string, string>>(
          cleanedContent,
          new JsonSerializerOptions
          {
            PropertyNameCaseInsensitive = true
          });

      return result ?? [];
    }
    catch (Exception ex)
    {
      throw new Exception(
          $"Failed to parse AI response.\n\nResponse:\n{cleanedContent}",
          ex);
    }
  }
}