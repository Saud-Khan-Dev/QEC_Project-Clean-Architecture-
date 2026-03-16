using Mapster;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Common.Mapping.Config;

public class FeedbackConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Feedback, FeedbackResponse>();
  }
}