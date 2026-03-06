using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Admin.Query.GetAdminById;

public class GetAdminByIdQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<GetAdminByIdQuery, Result<AcademicPersonResponse>>
{
  public async Task<Result<AcademicPersonResponse>> Handle(GetAdminByIdQuery request, CancellationToken cancellationToken)
  {
    var user = await userRepository.GetAdminByIdAsync(request.OrganizationId, request.AdminId);

    if (user == null || user.Admin == null)
    {
      return Result<AcademicPersonResponse>.Error("Admin Not Found");
    }

    var result = mapper.Map<AcademicPersonResponse>(user);
    return Result<AcademicPersonResponse>.Ok(result);
  }
}