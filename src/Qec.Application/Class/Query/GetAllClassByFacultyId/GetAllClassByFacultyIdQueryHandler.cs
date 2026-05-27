using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Query.GetAllClassByFacultyId;

public class GetAllClassByFacultyIdQueryHandler(IClassRepository classRepository, ICacheService cacheService, IMapper mapper) : IRequestHandler<GetAllClassByFacultyIdQuery, Result<List<ClassResponseDto>>>
{
  public async Task<Result<List<ClassResponseDto>>> Handle(GetAllClassByFacultyIdQuery request, CancellationToken cancellationToken)
  {
    var cacheKey = $"organizaton:{request.OrganizationId}:faccultyId:{request.FacultyId}:classes";

    var classes = await cacheService.GetAsync(cacheKey, () => classRepository.GetAllClassesByFacultyId(request.OrganizationId, request.FacultyId));
    if (!classes.Any())
    {
      return Result<List<ClassResponseDto>>.Error("No classes created yet");
    }
    return Result<List<ClassResponseDto>>.Ok(mapper.Map<List<ClassResponseDto>>(classes));
  }
}