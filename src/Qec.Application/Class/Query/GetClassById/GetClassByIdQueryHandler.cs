using System.Text.Json;
using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Query.GetClassById;

public class GetClassByIdQueryHandler(IClassRepository classRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<GetClassByIdQuery, Result<ClassResponseDto>>
{
  public async Task<Result<ClassResponseDto>> Handle(GetClassByIdQuery request, CancellationToken cancellationToken)
  {

    var cacheKey = $"organizaton:{request.OrganizationId}:class{request.ClassId}";
    var isClassExist = await cacheService.GetAsync(cacheKey, () => classRepository.GetClassById(request.OrganizationId, request.ClassId));
    if (isClassExist == null)
    {
      return Result<ClassResponseDto>.Error("No class found");
    }
    await cacheService.RemoveAsync(cacheKey, cancellationToken);

    return Result<ClassResponseDto>.Ok(mapper.Map<ClassResponseDto>(isClassExist));
  }
}