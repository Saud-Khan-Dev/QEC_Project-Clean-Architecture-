namespace Qec.Contract.Assessment.DTOs;

public record UploadMarksRequest(
    int ClassId,
    int AssessmentId,
    IList<StudentMarkDto> StudentMarkDtos
    );

public record StudentMarkDto(
    int StudentId,
    double ObtainedMarks
);