using FluentValidation;

public class VerifyOtpValidator : AbstractValidator<VerifyOTPDto>
{
  public VerifyOtpValidator()
  {
    RuleFor(x => x.OrganizationId)
        .GreaterThan(0);

    RuleFor(x => x.UserId)
        .GreaterThan(0);

    RuleFor(x => x.Email)
        .NotEmpty()
        .EmailAddress()
        .WithMessage("Please provide a valid email address.");

    RuleFor(x => x.Otp)
        .NotEmpty()
        .WithMessage("OTP is required.")
        .Length(6)
        .WithMessage("OTP must be exactly 6 digits.")
        .Matches(@"^\d{6}$")
        .WithMessage("OTP must contain only numbers.");
  }
}