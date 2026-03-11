using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;

namespace Qec.Application.Users.Faculty.Query.GetEnrolledStudentInClass;

public record GetEnrolledStudentInClassQuery(int OrganizationId, int ClassId) : IRequest<Result<List<EnrolledStudentDto>>>;