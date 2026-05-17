using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Infrastructure.Configuration;

namespace Qec.Infrastructure.Services.Ai;

public class Ai(IOptions<AiSettings> options, HttpClient http) : IAiService
{
    public async Task<List<AiMcqResponseDto>> GenerateMcqWith(
    string fileContent,
    int questionNumbers,
    McqComplexityEnum mcqComplexityEnum)
    {
        var systemPrompt = $@"
Generate {questionNumbers} {mcqComplexityEnum} level MCQs in JSON format.

Each object must include:
- Text
- OptionA
- OptionB
- OptionC
- OptionD
- CorrectOption

Rules:
- CorrectOption must ONLY be one of the following exact strings:
  'A', 'B', 'C', or 'D'
- Do NOT include the answer text or sentence in CorrectOption
- Return ONLY a valid JSON array
- Do NOT include any explanation or extra text
";

        var requestBody = new
        {
            model = options.Value.ModelName,
            messages = new[]
            {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = fileContent }
        },
            temperature = 0.7
        };

        var request = new HttpRequestMessage(HttpMethod.Post, options.Value.BaseUrl);

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.Value.Key);

        request.Content = JsonContent.Create(requestBody);

        var response = await http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Groq API Error: {error}");
        }

        var responseString = await response.Content.ReadAsStringAsync();


        using var doc = JsonDocument.Parse(responseString);

        var content = doc
            .RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();


        var cleanedContent = content!
            .Trim()
            .Replace("```json", "")
            .Replace("```", "")
            .Trim();
        var mcqs =

         JsonSerializer.Deserialize<List<AiMcqResponseDto>>(cleanedContent!,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            });

        return mcqs ?? new List<AiMcqResponseDto>();
    }

    public async Task<int> GetTheSimilarityScoreOfAssignment(string assignmentContent, string relatedQuestionsToAssignment)
    {
        var systemPrompt = $@"
You are an academic assignment evaluator.

Your task is to compare:

1. The assignment question/topic
2. The student's submitted assignment content

You must determine how relevant and semantically similar the submitted assignment is to the assignment question.

Scoring Rules:
- Return an INTEGER score ONLY from 0 to 100.
- 100 means the assignment perfectly answers the question.
- 0 means completely unrelated.
- Consider:
  - topic relevance
  - semantic meaning
  - correctness
  - completeness
  - contextual alignment
- Ignore grammar mistakes and spelling mistakes unless they change meaning.
- Do NOT explain anything.
- Do NOT return JSON.
- Do NOT return markdown.
- Do NOT return text.
- Output ONLY a single integer.

Assignment Question:
{relatedQuestionsToAssignment}
";
        var requestBody = new
        {
            model = options.Value.ModelName,
            messages = new[]
     {
        new
        {
            role = "system",
            content = systemPrompt
        },
        new
        {
            role = "user",
            content = assignmentContent
        }
    },
            temperature = 0.1
        };

        var request = new HttpRequestMessage(HttpMethod.Post, options.Value.BaseUrl);

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.Value.Key);

        request.Content = JsonContent.Create(requestBody);
        
        var response = await http.SendAsync(request);

        var result = await response.Content.ReadAsStringAsync();

        var json = JsonDocument.Parse(result);

        var content =
            json.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

        if (!int.TryParse(content?.Trim(), out int score))
        {
            throw new Exception("Invalid similarity score returned from AI.");
        }

        return Math.Clamp(score, 0, 100);
    }
}

