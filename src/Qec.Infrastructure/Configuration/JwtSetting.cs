
namespace Qec.Infrastructure.Configuration;

public class JwtSetting
{
    public static string SectionName { get; set; } = "Jwt";
    public string Secret { get; init; } = null!;
    public string Issuer { get; init; } = null!;
    public string Audience { get; init; } = null!;
    public int ExpiryMinutes { get; init; }
}