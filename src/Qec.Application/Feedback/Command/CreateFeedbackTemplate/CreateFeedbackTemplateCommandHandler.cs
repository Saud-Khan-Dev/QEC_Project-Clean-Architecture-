using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Feedback.Command.CreateFeedbackTemplate;

public class CreateFeedbackTemplateCommandHandler(IOrganizationRepository organizationRepository, IFeedbackRepository feedbackRepository) : IRequestHandler<CreateFeedbackTemplateCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(CreateFeedbackTemplateCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }
    var feedback = new Domain.Entities.cs.Feedback(request.Dto.Title,
      request.Dto.Message,
      request.Dto.Target,
      request.Dto.Subject,
      request.Dto.CreatedBy,
      organization.Id,
      request.Dto.StartTime,
      request.Dto.EndTime
      );
    var questions = request.Dto.FeedbackQuestions.Select(q => new FeedbackQuestions(q.Question)).ToList();
    feedback.AddQuestions(questions);
    await feedbackRepository.CreateFeedback(feedback);
    await feedbackRepository.SaveChangesInFeedbackTable();
    return Result<bool>.Ok(true);
  }
}