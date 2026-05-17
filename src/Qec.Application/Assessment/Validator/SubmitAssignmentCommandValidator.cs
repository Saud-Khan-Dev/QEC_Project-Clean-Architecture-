using FluentValidation;

public class SubmitAssignmentCommandValidator : AbstractValidator<SubmitAssignmentCommand>
{
  public SubmitAssignmentCommandValidator()
  {
    RuleFor(x => x.Dto).SetValidator(new SubmitAssignmentDtoValidator());
  }
}