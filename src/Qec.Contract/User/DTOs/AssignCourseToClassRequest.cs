namespace Qec.Contract.User.DTOs;

public record AssignCourseToClassRequest
(
    int OrganizationId,
    int FacultyId,
    int CourseId,
    int ClassId
);