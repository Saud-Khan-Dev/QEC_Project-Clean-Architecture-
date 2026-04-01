namespace Qec.Application.Common.Interface.Service.FileExtractionService;

public interface IFileExtractionService
{
    Task<string> ExtractTextFromFile(Stream stream);
}