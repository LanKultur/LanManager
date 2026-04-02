using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace LanManager.Data.DTOs.Identity;

public class IdentityUserDto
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

public class IdentityUserLimitedDto
{
    public string? Id { get; set; }
    public required string Name { get; init; }
    public required string Email { get; init; }
}

public static class IdentityUserDtoExtensions
{
    public static IdentityUserDto SelectDto(this IdentityUser? user, string roleScope)
    {
        return new() { Email = user?.Email ?? "", Id = user?.Id, RoleScope = roleScope, Name = user?.UserName ?? "" };
    }

    public static IdentityUserLimitedDto SelectLimitedDto(this IdentityUser? user)
    {
        return new() { Email = user?.Email ?? "", Id = user?.Id, Name = user?.UserName ?? "" };
    }
}
