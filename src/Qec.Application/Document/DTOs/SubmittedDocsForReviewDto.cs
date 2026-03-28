namespace Qec.Application.Document.DTOs;

public record SubmittedDocsForReviewDto
    (
     int Id,
     string DocumentTitle,
     List<SubmittedDocumentDto> Submissions
    );



public record SubmittedDocumentDto(
       int Id,
       string FilePath,
       int SubmittedByUserId
);