namespace LanManager.ApiService.Configuration;
public class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public string? Authority { get; init; }
    public string? Audience { get; init; }
    public string? Key { get; set; }
    public string? Issuer { get; set; }
}
