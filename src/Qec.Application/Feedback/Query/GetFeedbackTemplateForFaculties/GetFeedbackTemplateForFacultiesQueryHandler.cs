using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Enums.Feedback.FeedbackFor;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;

public class GetFeedbackTemplateForFacultiesQueryHandler(
    IOrganizationRepository organizationRepository,
    IUserRepository userRepository,
    IFeedbackRepository feedbackRepository,
    IMapper mapper) : IRequestHandler<GetFeedbackTemplateForFacultiesQuery, Result<List<FeedbackResponse>>>
{
    public async Task<Result<List<FeedbackResponse>>> Handle(GetFeedbackTemplateForFacultiesQuery request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
            return Result<List<FeedbackResponse>>.Error("No Organization found");
        var user = await userRepository.GetFacultyByIdAsync(request.OrganizationId, request.UserId);
        if (user == null || user.Faculty == null)
        {

            return Result<List<FeedbackResponse>>.Error("No user found");
        }

        var facResult = await feedbackRepository.GetFeedbackByTarget(organization.Id, FeedbackFor.Faculty);
        if (facResult.Any())
        {
            return Result<List<FeedbackResponse>>.Ok(mapper.Map<List<FeedbackResponse>>(facResult));
        }
        return Result<List<FeedbackResponse>>.Error("No feedback uploaded yet..");
    }
}