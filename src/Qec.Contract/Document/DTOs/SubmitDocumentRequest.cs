
namespace Qec.Contract.Document.DTOs;

public record SubmitDocumentRequest(
    int DocumentTemplateId,
    byte[] FileBuffer,
    string FileName,
    string ContentType,
    Dictionary<int, string> UserKeywords
);