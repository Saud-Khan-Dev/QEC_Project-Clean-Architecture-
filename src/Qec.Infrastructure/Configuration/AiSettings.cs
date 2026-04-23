namespace Qec.Infrastructure.Configuration;

public class AiSettings
{
    public static string SectionName = "Ai";
    public string Key { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;

}