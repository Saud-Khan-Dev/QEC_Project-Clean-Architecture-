using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Query.GetStudentById;

public record GetStudentByIdQuery(int OrganizationId, int StudentId) : IRequest<Result<StudentInformantionDto>>;