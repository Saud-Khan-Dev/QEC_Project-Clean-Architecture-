using FluentValidation;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Validators;

public class DocumentSubmitDtoValidator : AbstractValidator<SubmitDocumentDto>
{
    public DocumentSubmitDtoValidator()
    {
        RuleFor(x => x.DocumentTemplateId)
            .NotEmpty().WithMessage("DocumentTemplateId is required")
            .GreaterThan(0).WithMessage("Invalid DocumentTemplateId");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File is required")
            .MaximumLength(500).WithMessage("File path too long")
            .Must(BeAValidFileExtension)
            .WithMessage("Only .jpg, .png, .pdf files are allowed");
    }

    private bool BeAValidFileExtension(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png",".pdf" };

        var extension = Path.GetExtension(filePath).ToLower();

        return allowedExtensions.Contains(extension);
    }
}