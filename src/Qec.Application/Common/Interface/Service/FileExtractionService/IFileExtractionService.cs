
public interface IFileExtractionService
{
  Task<string> ExtractTextAsync(Stream stream,string fileName);
}