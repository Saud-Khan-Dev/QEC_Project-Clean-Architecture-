using Qec.Domain.Enums.Assessment;

namespace Qec.Application.Assessment.DTOs;

public record AiMcqResponseDto(
        string Text,
        string OptionA,
        string OptionB,
        string OptionC,
        string OptionD,
        OptionType CorrectOption
    );