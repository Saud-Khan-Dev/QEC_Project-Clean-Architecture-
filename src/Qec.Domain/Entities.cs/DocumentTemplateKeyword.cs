namespace Qec.Domain.Entities.cs;

public class DocumentTemplateKeyword
{
    public DocumentTemplateKeyword(int documentTemplateId, string keyword)
    {
        DocumentTemplateId = documentTemplateId;
        Keyword = keyword;
    }

    private DocumentTemplateKeyword() { }
    public int Id { get; set; }
    public int DocumentTemplateId { get; set; }
    public string Keyword { get; set; }
    public DocumentTemplate DocumentTemplate { get; set; } = null!;
}