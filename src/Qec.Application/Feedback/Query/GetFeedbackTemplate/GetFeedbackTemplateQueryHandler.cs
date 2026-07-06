using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Enums.Feedback.FeedbackFor;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;

public class GetFeedbackTemplateQueryHandler(
    IOrganizationRepository organizationRepository,
    IUserRepository userRepository,
    IFeedbackRepository feedbackRepository,
    IMapper mapper) : IRequestHandler<GetFeedbackTemplateQuery, Result<List<FeedbackResponse>>>
{
    public async Task<Result<List<FeedbackResponse>>> Handle(GetFeedbackTemplateQuery request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
            return Result<List<FeedbackResponse>>.Error("No Organization found");
        var user = await userRepository.GetUserByIdAsync(request.OrganizationId, request.UserId);
        if (user == null)
        {
            return Result<List<FeedbackResponse>>.Error("No user found");
        }
        if (!Enum.TryParse<FeedbackFor>(request.Role, true, out var role))
        {
            return Result<List<FeedbackResponse>>.Error("Invalid role");
        }

        // var role = request.Role;
        //     var cacheKey = $"organizaton:{request.OrganizationId}:feedback:role{role}";

        //     var facResult = await cacheService.GetAsync(cacheKey, async () =>
        // {
        //     var data = await feedbackRepository.GetFeedbackByTarget(
        //         organization.Id,
        //         role);

        //     return mapper.Map<List<FeedbackResponse>>(data);
        // }, cancellationToken);

        var facResult = await feedbackRepository.GetFeedbackByTarget(
               organization.Id,
               role);
        if (facResult is not null && facResult.Any())
        {
            return Result<List<FeedbackResponse>>.Ok(mapper.Map<List<FeedbackResponse>>(facResult));
        }
        return Result<List<FeedbackResponse>>.Error("No feedback uploaded yet..");
    }
}