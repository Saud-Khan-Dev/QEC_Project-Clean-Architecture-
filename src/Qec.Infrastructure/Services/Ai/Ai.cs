using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Infrastructure.Configuration;

namespace Qec.Infrastructure.Services.Ai;

public class Ai(IOptions<AiSettings> options, HttpClient http) : IAiService
{
    public async Task<List<AiMcqResponseDto>> GenerateMcqWith(string fileContent, int questionNumbers, McqComplexityEnum mcqComplexityEnum)
    {
        var systemPrompt = $@"Generate {questionNumbers} Complexity Level {mcqComplexityEnum.ToString()} MCQs in JSON format. 
        Each object must have: Text, OptionA, OptionB, OptionC, OptionD, and CorrectOption. 
        CorrectOption must be a string: 'OptionA', 'OptionB', 'OptionC', or 'OptionD'.";
        string uri = options.Value.BaseUrl;
        var request = new
        {
            model = options.Value.ModelName,
            format = "json",
            stream = false,
            system = systemPrompt,
            prompt = $"Context: {fileContent}"
        };

        var response = await http.PostAsJsonAsync(uri, request);
        Console.WriteLine(JsonSerializer.Serialize(response));
        response.EnsureSuccessStatusCode();
        var mcqs = await response.Content.ReadFromJsonAsync<List<AiMcqResponseDto>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return mcqs ?? new List<AiMcqResponseDto>();
    }
}