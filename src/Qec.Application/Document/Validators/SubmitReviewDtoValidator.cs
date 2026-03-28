using FluentValidation;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Validators;

public class SubmitReviewDtoValidator : AbstractValidator<SubmitReviewDto>
{
    public SubmitReviewDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0.");

        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId is required.");

        RuleFor(x => x.DocumentTemplateId)
            .GreaterThan(0)
            .WithMessage("DocumentTemplateId is required.");

        RuleFor(x => x.SubmittedById)
            .GreaterThan(0)
            .WithMessage("SubmittedById is required.");

        RuleFor(x => x.Comment)
            .NotEmpty()
            .WithMessage("Comment is required.")
            .MaximumLength(500)
            .WithMessage("Comment must not exceed 500 characters.");
    }
}