using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Command.Delete;

public class DeleteCommandHandler(IClassRepository classRepository, ICacheService cacheService) : IRequestHandler<DeleteCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeleteCommand request, CancellationToken cancellationToken)
  {
    var deleteClass = await classRepository.DeleteClass(request.OrganizationId, request.ClassId);
    if (!deleteClass)
    {
      return Result<bool>.Error("Unable to delete please provide correct parameters");
    }
    await classRepository.SaveChangesInClassTable();
    var cacheKey = $"organizaton:{request.OrganizationId}::class{request.ClassId}";
    await cacheService.RemoveAsync(cacheKey,cancellationToken);
    return Result<bool>.Ok(true);
  }
}