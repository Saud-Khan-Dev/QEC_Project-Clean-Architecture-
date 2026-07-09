public interface IWordFileExtraction
{
  Task<string> ExtractTextAsync(Stream stream);

}