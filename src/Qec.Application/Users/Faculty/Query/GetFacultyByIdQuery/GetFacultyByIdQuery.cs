using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Faculty.Query.GetFacultyByIdQuery;

public record GetFacultyByIdQuery(int OrganizationId, int FacultyId) : IRequest<Result<AcademicPersonResponse>>;