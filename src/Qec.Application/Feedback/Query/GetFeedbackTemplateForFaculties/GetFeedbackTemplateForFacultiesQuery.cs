using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;

public  record GetFeedbackTemplateForFacultiesQuery(int OrganizationId, int UserId) :IRequest<Result<List<FeedbackResponse>>>;