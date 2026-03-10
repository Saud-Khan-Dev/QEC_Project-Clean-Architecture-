namespace Qec.Application.Users.Student.DTOs;

public record EnrollmentDto(
    int Id,
    int OrganizationId,
    int ClassId,
    string ClassName,
    DateTime EnrolledAt,
    bool IsActive
);