using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Course.Command.DeleteCourse;

public class DeleteCourseCommandHandler(IOrganizationRepository organizationRepository, ICourseRepository courseRepository, ICacheService cacheService) : IRequestHandler<DeleteCourseCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("Organization Not Found");
    }

    var response = await courseRepository.DeleteCourse(request.OrganizationId, request.CourseId);
    if (!response)
    {
      return Result<bool>.Error("Unabel to Delete Course");
    }
    var cacheKey = $"organizaton:{request.OrganizationId}:course{request.CourseId}";
    await cacheService.RemoveAsync(cacheKey, cancellationToken);

    await courseRepository.SaveCourseInTable();
    return Result<bool>.Ok(response);
  }
}