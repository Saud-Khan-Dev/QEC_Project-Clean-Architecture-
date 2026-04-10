using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;

public record GetFeedbackTemplateQuery(int OrganizationId, int UserId, string Role) : IRequest<Result<List<FeedbackResponse>>>;