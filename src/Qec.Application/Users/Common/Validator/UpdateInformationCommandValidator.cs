using FluentValidation;

public class UpdateDataCommandValidator : AbstractValidator<UpdateUserDataCommand>
{
  public UpdateDataCommandValidator()
  {
    RuleFor(x => x.OrganizationId)
    .GreaterThan(0)
    .WithMessage("OrganizationId must be greater than 0");
    RuleFor(x => x.UserId)
       .GreaterThan(0)
       .WithMessage("UserID must be greater than 0");
    RuleFor(x => x.UpdateInformationDto).SetValidator(new UpdateUserDataDtoValidator());
  }
}