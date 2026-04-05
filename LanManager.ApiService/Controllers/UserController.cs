using LanManager.Data.DTOs.Identity;
using LanManager.Data.Models.Identity;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LanManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(UserManager<ApplicationUser> userManager, ILogger<UserController> logger) : ControllerBase
{
    private ILogger<UserController> _logger = logger;
    private UserManager<ApplicationUser> _userManager = userManager;

    [HttpPost]
    public async Task<ActionResult> PostCreateUserAsync([FromBody] ApplicationUserDto dto)
    {
        ApplicationUser identityUser = new()
        {
            Email = dto.Email,
            UserName = dto.Email,
            Name = dto.Name,
        };

        if (string.IsNullOrEmpty(dto.Password))
        {
            return BadRequest();
        }

        var result = await _userManager.CreateAsync(identityUser, dto.Password);
        if (result.Errors.Any()) return BadRequest(result.Errors);

        var roleResult = await _userManager.AddToRoleAsync(identityUser, dto.RoleScope);
        if (roleResult.Errors.Any()) return BadRequest(roleResult.Errors);

        return new CreatedResult();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("add-to-role/{role}")]
    public async Task<ActionResult> PutAddToRole(string role, [FromBody] ApplicationUserLimitedDto dto)
    {
        if (dto?.Id == null) return BadRequest();

        var user = await _userManager.FindByIdAsync(dto.Id);
        var roles = Roles.AllRoles;
        if (user != null && roles.Contains(role) && !await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.AddToRoleAsync(user, role);
        }
        return new NoContentResult();
    }
}
