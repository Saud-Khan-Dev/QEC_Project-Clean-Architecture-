using FluentValidation;
using Qec.Application.Document.Command.CreateDocumentTemplate;

namespace Qec.Application.Document.Validators;

public class CreateDocumentTemapleCommandValidator : AbstractValidator<CreateDocumentTemplateCommand>
{
    public CreateDocumentTemapleCommandValidator()
    {
        RuleFor(x => x.Dto)
            .SetValidator(new DocumentTemplateDtoValidator());
    }
}