using FluentValidation;
using Qec.Application.Feedback.Command.SubmitFeedback;

namespace Qec.Application.Feedback.Validators;

public class SubmitFeedbackCommandValidator : AbstractValidator<SubmitFeedbackCommand>
{
    public SubmitFeedbackCommandValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be a valid ID.");

        RuleFor(x => x.Dto.FeedbackId)
            .GreaterThan(0)
            .WithMessage("FeedbackId must be a valid ID.");

        RuleFor(x => x.Dto.FeedbackAnswer)
                    .ForEach(x => x.SetValidator(new FeedbackAnswerValidator()));

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("SubmittedBy must be a valid user ID.");

        RuleFor(x => x.Dto.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5.");

        RuleFor(x => x.Dto.Comment)
            .MaximumLength(1000)
            .WithMessage("Comment cannot exceed 1000 characters.");
    }
}