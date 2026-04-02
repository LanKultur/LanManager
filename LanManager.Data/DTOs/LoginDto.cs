namespace LanManager.Data.DTOs;

public class LoginDto
{
    public required string Email { get; init; }
    public required string Password { get; init; }
    public string? RoleScope { get; init; }
}
