using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;

    public AuthController(IAuthenticationService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    [Authorize]
    public IActionResult GetMe()
    {
        var username = User.Identity?.Name ?? User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        var roles = User.Claims
            .Where(c => c.Type == "role" || c.Type == "roles")
            .Select(c => c.Value)
            .ToList();

        return Ok(new
        {
            Username = username,
            Roles = roles
        });
    }

    [HttpGet("static-hash")]
    public IActionResult GetStaticHashForSeedValue()
    {
        var adminCreds = PasswordHelper.HashPassword("adminpassword");
        var buyerCreds = PasswordHelper.HashPassword("buyerpassword");


        return Ok(new { adMinHash = adminCreds.Hash, adMinSalt = adminCreds.Salt, buyerHash = buyerCreds.Hash, buyerSalt = buyerCreds.Salt });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {                    
        var res = await _authService.Login(dto);
        return Ok(res);
    }
}