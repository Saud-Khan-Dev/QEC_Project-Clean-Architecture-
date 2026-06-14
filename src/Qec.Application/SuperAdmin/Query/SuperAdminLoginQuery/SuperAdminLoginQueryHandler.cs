using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IUserRepository;

public class SuperAdminLoginQueryHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtToken jwtToken) : IRequestHandler<SuperAdminLoginQuery, Result<SuperAdminDtoResponse>>
{
  public async Task<Result<SuperAdminDtoResponse>> Handle(SuperAdminLoginQuery request, CancellationToken cancellationToken)
  {
    var user = await userRepository.GetSuperUserByEmail(request.Dto.Email);
    if (user == null)
    {
      return Result<SuperAdminDtoResponse>.Error("User not found");
    }
    var isPasswordCorrect = passwordHasher.Verify(request.Dto.Password, user.PasswordHash);
    if (!isPasswordCorrect)
    {
      return Result<SuperAdminDtoResponse>.Error("Invalid credentials");
    }

    var token = jwtToken.GenerateToken(user);

    return Result<SuperAdminDtoResponse>.Ok(new SuperAdminDtoResponse(
        user.Id,
        user.Name,
        user.Email,
        user.Role.ToString(),
        token
        ));

  }
}



