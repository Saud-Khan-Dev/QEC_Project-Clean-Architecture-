namespace Qec.Application.Course.DTOs;

public record UpdateCourseDto(
    string CourseTitle,
    string Description,
    int LectureHours,
    int LabHours,
    bool IsElective,
    bool IsActive
);