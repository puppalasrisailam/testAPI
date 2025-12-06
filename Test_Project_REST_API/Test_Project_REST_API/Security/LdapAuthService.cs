using Application.Interfaces;

namespace Infrastructure.Security;

/// <summary>
/// Stubbed LDAP validator. Replace with real bind/search using your LDAP server.
/// </summary>
public class LdapAuthService : ILdapAuthService
{
    private readonly IConfiguration _cfg;
    private readonly ILogger<LdapAuthService> _logger;

    public LdapAuthService(IConfiguration cfg, ILogger<LdapAuthService> logger) { _cfg = cfg; _logger = logger; }

    public Task<bool> ValidateAsync(string username, string password)
    {
        // TODO: Implement real LDAP bind using Ldap:Server and BindDnTemplate.
        var ok = !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
        return Task.FromResult(ok);
    }

    public Task<IReadOnlyList<string>> GetRolesAsync(string username)
    {
        // TODO: Map LDAP groups to app roles.
        return Task.FromResult((IReadOnlyList<string>)new List<string> { "Phone.Write", "Phone.Read" });
    }
}
