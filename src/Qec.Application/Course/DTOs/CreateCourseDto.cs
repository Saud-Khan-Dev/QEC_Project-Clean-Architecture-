namespace Qec.Application.Course.DTOs;

public record CreateCourseDto(
    int OrganizationId,
    string CourseTitle,
    string Description,
    int LectureHours,
    int LabHours,
    int CreatedBy,
    bool IsElective,
    bool IsActive
);