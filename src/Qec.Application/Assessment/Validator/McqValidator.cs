using FluentValidation;
using Qec.Application.Assessment.DTOs;

namespace Qec.Application.Assessment.Validator;

public class McqValidator : AbstractValidator<McqDto>
{
    public McqValidator()
    {
        RuleFor(x => x.Text).NotEmpty().WithMessage("Question text is required.");
        RuleFor(x => x.CorrectOption).IsInEnum()
            .WithMessage("Invalid CorrectOption. Must be A, B, C, or D.");
    }
}