public class RejectedDocumentResponseModel
{
  public int Id { get; set; }
  public RejectedDocumentTemplate DocumentTemplate { get; set; } = new();
  public string Comment { get; set; } = string.Empty;
}


public class RejectedDocumentTemplate
{
  public int Id { get; set; }
  public string DocumentTitle { get; set; } = string.Empty;
}