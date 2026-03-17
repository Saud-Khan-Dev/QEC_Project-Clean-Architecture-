using Qec.Contract.Feedback.DTOs;
using QecWebApp.UI.Models.Feedback;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IFeedbackApi
{
    Task<ApiResult<List<FeedbackResponseModel>>> GetFeedbackTemplateForStudents(int organizationId, int userId);
    Task<ApiResult<List<FeedbackResponseModel>>> GetFeedbackTemplateForFaculty(int organizationId, int userId);
    Task<ApiResult<List<SubmittedFeedbackResponseModel>>> GetSubmittedFeedback(int organizationId, string? sortByRating, string? category, string? sortBydate);
    Task<ApiResult<bool>> CreateFeedback(CreateFeedbackRequest request);

    Task<ApiResult<bool>> SubmitFeedback(SubmitFeedbackRequest request);


}