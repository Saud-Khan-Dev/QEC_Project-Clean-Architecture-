using FluentValidation;
using Qec.Application.StudyMaterial.Command.UpdateStudyMaterial;

namespace Qec.Application.StudyMaterial.Validators;

public class UpdateStudyMaterialCommandValidator : AbstractValidator<UpdateStudyMaterialCommand>
{
    public UpdateStudyMaterialCommandValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than 0");
        RuleFor(x => x.Dto)
        .SetValidator(new UpdateStudyMaterialDtoValidator());
    }
}