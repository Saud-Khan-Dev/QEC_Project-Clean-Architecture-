using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Feedback.Dtos;

namespace Qec.Application.Feedback.Query.GetSubmittedFeedback;

public record GetSubmittedFeedbackQuery(int OrganizationId, string? SortByRating, string? Category, string? SortBydate) : IRequest<Result<List<SubmittedFeedbackResponse>>>;