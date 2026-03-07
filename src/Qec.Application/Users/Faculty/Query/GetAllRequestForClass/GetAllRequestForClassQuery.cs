using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;

namespace Qec.Application.Users.Faculty.Query.GetAllRequestForClass;

public record GetAllRequestForClassQuery(int OrganizationId, int ClassId) : IRequest<Result<List<AllRequestsForClassResponseDto>>>;