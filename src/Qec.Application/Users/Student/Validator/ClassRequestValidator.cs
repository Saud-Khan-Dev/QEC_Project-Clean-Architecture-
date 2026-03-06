using FluentValidation;
using Qec.Application.Users.Student.Command.MakeRequestForClass;

namespace Qec.Application.Users.Student.Validator;

public class ClassRequestValidator : AbstractValidator<MakeRequestForClassCommand>
{
    public ClassRequestValidator()
    {
        RuleFor(x => x.Dto.OrganizationId)
    .GreaterThan(0).WithMessage("Inavlid parameters");
        RuleFor(x => x.Dto.ClassId)
    .GreaterThan(0).WithMessage("Inavlid parameters");
       RuleFor(x => x.Dto.StudentId)
    .GreaterThan(0).WithMessage("Inavlid parameters");
    }
}