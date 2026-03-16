using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForStudents;

public record GetFeedbackTemplateForStudentsQuery(int OrganizationId, int UserId) : IRequest<Result<List<FeedbackResponse>>>;