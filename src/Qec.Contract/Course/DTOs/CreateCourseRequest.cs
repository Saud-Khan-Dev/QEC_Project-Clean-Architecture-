namespace Qec.Contract.Course.DTOs;

public record CreateCourseRequest(
    int OrganizationId,
    string CourseTitle,
    string Description,
    int LectureHours,
    int LabHours,
    int CreatedBy,
    bool IsElective,
    bool IsActive
    );