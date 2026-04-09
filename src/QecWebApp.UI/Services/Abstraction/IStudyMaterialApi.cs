using Qec.Contract.StudyMaterial.DTOs;
using QecWebApp.UI.Models.StudyMaterial;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IStudyMaterialApi
{
    Task<ApiResult<bool>> UploadStudyMaterial(CreateStudyMaterialRequest request);
    Task<ApiResult<List<StudyMaterialModel>>> GetAllStudyMaterial(int classId);
    Task<ApiResult<StudyMaterialModel>> GetStudyMaterial(int classId, int studyMaterialId);
    Task<ApiResult<bool>> EditStudyMaterial(StudyMaterialRequest request);
    Task<ApiResult<bool>> RemoveStudyMaterial(int classId, int studyMaterialId);




}