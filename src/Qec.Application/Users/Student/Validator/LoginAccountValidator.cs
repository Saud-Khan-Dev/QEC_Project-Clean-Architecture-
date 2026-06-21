using FluentValidation;
using Qec.Application.Users.Student.Query.LoginQuery;

namespace Qec.Application.Users.Student.Validator;

public class LoginAccountValidator:AbstractValidator<LoginQuery>
{
    public LoginAccountValidator()
    {
        RuleFor(x => x.Dto.OrganizationId)
        .GreaterThan(0);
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
    }
}