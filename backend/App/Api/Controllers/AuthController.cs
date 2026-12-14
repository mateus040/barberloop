using Cadeira.App.Configurations;
using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting(ApiConfig.PublicRateLimit)]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<RegisteredShopViewModel>> Register(RegisterViewModel input, CancellationToken ct)
    {
        var (shop, staff) = await auth.RegisterAsync(input, ct);
        await HttpContext.SignInTeamAsync(staff);
        return Created($"/api/public/shops/{shop.Slug}", shop);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginViewModel input, CancellationToken ct)
    {
        var staff = await auth.LoginAsync(input, ct);
        if (staff is null) return Unauthorized();
        await HttpContext.SignInTeamAsync(staff.Value);
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(TeamSession.Scheme);
        return NoContent();
    }
}
