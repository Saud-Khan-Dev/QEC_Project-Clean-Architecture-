using Qec.Domain.Enums.Roles;

namespace Qec.Application.Common.Interface.Token;

public record GenerateTokenParamter(
    int Id,
    int OrganizationId,
    string Email,
    Role Role
);