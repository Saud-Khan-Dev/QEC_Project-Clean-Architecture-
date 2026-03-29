using FluentValidation;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Validators;

public class UpdateDocumentTemplateDtoValidator : AbstractValidator<UpdateDocumentTemplateDto>
{
    public UpdateDocumentTemplateDtoValidator()
    {
        RuleFor(x => x.OrganizationId)
          .GreaterThan(0)
          .WithMessage("Organization Id must be greater than 0");

        RuleFor(x => x.DocumentTemplateId)
            .GreaterThan(0)
            .WithMessage("Document Template Id must be greater than 0");

        RuleFor(x => x.DocumentTitle)
            .NotEmpty()
            .WithMessage("Document title is required")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(1000);

        RuleFor(x => x.Keywords)
            .NotNull();

        RuleFor(x => x.StartingDateTime)
            .NotEmpty()
            .WithMessage("Starting date is required");

        RuleFor(x => x.EndingDateTime)
            .NotEmpty()
            .WithMessage("Ending date is required")
            .GreaterThan(x => x.StartingDateTime)
            .WithMessage("Ending date must be greater than starting date");
        RuleFor(x => x.Role)
          .IsInEnum()
          .WithMessage("Provide Valid Role");




    }
}