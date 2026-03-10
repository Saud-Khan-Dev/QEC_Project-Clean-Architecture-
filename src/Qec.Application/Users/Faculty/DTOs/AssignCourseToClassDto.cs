namespace Qec.Application.Users.Faculty.DTOs;

public record AssignCourseToClassDto(
    int OrganizationId,
    int FacultyId,
    int CourseId,
    int ClassId
    );