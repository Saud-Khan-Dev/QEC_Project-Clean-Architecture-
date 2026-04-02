using FluentValidation;
using Qec.Application.StudyMaterial.Command.CreateStudyMaterial;

namespace Qec.Application.StudyMaterial.Validators;

public class CreateStudyMaterialCommandValidator : AbstractValidator<CreateStudyMaterialCommand>
{
    public CreateStudyMaterialCommandValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than 0");
        RuleFor(x => x.Dto)
        .SetValidator(new CreateStudyMaterialDtoValidator());
    }
}