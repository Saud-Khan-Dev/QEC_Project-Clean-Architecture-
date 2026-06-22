using MediatR;
using Microsoft.VisualBasic;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IUserRepository;

public class ForgetPasswordCommandHandler(IUserRepository userRepository, ICacheService cacheService, IHasher hasher, INotificationService notification) : IRequestHandler<ForgetPasswordCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
  {
    var user = await userRepository.GetStudentByEmail(request.OrganizationId, request.Email);
    if (user == null || user.Student == null)
    {
      return Result<bool>.Error("User Not Found");
    }
    //Generate the Random Code
    var otp = GenerateOTP.Generate();
    //Sending Via Email
    await notification.SendOTPNotification(request.Email, "Password Reset OTP",
        $"Your OTP is: {otp}. It expires in 5 minutes.");
    //Hasing Key
    var hashedOTP = hasher.Hash(otp);
    //Store it in Redis
    var cacheKey = $"organizationId{request.OrganizationId}:user:id{user.Id}:email:{request.Email}";
    await cacheService.SetAsync(cacheKey, hashedOTP, cancellationToken, TimeSpan.FromMinutes(5));

    return Result<bool>.Ok(true);
  }
}