using FluentValidation;
using Qec.Application.Assessment.Command;
using Qec.Application.Assessment.Command.CreateAssessment;

namespace Qec.Application.Assessment.Validator;

public class CreateAssessmentCommandValidator : AbstractValidator<CreateAssessmentCommand>
{
    public CreateAssessmentCommandValidator()
    {
        RuleFor(x => x.Dto.AssessmentTitle)
                .NotEmpty().WithMessage("Assessment title is required.")
                .MaximumLength(100).WithMessage("Assessment title cannot exceed 100 characters.");

        RuleFor(x => x.Dto.BaseMarks)
            .GreaterThan(0).WithMessage("Base marks must be greater than 0.");

        RuleFor(x => x.Dto.FacultyId)
            .GreaterThan(0).WithMessage("Faculty Id must be a valid positive number.");
        RuleFor(x => x.Dto.OrganizationId)
           .GreaterThan(0).WithMessage("Organization Id must be a valid positive number.");

        RuleFor(x => x.Dto.ClassId)
            .GreaterThan(0).WithMessage("Class Id must be a valid positive number.");

        RuleFor(x => x.Dto.Category)
            .IsInEnum().WithMessage("Category must be a valid enum value.");
    }
}