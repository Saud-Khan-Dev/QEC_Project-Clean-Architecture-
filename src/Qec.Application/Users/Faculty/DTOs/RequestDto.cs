namespace Qec.Application.Users.Faculty.DTOs;

public record RequestDto(
    int OrganizationId,
    int StudentId,
    int ReqId,
    int ClassId
);