using System.Security.Claims;

namespace LanManager.Data;
public static class IdentityExtensions
{
    public static string? UserId(this ClaimsPrincipal principal)
    {
        return principal.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier && !x.Properties.ContainsKey("http://schemas.xmlsoap.org/ws/2005/05/identity/claimproperties/ShortTypeName"))?.Value ?? "";
    }
}
