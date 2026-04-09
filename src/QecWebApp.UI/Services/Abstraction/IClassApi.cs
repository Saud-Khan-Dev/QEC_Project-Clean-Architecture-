using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.Class;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IClassApi
{
    Task<ApiResult<ClassResponseModel>> CreateClass(ClassRequest request);
    Task<ApiResult<List<ClassResponseModel>>> GetAllClassByFacultyId( int facultyId);
    Task<ApiResult<List<ClassResponseModel>>> GetAllClassByOrgId();
    Task<ApiResult<ClassResponseModel>> GetClass( int classId);
    Task<ApiResult<ClassResponseModel>> UpdateClass( int classId, ClassRequest request);
    Task<ApiResult<bool>> DeleteClass( int classId);

}