using FluentValidation;
using Qec.Application.Class.Command.Create;

namespace Qec.Application.Class.Validators;

public class CreateClassValidator : AbstractValidator<CreateClassCommand>
{
    public CreateClassValidator()
    {
        RuleFor(x => x.Dto.OrganizationId)
                .GreaterThan(0)
                .WithMessage("OrganizationId must be a valid ID.");

        RuleFor(x => x.Dto.CreatedById)
            .GreaterThan(0)
            .WithMessage("CreatedById must be a valid user ID.");

        RuleFor(x => x.Dto.ClassName)
            .NotEmpty()
            .WithMessage("Class name is required.")
            .MaximumLength(100)
            .WithMessage("Class name must not exceed 100 characters.")
            .Must(x => x.Length > 4)
            .WithMessage("Class name must not less then 5 characters.");

    }
}