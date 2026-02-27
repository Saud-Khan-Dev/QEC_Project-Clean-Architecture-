using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Admin.Query.GetAdminById;

public record GetAdminByIdQuery(int OrganizationId, int AdminId) : IRequest<Result<AcademicPersonResponse>>;