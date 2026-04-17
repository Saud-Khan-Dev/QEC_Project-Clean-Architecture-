using Qec.Contract.ClassRequest.DTOs;
using QecWebApp.UI.Models.EnrolledClass;
using QecWebApp.UI.Models.Student;
using QecWebApp.UI.Models.ClassRequestModel;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IStudentApi
{
    Task<ApiResult<StudentInformationModel>> GetStudentById();
    Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request);
    Task<ApiResult<RequestForClassModel>> MakeARequestForClass(RequestForClassRequest request);
    Task<ApiResult<List<EnrolledClassModel>>> StudentEnrolledIn();


}