using Mapster;
using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Models.AssessmentModel;

namespace QecWebApp.UI.Models.ModelMapping.AssessmentConfig;

public class AssessmentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateAssessmentModel, CreateAssessmentRequest>();
    config.NewConfig<UploadMarksModel, UploadMarksRequest>();
    config.NewConfig<CreateOnlineAssessmentMcqModel, CreateOnlineAssessmentMcqRequest>();
    config.NewConfig<SubmitMcqModel, McqSubmissionRequest>();
    config.NewConfig<CreateMcqsWithAiModel, CreateMcqsWithAiRequest>();
    config.NewConfig<SubmitAssignmentModel, SubmitAssignmentRequest>();



  }
}