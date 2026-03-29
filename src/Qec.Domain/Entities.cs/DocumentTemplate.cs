using Qec.Domain.Enums.Roles;

namespace Qec.Domain.Entities.cs;

public class DocumentTemplate
{
  public DocumentTemplate(
      int organizationId,
      string documentTitle,
      string description,
      DateTime startingDateTime,
      DateTime endingDateTime,
      int createdByUserId,
      Role role
      )
  {
    if (string.IsNullOrWhiteSpace(documentTitle))
      throw new ArgumentException("Document title is required");

    if (endingDateTime <= startingDateTime)
      throw new ArgumentException("Ending date must be greater than starting date");

    OrganizationId = organizationId;
    DocumentTitle = documentTitle;
    Description = description;
    StartingDateTime = startingDateTime;
    EndingDateTime = endingDateTime;
    CreatedByUserId = createdByUserId;
    Role = role;
  }

  private DocumentTemplate() { }
  public int Id { get; set; }

  public int OrganizationId { get; set; }
  public string DocumentTitle { get; set; }

  public string Description { get; set; }

  public ICollection<DocumentTemplateKeyword> Keywords { get; set; } = new List<DocumentTemplateKeyword>();
  public ICollection<DocumentSubmitted> Submissions { get; set; } = new List<DocumentSubmitted>();

  public DateTime StartingDateTime { get; set; }
  public DateTime EndingDateTime { get; set; }

  public bool IsActive { get; set; } = true;

  public Role Role { get; set; }

  public int CreatedByUserId { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public bool IsExpired => DateTime.UtcNow > EndingDateTime;
  public void AddKeywords(IList<DocumentTemplateKeyword> keywords)
  {
    foreach (var documentTemplateKeyword in keywords)
    {
      Keywords.Add(documentTemplateKeyword);
    }
  }

  public void AddSubmission(DocumentSubmitted submissions)
  {
    Submissions.Add(submissions);
  }

  public void UpdateDocumentTemplate(
      string documentTitle,
      string description,
      DateTime startingDateTime,
      DateTime endingDateTime,
      Role role
      )
  {
    if (string.IsNullOrWhiteSpace(documentTitle))
      throw new ArgumentException("Document title is required");

    if (endingDateTime <= startingDateTime)
      throw new ArgumentException("Ending date must be greater than starting date");

    DocumentTitle = documentTitle;
    Description = description;
    StartingDateTime = startingDateTime;
    EndingDateTime = endingDateTime;
    Role = role;
  }

  public void UpdateKeywords(IList<DocumentTemplateKeyword> updatedKeywords)
  {
    Keywords = new List<DocumentTemplateKeyword>();
    AddKeywords(updatedKeywords);
  }


}