using FluentValidation;

namespace Qec.Application.Users.Common.Validator;

public class StaffLoginQueryValidator : AbstractValidator<StaffLoginQuery.StaffLoginQuery>
{
    public StaffLoginQueryValidator()
    {
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.OrganizationId).GreaterThan(0).WithMessage("Provide valid Id");

        RuleFor(x => x.Dto.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required.")
            .Matches(@"^EMP\d{3}$").WithMessage("Employee ID must start with 'EMP' followed by numbers (e.g., EMP100).")
            .MaximumLength(10).WithMessage("Employee ID is too long.").OverridePropertyName("Name");

        // RuleFor(x => x.Dto.Password)
        //     .NotEmpty().WithMessage("Password is required.")
        //     .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
        //     .MaximumLength(64).WithMessage("Password cannot exceed 64 characters.")
        //     .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
        //     .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
        //     .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
        //     .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.")
        //     .Matches(@"^\S*$").WithMessage("Password must not contain whitespace.").OverridePropertyName("Password");

        RuleFor(x => x.Dto.Email)
            .NotEmpty()
            .EmailAddress().WithMessage("A valid email address is required.").OverridePropertyName("Email");
    }
}