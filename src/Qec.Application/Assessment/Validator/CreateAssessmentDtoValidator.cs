using FluentValidation;
using Qec.Application.Assessment.DTOs;

namespace Qec.Application.Assessment.Validator;

public class CreateAssessmentDtoValidator : AbstractValidator<CreateAssessmentDto>
{
    public CreateAssessmentDtoValidator()
    {
        RuleFor(x => x.AssessmentTitle)
            .NotEmpty().MaximumLength(100);
        RuleFor(x => x.BaseMarks).GreaterThan(0);
        RuleFor(x => x.FacultyId).GreaterThan(0);
        RuleFor(x => x.OrganizationId).GreaterThan(0);
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleFor(x => x.Category).IsInEnum();
    }
}