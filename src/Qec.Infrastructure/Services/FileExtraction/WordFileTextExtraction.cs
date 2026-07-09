using DocumentFormat.OpenXml.Packaging;
using Qec.Application.Common.Interface.Service.FileExtractionService;

public class WordFileTextExtraction : IWordFileExtraction
{
  public async Task<string> ExtractTextAsync(Stream stream)
  {
    {
      try
      {
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        using (var doc = WordprocessingDocument.Open(ms, false))
        {
          return doc.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
        }
      }
      catch (Exception e)
      {
        throw new Exception($"Could not read file: {e.Message}");
      }
    }
  }
}