using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Command.CreateFeedbackTemplate;

public  record CreateFeedbackTemplateCommand(CreateFeedbackDto Dto):IRequest<Result<bool>>;