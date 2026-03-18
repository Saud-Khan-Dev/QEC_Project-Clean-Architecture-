using FluentValidation;
using Qec.Application.Assessment.Command.CreateOnlineAssessment;

namespace Qec.Application.Assessment.Validator;

public class CreateOnlineAssessmentCommandValidator : AbstractValidator<CreateOnlineAssessmentCommand>
{
    public CreateOnlineAssessmentCommandValidator()
    {
        RuleFor(x => x.Dto.OrganizationId).GreaterThan(0);
        RuleFor(x => x.Dto.DurationMinutes).GreaterThan(0);
        RuleFor(x => x.Dto.TotalQuestions).GreaterThan(0);
        RuleFor(x => x.Dto.StartTimeUtc)
        .Must(start => start > DateTime.UtcNow);
        RuleFor(x => x.Dto.EndTimeUtc)
        .Must((dto, end) => end > dto.Dto.StartTimeUtc);
        RuleFor(x => x.Dto.CreateAssessment).SetValidator(new CreateAssessmentDtoValidator());
        RuleForEach(x => x.Dto.Mcqs).SetValidator(new McqValidator());


    }
}