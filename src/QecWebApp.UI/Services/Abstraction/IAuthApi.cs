using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared.Classes;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAuthApi
{
    Task<ApiResult<UserAuthResponseModel>> CreateAccountStudent(StudentCreateAccountRequest request);
    Task<ApiResult<UserAuthResponseModel>> LoginAccountStudent(StudentLoginRequest request);
    Task<ApiResult<UserAuthResponseModel>> StaffLoginAccount(StaffLoginRequest request);
    Task<ApiResult<UserAuthResponseModel>> CreateFacultyAccount(RegisterAcedamicPersonRequest request);
    Task<ApiResult<UserAuthResponseModel>> CreateAdminAccount(RegisterAcedamicPersonRequest request);
    Task<ApiResult<SuperAdminLoginResponseModel>> SuperAdminLogin(SuperAdminLoginRequest request);
    Task<ApiResult<bool>> ForgetPassword(ForgetPasswordRequest request);

    Task<ApiResult<ForgetPasswordResponseModel>> VerifyOTP(VerifyOTPRequest request);
    Task<ApiResult<bool>> ResetPassword(ResetPasswordRequest request);



}
