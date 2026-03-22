namespace Qec.Domain.Entities.cs;

public class DocumentTemplate
{
  public DocumentTemplate(
      int organizationId,
      string documentTitle,
      string description,
      ICollection<DocumentTemplateKeyword> keywords,
      DateTime startingDateTime,
      DateTime endingDateTime,
      int createdByUserId)
  {
    if (string.IsNullOrWhiteSpace(documentTitle))
      throw new ArgumentException("Document title is required");

    if (endingDateTime <= startingDateTime)
      throw new ArgumentException("Ending date must be greater than starting date");

    OrganizationId = organizationId;
    DocumentTitle = documentTitle;
    Description = description;
    Keywords = keywords;
    StartingDateTime = startingDateTime;
    EndingDateTime = endingDateTime;
    CreatedByUserId = createdByUserId;
  }

  private DocumentTemplate(){}
  public int Id { get; set; }

  public int OrganizationId { get; set; }
  public string DocumentTitle { get; set; }

  public string Description { get; set; }

  public ICollection<DocumentTemplateKeyword> Keywords { get; set; }

  public DateTime StartingDateTime { get; set; }
  public DateTime EndingDateTime { get; set; }

  public bool IsActive { get; set; } = true;

  public int CreatedByUserId { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public bool IsExpired => DateTime.UtcNow > EndingDateTime;




}