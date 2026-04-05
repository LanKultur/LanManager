using LanManager.ApiService.Services;
using LanManager.Data.DTOs;
using LanManager.Data.DTOs.Identity;
using LanManager.Data.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LanManager.ApiService.Controllers.Identity;

[Route("Identity/Account")]
public class AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, IJwtService jwtService) : ControllerBase
{
    private readonly IJwtService _jwtService = jwtService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

    [HttpPost("Login")]
    public async Task<ActionResult<ApplicationUserDto>> LoginAsync([FromBody] LoginDto login)
    {
        if (!ModelState.IsValid) return BadRequest();

        var result = await _signInManager.PasswordSignInAsync(login.Email, login.Password, true, false);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user == null) return NotFound();
            if (!string.IsNullOrEmpty(login.RoleScope) && !await _userManager.IsInRoleAsync(user, login.RoleScope)) return BadRequest();

            var dto = user.SelectDto(login.RoleScope);

            dto.Jwt = await _jwtService.GenerateToken(user, login.RoleScope);

            return new OkObjectResult(dto);
        }
        else if (result.RequiresTwoFactor)
        {
            return new OkObjectResult("No MFA implemented");
        }

        return BadRequest();
    }

    [Authorize]
    [HttpPost("Logout")]
    public async Task<ActionResult> LogoutAsync([FromBody] ApplicationUserDto dto)
    {
        await _signInManager.SignOutAsync();
        return new OkResult();
    }
}
