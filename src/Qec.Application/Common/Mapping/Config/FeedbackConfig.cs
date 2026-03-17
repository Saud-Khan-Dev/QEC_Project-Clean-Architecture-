using Mapster;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class FeedbackConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Feedback, FeedbackResponse>();
    config.NewConfig<FeedbackSubmission, SubmittedFeedbackResponse>()
      .Map(des => des.FeedackId, src => src.Feedback.Id)
      .Map(des => des.Title, src => src.Feedback.Title)
      .Map(des => des.Target, src => src.Feedback.Target)
      .Map(des => des.Subject, src => src.Feedback.Subject);

  }
}