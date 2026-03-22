using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Models.Shared.Classes;
using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAuthApi
{
    Task<ApiResult<UserResponseModel>> CreateAccountStudent(StudentCreateAccountRequest request);
    Task<ApiResult<UserResponseModel>> LoginAccountStudent(StudentLoginRequest request);
    Task<ApiResult<UserResponseModel>> StaffLoginAccount(StaffLoginRequest request);
    Task<ApiResult<UserResponseModel>> CreateFacultyAccount(RegisterAcedamicPersonRequest request);
    Task<ApiResult<UserResponseModel>> CreateAdminAccount(RegisterAcedamicPersonRequest request);
}