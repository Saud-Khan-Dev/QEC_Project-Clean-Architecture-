using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.Class;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IClassApi
{
    Task<ApiResult<ClassResponseModel>> CreateClass(ClassRequest request);
    Task<ApiResult<List<ClassResponseModel>>> GetAllClassByFacultyId(int organizationId, int facultyId);
    Task<ApiResult<List<ClassResponseModel>>> GetAllClassByOrgId(int organizationId);
    Task<ApiResult<ClassResponseModel>> GetClass(int organizationId, int classId);
    Task<ApiResult<ClassResponseModel>> UpdateClass(int organizationId, int classId, ClassRequest request);
    Task<ApiResult<bool>> DeleteClass(int organizationId, int classId);

}