
using FluentValidation;
using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Query.GetFacultyByIdQuery;

public class GetFacultyByIdQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<GetFacultyByIdQuery, Result<AcademicPersonResponse>>
{
  public async Task<Result<AcademicPersonResponse>> Handle(GetFacultyByIdQuery request, CancellationToken cancellationToken)
  {
    if (request.FacultyId <= 0 || request.OrganizationId <= 0)
    {
      throw new ValidationException("Invalid Request");
    }

    var user = await userRepository.GetFacultyByIdAsync(request.OrganizationId, request.FacultyId);
    if (user == null || user.Faculty == null)
    {
      return Result<AcademicPersonResponse>.Error("Not Found");
    }
    var result = mapper.Map<AcademicPersonResponse>(user);
    return Result<AcademicPersonResponse>.Ok(result);
  }
}