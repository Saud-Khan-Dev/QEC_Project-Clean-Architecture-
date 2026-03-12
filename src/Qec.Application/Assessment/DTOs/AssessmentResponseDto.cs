using Qec.Domain.Enums.Assessment;

namespace Qec.Application.Assessment.DTOs;

public record AssessmentResponseDto(
    int Id,
    string AssessmentTitle,
    int BaseMarks,
    Category Category
    );