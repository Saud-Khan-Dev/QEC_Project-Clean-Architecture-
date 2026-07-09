using DocumentFormat.OpenXml.Packaging;
using Qec.Application.Common.Interface.Service.FileExtractionService;

namespace Qec.Infrastructure.Services.FileExtraction;

public class FileExtraction(IPdfTextExtractor pdfTextExtractor, IOcrExtractionService ocrExtractionService) : IFileExtractionService
{
  public async Task<string> ExtractTextAsync(Stream stream, string fileName)
  {
    if (Path.GetExtension(fileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
    {
      var text = await pdfTextExtractor.ExtractTextAsync(stream);
      if (!string.IsNullOrWhiteSpace(text))
        return text;

      stream.Position = 0;
      var buffer = ((MemoryStream)stream).ToArray();

      await ocrExtractionService.ExtractTextAsync(buffer, "eng");
    }
    var buff = ((MemoryStream)stream).ToArray();
    return await ocrExtractionService.ExtractTextAsync(buff, "eng");
  }
}



