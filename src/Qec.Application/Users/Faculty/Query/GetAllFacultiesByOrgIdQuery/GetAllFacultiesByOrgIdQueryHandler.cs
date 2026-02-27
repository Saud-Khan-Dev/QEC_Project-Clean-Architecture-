using FluentValidation;
using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Query.GetAllFacultiesByOrgIdQuery;

public class GetAllFacultiesByOrgIdQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<GetAllFacultiesByOrgIdQuery, Result<List<AcademicPersonResponse>>>
{
  public async Task<Result<List<AcademicPersonResponse>>> Handle(GetAllFacultiesByOrgIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0)
    {
      throw new ValidationException("Invalid Request");
    }

    var faculties = await userRepository.GetAllFacultiesByOrgId(request.OrganizationId);
    if (!faculties.Any())
    {
      return Result<List<AcademicPersonResponse>>.Error("No Faculties yet");
    }

    var result = mapper.Map<List<AcademicPersonResponse>>(faculties);
    return Result<List<AcademicPersonResponse>>.Ok(result);

  }
}