using FluentValidation;

public class ForgetPasswordCommandValidator : AbstractValidator<ForgetPasswordCommand>
{
  public ForgetPasswordCommandValidator()
  {
    RuleFor(x => x.OrganizationId)
        .GreaterThan(0);
    RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress()
    .WithMessage("Please provide the valide email address");
  }
}