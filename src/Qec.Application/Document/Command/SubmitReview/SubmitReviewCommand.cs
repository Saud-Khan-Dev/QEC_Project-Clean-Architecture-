using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Command.SubmitReview;

public record SubmitReviewCommand(SubmitReviewDto Dto):IRequest<Result<bool>>;