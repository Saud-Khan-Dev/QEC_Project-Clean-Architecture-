using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Models.AssessmentModel;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAssessmentApi
{
    Task<ApiResult<bool>> CreateAssessment(CreateAssessmentRequest request);
    Task<ApiResult<List<AssessmentResponseModel>>> GetAllAssessmentsByClassId(int organizationId, int classId);
    Task<ApiResult<List<GetStudentMarksModel>>> GetStudentMarks(int organizationId, int studentId, int classId);
    Task<ApiResult<bool>> CreateOnlineAssessmentMcqs(CreateOnlineAssessmentMcqRequest request);
    Task<ApiResult<McqAssessmentResponseModel>> GetAssessmentMcqs(int organizationId, int assessmentId);
    Task<ApiResult<bool>> UploadMarks(UploadMarksRequest request);
    Task<ApiResult<bool>> SubmitMcqs(McqSubmissionRequest request);
    Task<ApiResult<McqModel>> GenerateMcqsWithAi(CreateMcqsWithAiRequest request);

}