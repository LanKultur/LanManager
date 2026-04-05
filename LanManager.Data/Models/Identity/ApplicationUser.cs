using Microsoft.AspNetCore.Identity;

namespace LanManager.Data.Models.Identity;

public class ApplicationUser : IdentityUser
{
    public required string Name { get; set; }
}
