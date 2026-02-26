using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Class.Query.GetAllClassByFacultyId;

public record GetAllClassByFacultyIdQuery(
  int FacultyId, int OrganizationId
  ) : IRequest<Result<List<ClassResponseDto>>>;