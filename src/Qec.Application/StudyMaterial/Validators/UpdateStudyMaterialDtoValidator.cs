using FluentValidation;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.StudyMaterial.Validators;

public class UpdateStudyMaterialDtoValidator : AbstractValidator<StudyMaterialDto>
{
    public UpdateStudyMaterialDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0");

        RuleFor(x => x.ClassId)
        .GreaterThan(0)
        .WithMessage("Class Id must be greater than 0");
        RuleFor(x => x.TopicName)
            .NotEmpty().WithMessage("Topic name is required.")
            .MaximumLength(100).WithMessage("Topic name must not exceed 100 characters.");

        RuleFor(x => x.MaterialLink)
            .NotEmpty().WithMessage("Material link is required.")
            .Must(BeAValidUrl).WithMessage("Material link must be a valid URL.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters.")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
    private bool BeAValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
               && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}