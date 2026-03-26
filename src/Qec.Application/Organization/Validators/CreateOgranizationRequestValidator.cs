using FluentValidation;
using Qec.Application.Organization.Command.Create;

namespace Qec.Application.Organization.Validators;

public class CreateOgranizationRequestValidator : AbstractValidator<CreateOrganizationCommand>
{
  public CreateOgranizationRequestValidator()
  {
    RuleFor(x => x.Dto.Name)
     .NotEmpty()
     .MinimumLength(3)
     .MaximumLength(200)
     .WithMessage("Organization name must be between 3 and 200 characters.");

    RuleFor(x => x.Dto.Code)
      .NotEmpty()
      .MinimumLength(3)
      .MaximumLength(20)
      .Matches("^[A-Z0-9-_]+$")
      .WithMessage("Code must be uppercase and can contain letters, numbers, hyphens, and underscores.");

    RuleFor(x => x.Dto.Description)
      .NotEmpty()
      .MinimumLength(10)
      .MaximumLength(1000)
      .WithMessage("Description must be between 10 and 1000 characters.");

    RuleFor(x => x.Dto.OrganizationType)
    .IsInEnum()
    .WithMessage("Please provide the valid the Organization Type");
  }
}