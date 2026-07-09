namespace Qec.Application.Common.Interface.Service.FileExtractionService;

public interface IOcrExtractionService
{
    Task<string> ExtractTextAsync(byte[] imageBytes, string language);
}