using FluentValidation;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;

namespace Qec.Application.Feedback.Validators;

public class CreateFeedbackCommandValidator : AbstractValidator<CreateFeedbackTemplateCommand>
{
    public CreateFeedbackCommandValidator()
    {
        RuleFor(x => x.Dto.Title)
               .NotEmpty().WithMessage("Title is required.")
               .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Dto.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(1000).WithMessage("Message cannot exceed 1000 characters.");

        RuleFor(x => x.Dto.Target)
            .IsInEnum().WithMessage("Target must be a valid FeedbackFor enum value.");

        RuleFor(x => x.Dto.Subject)
            .IsInEnum().WithMessage("Subject must be a valid FeedbackAbout enum value.");

        RuleFor(x => x.Dto.CreatedBy)
            .GreaterThan(0).WithMessage("CreatedBy must be a valid user ID.");

        RuleFor(x => x.Dto.FeedbackQuestions)
            .ForEach(x => x.SetValidator(new FeedbackQuestionValidator()));

        RuleFor(x => x.Dto.StartTime)
              .NotEmpty().WithMessage("StartTime  is required.");

        RuleFor(x => x.Dto.EndTime)
            .Must((dto, end) => end > dto.Dto.StartTime)
            .WithMessage("EndTime must be after StartTime.");
        RuleFor(x => x.Dto.OrganizationId)
            .GreaterThan(0).WithMessage("OrganizationId must be a valid organization ID.");
        RuleFor(x => x.Dto.Target)
        .IsInEnum().WithMessage("Target must be a valid FeedbackFor enum value.");

        RuleFor(x => x.Dto.Subject)
            .IsInEnum().WithMessage("Subject must be a valid FeedbackAbout enum value.");
    }
}