using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.Class;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IClassApi
{
    Task<ApiResult<ClassResponseModel>> CreateClass(ClassRequest request);
    Task<ApiResult<List<ClassResponseModel>>> GetAllClassByFacultyId(int oraganizationId, int facultyId);
    Task<ApiResult<ClassResponseModel>> GetClass(int oraganizationId, int classId);
    Task<ApiResult<ClassResponseModel>> UpdateClass(int oraganizationId,int classId, ClassRequest request);
    Task<ApiResult<bool>> DeleteClass(int oraganizationId, int classId);

}