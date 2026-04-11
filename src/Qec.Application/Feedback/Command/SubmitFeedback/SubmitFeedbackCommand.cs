using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Command.SubmitFeedback;

public record SubmitFeedbackCommand(int OrganizationId, int UserId, SubmitFeedbackDto Dto) : IRequest<Result<bool>>;