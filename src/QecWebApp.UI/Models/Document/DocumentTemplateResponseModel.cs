namespace QecWebApp.UI.Models.Document;

public class DocumentTemplateResponseModel
{

    public int Id {get; set; }
    public int OrganizationId { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<KeywordModel> Keywords { get; set; } = new();
    public DateTime StartingDateTime { get; set; }

    public DateTime EndingDateTime { get; set; }

    public int CreatedByUserId { get; set; }

    public string Role { get; set; } = string.Empty;
}

public class KeywordModel
{
    public int Id { get; set; }

    public string Keyword { get; set; } = string.Empty;
}