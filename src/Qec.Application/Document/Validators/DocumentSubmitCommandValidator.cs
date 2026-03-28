using FluentValidation;
using Qec.Application.Document.Command.SubmitDocument;

namespace Qec.Application.Document.Validators;

public class DocumentSubmitCommandValidator : AbstractValidator<SubmitDocumentCommand>
{
    public DocumentSubmitCommandValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than 0");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0");

        RuleFor(x => x.Dto)
            .SetValidator(new DocumentSubmitDtoValidator());
    }
}