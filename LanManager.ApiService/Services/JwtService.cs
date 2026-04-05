using LanManager.ApiService.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LanManager.Data.Extensions;
using LanManager.Data.Models.Identity;

namespace LanManager.ApiService.Services;

public interface IJwtService
{
    Task<string> GenerateToken(ApplicationUser user, string roleScope);
}

public class JwtService(IOptions<JwtSettings> options, UserManager<ApplicationUser> userManager) : IJwtService
{
    private readonly JwtSettings settings = options.Value;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<string> GenerateToken(ApplicationUser user, string? roleScope)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key ?? ""));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var roles = await _userManager.GetRolesAsync(user);

        List<Claim> claims = [.. new[]
        {
           new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? ""),
           new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        },
        ];

        claims.AddRange(roles.AsQueryable().WhereIf(!string.IsNullOrEmpty(roleScope), x => x == roleScope).Select(x => new Claim(ClaimTypes.Role, x)));

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
