using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Command.Create;

public class CreateClassCommandHandler(IClassRepository classRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<CreateClassCommand, Result<ClassResponseDto>>
{
  public async Task<Result<ClassResponseDto>> Handle(CreateClassCommand request, CancellationToken cancellationToken)
  {
    var classEntity = new Domain.Entities.cs.Class(
        request.Dto.OrganizationId,
        request.Dto.ClassName,
        request.Dto.CreatedById
    );
    var newClass = await classRepository.AddClass(classEntity);
    await classRepository.SaveChangesInClassTable();
    await cacheService.RemoveAsync(CacheKeys.OrganizationClasses(request.Dto.OrganizationId));
    await cacheService.RemoveAsync(CacheKeys.Class(request.Dto.OrganizationId, newClass.Id));
    await cacheService.RemoveAsync(CacheKeys.FacultyClasses(request.Dto.OrganizationId, request.Dto.CreatedById));
    return Result<ClassResponseDto>.Ok(mapper.Map<ClassResponseDto>(newClass));
  }
}