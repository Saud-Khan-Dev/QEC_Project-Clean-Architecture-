using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;

namespace Qec.Application.Users.Faculty.Query.GetAssignedCoursesToClass;

public record GetAssignedCoursesToClassQuery(int OrganizationId, int FacultyId):IRequest<Result<List<AssignedCourseToClassDto>>>;