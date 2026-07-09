public class ExtractedKeywordsFromDocResponseModel
{
  public int DocumentTemplateId { get; set; }
  public Dictionary<string, string> ExtractedKeywordValues { get; set; } = default!;
}