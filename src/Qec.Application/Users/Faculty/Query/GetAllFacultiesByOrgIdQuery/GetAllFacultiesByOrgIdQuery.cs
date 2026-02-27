using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Faculty.Query.GetAllFacultiesByOrgIdQuery;

public record GetAllFacultiesByOrgIdQuery(int OrganizationId) : IRequest<Result<List<AcademicPersonResponse>>>;