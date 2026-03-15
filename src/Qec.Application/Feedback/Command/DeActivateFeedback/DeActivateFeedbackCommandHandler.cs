using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Feedback.Command.DeActivateFeedback;

public class DeActivateFeedbackCommandHandler(IOrganizationRepository organizationRepository, IFeedbackRepository feedbackRepository) : IRequestHandler<DeActivateFeedbackCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeActivateFeedbackCommand request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.FeedbackId <= 0)
    {
      return Result<bool>.Error("Invalid Parameters");

    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var feedback = await feedbackRepository.GetFeedbackById(organization.Id, request.FeedbackId);
    if (feedback == null)
    {
      return Result<bool>.Error("No Feedback found");
    }

    feedback.Deactivate();
    await feedbackRepository.SaveChangesInFeedbackTable();
    return Result<bool>.Ok(true);

  }
}