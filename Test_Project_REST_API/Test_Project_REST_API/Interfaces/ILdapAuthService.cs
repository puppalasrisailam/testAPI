namespace Application.Interfaces;

/// <summary>
/// LDAP validation and group-to-role mapping.
/// </summary>
public interface ILdapAuthService
{
    Task<bool> ValidateAsync(string username, string password);
    Task<IReadOnlyList<string>> GetRolesAsync(string username);
}
