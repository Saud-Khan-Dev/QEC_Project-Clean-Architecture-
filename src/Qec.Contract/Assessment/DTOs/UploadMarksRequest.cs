namespace Qec.Contract.Assessment.DTOs;

public record UploadMarksRequest(
    int OrganizationId,
    int ClassId,
    int AssessmentId,
    IList<StudentMarkDto> StudentMarkDtos
    );

public record StudentMarkDto(
    int StudentId,
    int ObtainedMarks
);