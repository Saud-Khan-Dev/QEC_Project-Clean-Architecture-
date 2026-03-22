using FluentValidation;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Validators;

public class DocumentTemplateDtoValidator : AbstractValidator<CreateDocumentTemplateDto>
{
    public DocumentTemplateDtoValidator()
    {
        RuleFor(x => x.OrganizationId)
           .GreaterThan(0)
           .WithMessage("OrganizationId must be greater than 0");

        RuleFor(x => x.CreatedByUserId)
            .GreaterThan(0)
            .WithMessage("CreatedByUserId must be greater than 0");

        RuleFor(x => x.DocumentTitle)
            .NotEmpty()
            .WithMessage("Document title is required")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(1000);

        RuleFor(x => x.StartingDateTime)
            .NotEmpty()
            .WithMessage("Starting date is required");

        RuleFor(x => x.EndingDateTime)
            .NotEmpty()
            .WithMessage("Ending date is required")
            .GreaterThan(x => x.StartingDateTime)
            .WithMessage("Ending date must be greater than starting date");


        RuleFor(x => x.Keywords)
            .NotNull()
            .WithMessage("Keywords cannot be null")
            .Must(k => k.Any())
            .WithMessage("At least one keyword is required");

        RuleForEach(x => x.Keywords)
            .SetValidator(new KeywordValidator());
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Provide Valid Role");

    }
}