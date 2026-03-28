namespace Qec.Domain.Entities.cs;

public class DocumentSubmitted
{
    public DocumentSubmitted(
        int documentTemplateId,
        int submittedByUserId,
        string filePath
    )
    {
        DocumentTemplateId = documentTemplateId;
        SubmittedByUserId = submittedByUserId;
        FilePath = filePath;
        SubmittedAt = DateTime.UtcNow;
    }

    private DocumentSubmitted() { }

    public int Id { get; set; }


    public int DocumentTemplateId { get; set; }
    public DocumentTemplate DocumentTemplate { get; set; } = null!;
    public int SubmittedByUserId { get; set; }
    public string FilePath { get; set; }
    public DateTime SubmittedAt { get; set; }
    public bool IsApproved { get; set; }
    public bool IsRejected { get; set; }
    public string? Comment { get; set; }
    public void Approved()
    {
        IsApproved = true;
        IsRejected = false;
    }
    public void Reject()
    {
        IsApproved = false;
        IsRejected = true;
    }
    public void PostComment(string comment) => Comment = comment;


}