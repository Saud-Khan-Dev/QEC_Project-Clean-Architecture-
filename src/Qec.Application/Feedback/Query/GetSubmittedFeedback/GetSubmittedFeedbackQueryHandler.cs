using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Repository.IFeedbackSubmissionRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Feedback.Query.GetSubmittedFeedback;

public class GetSubmittedFeedbackQueryHandler(IOrganizationRepository organizationRepository, IFeedbackSubmissionRepository feedbackSubmissionRepository, IMapper mapper) : IRequestHandler<GetSubmittedFeedbackQuery, Result<List<SubmittedFeedbackResponse>>>
{
  public async Task<Result<List<SubmittedFeedbackResponse>>> Handle(GetSubmittedFeedbackQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0)
    {
      return Result<List<SubmittedFeedbackResponse>>.Error("Invalid parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<SubmittedFeedbackResponse>>.Error("No Organization found");
    }

    var feedbacks = await feedbackSubmissionRepository.GetSubmittedFeedback(organization.Id, request.SortByRating, request.Category, request.SortBydate);

    if (!feedbacks.Any())
    {
      return Result<List<SubmittedFeedbackResponse>>.Error("No Feedback Submitted");
    }
    return Result<List<SubmittedFeedbackResponse>>.Ok(mapper.Map<List<SubmittedFeedbackResponse>>(feedbacks));
  }
}