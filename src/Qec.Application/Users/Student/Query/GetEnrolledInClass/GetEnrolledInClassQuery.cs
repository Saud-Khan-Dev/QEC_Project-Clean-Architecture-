using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Query.GetEnrolledInClass;

public record GetEnrolledInClassQuery(int OrganizationId, int UserId) : IRequest<Result<List<EnrollmentDto>>>;