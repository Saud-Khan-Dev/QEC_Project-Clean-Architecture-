using FluentValidation;
using Qec.Application.Assessment.Command.UploadMarks;

namespace Qec.Application.Assessment.Validator;

public class UploadMarksDtoValidator : AbstractValidator<UploadMarksCommand>
{
    public UploadMarksDtoValidator()
    {
        RuleFor(x => x.Dto.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than 0.");

        RuleFor(x => x.Dto.ClassId)
            .GreaterThan(0)
            .WithMessage("ClassId must be greater than 0.");
        RuleFor(x => x.Dto.StudentMarkDtos)
               .NotEmpty()
               .WithMessage("Student marks list cannot be empty.");

        RuleForEach(x => x.Dto.StudentMarkDtos)
            .ChildRules(mark =>
        {
            mark.RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("StudentId must be greater than 0.");

            mark.RuleFor(x => x.ObtainedMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Obtained marks cannot be negative.");
        });
    }
}