using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Feedback.Command.DeActivateFeedback;

public record DeActivateFeedbackCommand(int OrganizationId, int FeedbackId) : IRequest<Result<bool>>;