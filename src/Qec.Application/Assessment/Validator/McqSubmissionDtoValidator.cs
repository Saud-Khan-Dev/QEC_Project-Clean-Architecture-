using FluentValidation;
using Qec.Application.Assessment.DTOs;

namespace Qec.Application.Assessment.Validator;

public class McqSubmissionDtoValidator : AbstractValidator<McqSubmissionDto>
{
    public McqSubmissionDtoValidator()
    {
        RuleFor(x => x.OrganizationId)
           .GreaterThan(0);

        RuleFor(x => x.StudentId)
            .GreaterThan(0);

        RuleFor(x => x.AssessmentId)
            .GreaterThan(0);

        RuleFor(x => x.McqAssessmentOnlineId)
            .GreaterThan(0);

        RuleFor(x => x.McqSubmissionAnswerDto)
            .NotNull()
            .WithMessage("Answers are required.")
            .Must(x => x.Count > 0)
            .WithMessage("At least one question must be answered.");
    }
}