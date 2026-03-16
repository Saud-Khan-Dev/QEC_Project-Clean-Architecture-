using Mapster;
using Qec.Contract.Feedback.DTOs;
using QecWebApp.UI.Models.Feedback;

namespace QecWebApp.UI.Models.ModelMapping.FeedbackConfig;

public class FeedbackConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateFeedbackModel,CreateFeedbackRequest>();
  }
}