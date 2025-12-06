using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Web.Middleware;

/// <summary>
/// Validates JWT Bearer tokens; attaches user/roles to HttpContext.Items.
/// </summary>
public class JwtAuthMiddleware
{
    private readonly RequestDelegate _next;
    public JwtAuthMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context, IConfiguration cfg)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader["Bearer ".Length..];
            var handler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Security:JwtSecret"]!));
            try
            {
                handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = cfg["Security:JwtIssuer"],
                    ValidAudience = cfg["Security:JwtAudience"],
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out var validatedToken);

                var jwt = (JwtSecurityToken)validatedToken;
                context.Items["UserName"] = jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
                context.Items["Roles"] = jwt.Claims.Where(c => c.Type == "role").Select(c => c.Value).ToList();
            }
            catch { /* invalid token; proceed anonymously */ }
        }
        await _next(context);
    }
}
