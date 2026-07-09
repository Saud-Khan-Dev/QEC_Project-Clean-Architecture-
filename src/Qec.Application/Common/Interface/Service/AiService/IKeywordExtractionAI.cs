public interface IKeywordExtractionAI
{
  Task<Dictionary<string, string>> ExtractKeywords(string text, List<string> keywords);
}