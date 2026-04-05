using LanManager.Data.Models.Identity;
using System.Text.Json.Serialization;

namespace LanManager.Data.DTOs.Identity;

public class ApplicationUserDto
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    [JsonPropertyName("password")]
    public string? Password { get; init; }
    [JsonPropertyName("name")]
    public required string Name { get; init; }
    [JsonPropertyName("email")]
    public required string Email { get; init; }
    [JsonPropertyName("jwt")]
    public string Jwt { get; set; } = string.Empty;
    [JsonPropertyName("roleScope")]
    public required string RoleScope { get; init; }
}

public class ApplicationUserLimitedDto
{
    public string? Id { get; set; }
    public required string Name { get; init; }
    public required string Email { get; init; }
}

public static class ApplicationUserDtoExtensions
{
    public static ApplicationUserDto SelectDto(this ApplicationUser? user, string? roleScope)
    {
        return new() { Email = user?.Email ?? "", Id = user?.Id, RoleScope = roleScope ?? "", Name = user?.UserName ?? "" };
    }

    public static ApplicationUserLimitedDto SelectLimitedDto(this ApplicationUser? user)
    {
        return new() { Email = user?.Email ?? "", Id = user?.Id, Name = user?.UserName ?? "" };
    }
}
