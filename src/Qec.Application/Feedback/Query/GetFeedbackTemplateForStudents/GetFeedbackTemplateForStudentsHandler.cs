using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Enums.Feedback.FeedbackFor;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForStudents;

public class GetFeedbackTemplateForStudentsHandler(
    IOrganizationRepository organizationRepository,
    IUserRepository userRepository,
    IFeedbackRepository feedbackRepository,
    IMapper mapper) : IRequestHandler<GetFeedbackTemplateForStudentsQuery, Result<List<FeedbackResponse>>>
{
    public async Task<Result<List<FeedbackResponse>>> Handle(GetFeedbackTemplateForStudentsQuery request, CancellationToken cancellationToken)
    {

        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
            return Result<List<FeedbackResponse>>.Error("No Organization found");

        var user = await userRepository.GetStudentByIdAsync(request.OrganizationId, request.UserId);
        if (user == null || user.Student == null)
        {

            return Result<List<FeedbackResponse>>.Error("No user found");
        }

        var stuResult = await feedbackRepository.GetFeedbackByTarget(organization.Id, FeedbackFor.Students);
        if (stuResult.Any())
        {
            return Result<List<FeedbackResponse>>.Ok(mapper.Map<List<FeedbackResponse>>(stuResult));
        }
        return Result<List<FeedbackResponse>>.Error("No feedback uploaded yet..");

    }
}
