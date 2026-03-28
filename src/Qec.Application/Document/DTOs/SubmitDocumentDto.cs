namespace Qec.Application.Document.DTOs;

public record SubmitDocumentDto(
    int DocumentTemplateId,
    byte[] FileBuffer,
    string FileName,
    string ContentType,
    Dictionary<int, string> UserKeywords
);