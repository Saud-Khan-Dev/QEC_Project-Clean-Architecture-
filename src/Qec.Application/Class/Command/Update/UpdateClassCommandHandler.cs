using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Command.Update;

public class UpdateClassCommandHandler(IClassRepository classRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<UpdateClassCommand, Result<ClassResponseDto>>
{
  public async Task<Result<ClassResponseDto>> Handle(UpdateClassCommand request, CancellationToken cancellationToken)

  {
    var classData = new Domain.Entities.cs.Class(
      request.Dto.OrganizationId,
      request.Dto.ClassName,
      request.Dto.CreatedById
    );
    var updatedClass = await classRepository.UpdateClass(request.OrganizationId, request.ClassId, classData);

    if (updatedClass == null)
    {
      return Result<ClassResponseDto>.Error("Unable to Update the Data");
    }
    var cacheKey = $"organizaton:{request.OrganizationId}:class{request.ClassId}";
    await cacheService.RemoveAsync(cacheKey, cancellationToken);
    await classRepository.SaveChangesInClassTable();
    return Result<ClassResponseDto>.Ok(mapper.Map<ClassResponseDto>(updatedClass));
  }
}