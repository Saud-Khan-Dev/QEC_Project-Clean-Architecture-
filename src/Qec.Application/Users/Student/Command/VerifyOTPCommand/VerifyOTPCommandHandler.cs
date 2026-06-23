using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class VerifyOTPCommandHandler(ICacheService cacheService, IUserRepository userRepository, IHasher hasher, IOrganizationRepository organizationRepository) : IRequestHandler<VerifyOTPCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(VerifyOTPCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var user = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null || user.Student == null)
    {
      return Result<bool>.Error("User Not Found");
    }
    var cacheKey =
           $"organizationId{request.Dto.OrganizationId}:user:id{request.Dto.UserId}:email:{request.Dto.Email}";

    var storedHashedOtp = await cacheService.GetAsync<string>(cacheKey, cancellationToken);
    if (string.IsNullOrEmpty(storedHashedOtp))
    {
      return Result<bool>.Error("OTP has expired or is invalid.");
    }
    var isValid = hasher.Verify(
           request.Dto.Otp,
           storedHashedOtp);

    if (!isValid)
    {
      return Result<bool>.Error("Invalid OTP.");
    }

    await cacheService.RemoveAsync(
        cacheKey,
        cancellationToken);

    return Result<bool>.Ok(true);
  }

}