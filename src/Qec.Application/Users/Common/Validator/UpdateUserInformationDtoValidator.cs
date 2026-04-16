using FluentValidation;

public class UpdateUserDataDtoValidator : AbstractValidator<UpdateUserDataDto>
{
  public UpdateUserDataDtoValidator()
  {
    RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Name is required.")
        .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

    RuleFor(x => x.Email)
        .NotEmpty().WithMessage("Email is required.")
        .EmailAddress().WithMessage("Invalid email format.");

    RuleFor(x => x.Role)
        .IsInEnum().WithMessage("Invalid role value.");

        RuleFor(x => x.NewPassword)
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .When(x => !string.IsNullOrWhiteSpace(x.NewPassword));
        RuleFor(x => x.PhoneNumber)
               .NotEmpty()
               .WithMessage("Phone Number is required")
               .Matches(@"^\+92\s?\d{10}$")
               .WithMessage("Phone number must start with +92 and contain 10 digits (e.g., +92 3705024789)");
        RuleFor(x => x.Gender)
        .IsInEnum()
        .WithMessage("Provide Valid data");


    }
}
