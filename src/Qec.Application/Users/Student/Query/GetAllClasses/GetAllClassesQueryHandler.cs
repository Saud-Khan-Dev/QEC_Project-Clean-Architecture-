using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Users.Student.Query.GetAllClasses;

public class GetAllClassesQueryHandler(IClassRepository classRepository, IOrganizationRepository organizationRepository, IMapper mapper) : IRequestHandler<GetAllClassesQuery, Result<List<ClassResponseDto>>>
{
  public async Task<Result<List<ClassResponseDto>>> Handle(GetAllClassesQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0)
    {
      throw new ArgumentException("Invalid Parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<ClassResponseDto>>.Error("No organization found");
    }
    var classes = await classRepository.GetAllClassesById(organization.Id);
    if (!classes.Any())
    {
      return Result<List<ClassResponseDto>>.Error("No classes created Yet");
    }
    return Result<List<ClassResponseDto>>.Ok(mapper.Map<List<ClassResponseDto>>(classes));
  }
}