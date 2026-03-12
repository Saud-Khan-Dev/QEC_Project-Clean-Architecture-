using Qec.Domain.Enums.Assessment;

namespace Qec.Application.Assessment.DTOs;

public record CreateAssessmentDto(
    string AssessmentTitle,
    int BaseMarks,
    int FacultyId,
    int OrganizationId,
    int ClassId,
    Category Category
);