using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IFeedbackSubmissionRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Feedback.Command.SubmitFeedback;

public class SubmitFeedbackCommandHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IFeedbackSubmissionRepository feedbackSubmissionRepository, IFeedbackRepository feedbackRepository) : IRequestHandler<SubmitFeedbackCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(SubmitFeedbackCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }
    var user = await userRepository.GetUserByIdAsync(request.OrganizationId, request.UserId);
    if (user == null)
    {
      return Result<bool>.Error("No User found");
    }

    var feedback = await feedbackRepository.GetFeedbackById(organization.Id, request.Dto.FeedbackId);
    if (feedback == null)
    {
      return Result<bool>.Error("No Feedback found");
    }

    var isSubmitted = await feedbackSubmissionRepository.IsSubmitFeedback(organization.Id, feedback.Id);
    if (isSubmitted)
    {
      return Result<bool>.Error("Already Submitted");
    }
    var questionAnswers = request.Dto.FeedbackAnswer.Select(a => new FeedbackQuestionAnswers(
   a.Answer
 )
    {
      FeedbackQuestionId = a.FeedbackQuestionId
    }).ToList();

    var submitFeedback = new FeedbackSubmission(
      feedback.Id,
      request.UserId,
      request.Dto.Rating,
      request.Dto.Comment
      );


    await feedbackSubmissionRepository.SubmitFeedback(submitFeedback);
    submitFeedback.AddAnswers(questionAnswers);
    feedback.FeedbackSubmissions.Add(submitFeedback);
    await feedbackSubmissionRepository.SaveChangesInFeebacksubmissionTable();
    return Result<bool>.Ok(true);

  }
}