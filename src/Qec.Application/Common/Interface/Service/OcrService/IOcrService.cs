namespace Qec.Application.Common.Interface.Service.OcrService;

public interface IOcrService
{
    Task<string> ExecuteOcrAsync(byte[] imageBytes, string language);
}