using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Command.SubmitFeedback;

public record SubmitFeedbackCommand(SubmitFeedbackDto Dto) : IRequest<Result<bool>>;