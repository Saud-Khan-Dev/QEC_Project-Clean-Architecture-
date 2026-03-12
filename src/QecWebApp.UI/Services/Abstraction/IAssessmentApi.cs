using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAssessmentApi
{
    Task<ApiResult<bool>> CreateAssessment(CreateAssessmentRequest request);
}