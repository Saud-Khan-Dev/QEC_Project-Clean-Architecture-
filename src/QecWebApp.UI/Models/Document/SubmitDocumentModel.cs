using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Document;

public class SubmitDocumentModel
{
    [Required(ErrorMessage = "Document template is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid Document Template ID.")]
    public int DocumentTemplateId { get; set; }

    // File name for display / validation
    [Required(ErrorMessage = "Please select a file to upload.")]
    [MaxLength(255, ErrorMessage = "File name is too long.")]
    [FileExtension(AllowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" },
        ErrorMessage = "Only .jpg, .jpeg, .png, .pdf files are allowed.")]
    public string FileName { get; set; } = string.Empty;

    // File content in memory
    [Required(ErrorMessage = "File content is required.")]
    public byte[] FileBuffer { get; set; } = Array.Empty<byte>();

    // File MIME type
    [Required(ErrorMessage = "Content type is required.")]
    public string ContentType { get; set; } = string.Empty;

    // Keywords collected from UI
    public Dictionary<int, string> UserKeywords { get; set; } = new();

}

public class FileExtensionAttribute : ValidationAttribute
{
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
            return new ValidationResult(ErrorMessage ?? "File is required.");

        var filePath = value.ToString()!;
        var extension = Path.GetExtension(filePath).ToLower();

        if (Array.Exists(AllowedExtensions, e => e.ToLower() == extension))
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? $"Invalid file extension: {extension}");
    }
}