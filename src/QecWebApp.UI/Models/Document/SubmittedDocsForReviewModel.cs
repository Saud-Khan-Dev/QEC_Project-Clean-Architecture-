namespace QecWebApp.UI.Models.Document;

public class SubmittedDocsForReviewModel
{
    public int Id { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;
    public List<SubmittedDocumentDto> Submissions { get; set; } = new List<SubmittedDocumentDto>();
}

public class SubmittedDocumentDto
{
    public int Id { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public int SubmittedByUserId { get; set; }
}