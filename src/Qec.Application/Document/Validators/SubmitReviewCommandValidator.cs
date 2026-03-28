using FluentValidation;
using Qec.Application.Document.Command.SubmitReview;

namespace Qec.Application.Document.Validators;

public class SubmitReviewCommandValidator : AbstractValidator<SubmitReviewCommand>
{
    public SubmitReviewCommandValidator()
    {
        RuleFor(x => x.Dto)
            .SetValidator(new SubmitReviewDtoValidator());
    }
}