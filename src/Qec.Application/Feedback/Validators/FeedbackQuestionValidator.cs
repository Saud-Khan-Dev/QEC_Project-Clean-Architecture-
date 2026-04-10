using FluentValidation;

public class FeedbackQuestionValidator : AbstractValidator<FeedbackQuestionDto>
{
  public FeedbackQuestionValidator()
  {
    RuleFor(x => x.Question)
      .NotNull().WithMessage("Question must not be null")
      .NotEmpty().WithMessage("Question must not be empty")
      .MaximumLength(200).WithMessage("Question cannot exceed 200 characters");
  }
}