using DocumentFormat.OpenXml.Packaging;
using Qec.Application.Common.Interface.Service.FileExtractionService;

namespace Qec.Infrastructure.Services.FileExtraction;

public class FileExtraction : IFileExtractionService
{
  public async Task<string> ExtractTextFromFile(Stream stream)
  {
    try
    {
      // 1. Convert .NET Stream to a byte array
      using var ms = new MemoryStream();
      await stream.CopyToAsync(ms);
      // var fileBytes = ms.ToArray();
      using (var doc = WordprocessingDocument.Open(ms, false))
      {
        return doc.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
      }
    }
    catch (Exception e)
    {
      // Simple error handling
      throw new Exception($"Could not read file: {e.Message}");
    }
  }
}