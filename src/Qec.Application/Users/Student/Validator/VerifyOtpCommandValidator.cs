using FluentValidation;

public class VerifyOtpCommandValidator : AbstractValidator<VerifyOTPCommand>
{
  public VerifyOtpCommandValidator()
  {
    RuleFor(x => x.Dto).SetValidator(new VerifyOtpValidator());
  }
}