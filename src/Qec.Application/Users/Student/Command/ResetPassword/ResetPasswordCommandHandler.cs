using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class ResetPasswordCommandHandler(IUserRepository userRepository, IHasher hasher) : IRequestHandler<ResetPasswordCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
  {
    var user = await userRepository.GetUserByIdAsync(request.Dto.OrganizationId, request.Dto.UserId);
    if (user == null)
    {
      return Result<bool>.Error("User not found");
    }
    var hashedPassword = hasher.Hash(request.Dto.NewPassword);
    user.ResetPassword(hashedPassword);
    await userRepository.SaveChangesInUserTable();
    return Result<bool>.Ok(true);

  }
}