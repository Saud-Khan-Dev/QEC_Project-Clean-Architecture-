using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Class.Command.Delete;

public class DeleteCommandHandler(IClassRepository classRepository) : IRequestHandler<DeleteCommand, Result<int>>
{
  public async Task<Result<int>> Handle(DeleteCommand request, CancellationToken cancellationToken)
  {
    var deleteClass = await classRepository.DeleteClass(request.OrganizationId, request.ClassId);
    if (deleteClass == null)
    {
      return Result<int>.Error("Unable to delete please provide correct parameters");
    }

    await classRepository.SaveChangesInClassTable();
    return Result<int>.Ok(deleteClass.Value);
  }
}