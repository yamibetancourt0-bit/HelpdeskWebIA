using HelpDeskIA2.Dtos;
using HelpDeskIA2.Models;
using HelpDeskIA2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA2.Controllers.API;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(UserManager<User> userManager, SignInManager<User> signInManager, JwtTokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || await userManager.IsLockedOutAsync(user)) return Unauthorized();
        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);
        if (!result.Succeeded) return Unauthorized();
        var token = await tokens.CreateAsync(user);
        return Ok(new LoginResponse(token.Token, token.ExpiresAtUtc));
    }
}
