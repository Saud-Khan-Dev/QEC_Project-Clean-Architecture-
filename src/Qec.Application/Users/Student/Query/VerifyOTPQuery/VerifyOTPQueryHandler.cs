using MapsterMapper;
using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class VerifyOTPQueryHandler(ICacheService cacheService, IUserRepository userRepository, IHasher hasher, IOrganizationRepository organizationRepository, IMapper mapper) : IRequestHandler<VerifyOTPQuery, Result<ForgetPasswordResponseDto>>
{
  public async Task<Result<ForgetPasswordResponseDto>> Handle(VerifyOTPQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<ForgetPasswordResponseDto>.Error("No Organization found");
    }

    var user = await userRepository.GetUserByIdAsync(request.Dto.OrganizationId, request.Dto.UserId);
    if (user == null || user.Student == null)
    {
      return Result<ForgetPasswordResponseDto>.Error("User Not Found");
    }
    var cacheKey =
           $"organizationId{request.Dto.OrganizationId}:user:id{request.Dto.UserId}:email:{user.Email}";

    var storedHashedOtp = await cacheService.GetAsync<string>(cacheKey, cancellationToken);
    if (string.IsNullOrEmpty(storedHashedOtp))
    {
      return Result<ForgetPasswordResponseDto>.Error("OTP has expired or is invalid.");
    }
    var isValid = hasher.Verify(
           request.Dto.Otp,
           storedHashedOtp);

    if (!isValid)
    {
      return Result<ForgetPasswordResponseDto>.Error("Invalid OTP.");
    }

    await cacheService.RemoveAsync(
        cacheKey,
        cancellationToken);

    return Result<ForgetPasswordResponseDto>.Ok(mapper.Map<ForgetPasswordResponseDto>(user));
  }

}