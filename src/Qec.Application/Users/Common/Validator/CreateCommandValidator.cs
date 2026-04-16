using FluentValidation;
using Qec.Application.Users.Admin.Command.CreateAdmin;

namespace Qec.Application.Users.Common.Validator;

public class CreateCommandValidator : AbstractValidator<CreateCommand>
{
    public CreateCommandValidator()
    {
        RuleFor(x => x.Dto).NotNull();

        RuleFor(x => x.Dto.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required.")
            .Matches(@"^EMP\d{3}$").WithMessage("Employee ID must start with 'EMP' followed by numbers (e.g., EMP100).")
            .MaximumLength(10).WithMessage("Employee ID is too long.").OverridePropertyName("Name");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Name cannot be empty.")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters.")
            .MaximumLength(50).WithMessage("Name cannot exceed 50 characters.")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Name can only contain letters and spaces.").OverridePropertyName("Name");
        RuleFor(x => x.Dto.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .MaximumLength(64).WithMessage("Password cannot exceed 64 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.")
            .Matches(@"^\S*$").WithMessage("Password must not contain whitespace.").OverridePropertyName("Password");

        RuleFor(x => x.Dto.Email)
            .NotEmpty()
            .EmailAddress().WithMessage("A valid email address is required.").OverridePropertyName("Email");
        RuleFor(x => x.Dto.Qualification)
     .NotEmpty().WithMessage("Qualification is required.")
     .MaximumLength(100).WithMessage("Qualification is too long.").OverridePropertyName("Qualification");

        RuleFor(x => x.Dto.PhoneNumber)
               .NotEmpty()
               .WithMessage("Phone Number is required")
               .Matches(@"^\+92\s?\d{10}$")
               .WithMessage("Phone number must start with +92 and contain 10 digits (e.g., +92 3705024789)");
        RuleFor(x => x.Dto.Gender)
        .IsInEnum()
        .WithMessage("Provide Valid data");

    }
}