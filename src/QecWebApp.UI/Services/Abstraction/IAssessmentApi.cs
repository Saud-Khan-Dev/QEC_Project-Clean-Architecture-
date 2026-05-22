using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Models.AssessmentModel;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAssessmentApi
{
    Task<ApiResult<bool>> CreateAssessment(CreateAssessmentRequest request);
    Task<ApiResult<List<AssessmentResponseModel>>> GetAllAssessmentsByClassId(int classId);
    Task<ApiResult<List<GetStudentMarksModel>>> GetStudentMarks(int studentId, int classId);
    Task<ApiResult<bool>> CreateOnlineAssessmentMcqs(CreateOnlineAssessmentMcqRequest request);
    Task<ApiResult<McqAssessmentResponseModel>> GetAssessmentMcqs(int assessmentId);
    Task<ApiResult<bool>> UploadMarks(UploadMarksRequest request);
    Task<ApiResult<bool>> SubmitMcqs(McqSubmissionRequest request);
    Task<ApiResult<List<McqModel>>> GenerateMcqsWithAi(CreateMcqsWithAiRequest request);
    Task<ApiResult<List<AssignmentResponseModel>>> GetAllAssignmentsByClassId(int classId);
    Task<ApiResult<bool>> SubmitAssignment(SubmitAssignmentRequest request);
    Task<ApiResult<List<SubmittedAssignmentsResponseModel>>> GetSubmittedAssignmets(int classId);


}