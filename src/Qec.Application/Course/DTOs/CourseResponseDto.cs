
namespace Qec.Application.Course.DTOs;

public record CourseResponseDto(
    int Id,
    int OrganizationId,
    string CourseTitle,
    string Description,
    int LectureHours,
    int LabHours,
    int CreatedBy,
    bool IsElective,
    bool IsActive
);