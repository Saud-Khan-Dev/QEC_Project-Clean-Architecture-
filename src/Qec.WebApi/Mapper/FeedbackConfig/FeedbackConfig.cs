using Mapster;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;
using Qec.Application.Feedback.Command.SubmitFeedback;
using Qec.Contract.Feedback.DTOs;

namespace Qec.WebApi.Mapper.FeedbackConfig;

public class FeedbackConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateFeedbackRequest, CreateFeedbackTemplateCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<SubmitFeedbackRequest, SubmitFeedbackCommand>()
      .Map(des => des.Dto, src => src);
  }
}