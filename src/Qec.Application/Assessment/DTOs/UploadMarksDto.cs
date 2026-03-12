namespace Qec.Application.Assessment.DTOs;

public record UploadMarksDto(
    int OrganizationId,
    int ClassId,
    int AssessmentId,
    IList<StudentMarkDto> StudentMarkDtos
    );

public record StudentMarkDto(
int StudentId,
int ObtainedMarks
);