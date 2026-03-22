using FluentValidation;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Validators;

public class KeywordValidator : AbstractValidator<DocumentTemplateKeywordsDto>
{
    public KeywordValidator()
    {
        RuleFor(x => x.Keyword)
           .NotEmpty()
           .WithMessage("Keyword cannot be empty")
           .MaximumLength(100);
    }
}