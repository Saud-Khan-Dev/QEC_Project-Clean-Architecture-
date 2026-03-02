namespace Qec.Contract.Course.DTOs;

public record UpdateCourseRequest(
    string CourseTitle,
    string Description,
    int LectureHours,
    int LabHours,
    bool IsElective,
    bool IsActive
);