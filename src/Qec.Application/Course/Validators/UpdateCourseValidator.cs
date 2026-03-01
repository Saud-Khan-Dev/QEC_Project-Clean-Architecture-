using FluentValidation;
using Qec.Application.Course.Command.UpdateCourse;

namespace Qec.Application.Course.Validators;

public class UpdateCourseValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseValidator()
    {
        RuleFor(x => x.Dto.CourseTitle)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Dto.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Dto.LectureHours)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10);

        RuleFor(x => x.Dto.LabHours)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10);

        RuleFor(x => x)
            .Must(x => x.Dto.LectureHours + x.Dto.LabHours > 0)
            .WithMessage("Total course hours must be greater than zero.");
    }
}