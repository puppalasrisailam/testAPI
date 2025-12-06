using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

/// <summary>
/// LDAP login to obtain JWT for protected endpoints.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ILdapAuthService _ldap;
    private readonly ITokenService _tokens;

    public AuthController(ILdapAuthService ldap, ITokenService tokens) { _ldap = ldap; _tokens = tokens; }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var ok = await _ldap.ValidateAsync(req.Username, req.Password);
        if (!ok) return Unauthorized(new { error = "Invalid LDAP credentials" });

        var roles = await _ldap.GetRolesAsync(req.Username);
        var token = _tokens.IssueToken(req.Username, roles);
        return Ok(new LoginResponse { Token = token });
    }
}
