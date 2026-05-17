namespace Qec.Contract.Assessment.DTOs;

public record CreateAssessmentRequest(
    string AssessmentTitle,
    string? AssignmentTemplateQuestions,
    int BaseMarks,
    int FacultyId,
    int OrganizationId,
    int ClassId,
    string Category
);