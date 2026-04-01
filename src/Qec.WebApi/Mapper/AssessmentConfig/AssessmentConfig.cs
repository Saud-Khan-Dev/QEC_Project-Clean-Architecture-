using Mapster;
using Qec.Application.Assessment.Command.CreateAssessment;
using Qec.Application.Assessment.Command.CreateOnlineAssessment;
using Qec.Application.Assessment.Command.GenerateMcqsWithAi;
using Qec.Application.Assessment.Command.McqSubmission;
using Qec.Application.Assessment.Command.UploadMarks;
using Qec.Contract.Assessment.DTOs;

namespace Qec.WebApi.Mapper.AssessmentConfig;

public class AssessmentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateAssessmentRequest, CreateAssessmentCommand>()
      .Map(des => des.Dto, src => src);

    config.NewConfig<UploadMarksRequest, UploadMarksCommand>()
      .Map(des => des.Dto, src => src);

    config.NewConfig<CreateOnlineAssessmentMcqRequest, CreateOnlineAssessmentCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<McqSubmissionRequest, McqSubmissionCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<CreateMcqsWithAiRequest, GenerateMcqsWithAiCommand>()
      .Map(des => des.Dto, src => src);

  }
}