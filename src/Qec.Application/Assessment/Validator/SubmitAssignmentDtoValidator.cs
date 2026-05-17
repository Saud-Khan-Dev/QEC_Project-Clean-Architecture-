using FluentValidation;

public class SubmitAssignmentDtoValidator : AbstractValidator<SubmitAssignmentDto>
{
  public SubmitAssignmentDtoValidator()
  {
    RuleFor(x => x.SubmittedBy)
        .GreaterThan(0)
        .WithMessage("SubmittedBy must be greater than 0.");
    RuleFor(x => x.OrganizationId)
    .GreaterThan(0)
    .WithMessage("OrgnizationId must be greater than 0.");

    RuleFor(x => x.AssessmentId)
        .GreaterThan(0)
        .WithMessage("AssessmentId must be greater than 0.");

    RuleFor(x => x.FileBuffer)
        .NotNull()
        .WithMessage("FileBuffer is required.")
        .Must(file => file.Length > 0)
        .WithMessage("FileBuffer cannot be empty.");
  }
}