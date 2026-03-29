using FluentValidation;
using Qec.Application.Document.Command.Update.UpdateDocumentTemplate;

namespace Qec.Application.Document.Validators;

public class UpdateDocumetTemplateCommandValidator : AbstractValidator<UpdateDocumentTemplateCommand>

{
    public UpdateDocumetTemplateCommandValidator()
    {
        RuleFor(x => x.Dto)
            .SetValidator(new UpdateDocumentTemplateDtoValidator());
    }
}