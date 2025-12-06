namespace Application.Interfaces;

/// <summary>
/// Issues JWT after successful LDAP validation.
/// </summary>
public interface ITokenService
{
    string IssueToken(string username, IEnumerable<string> roles);
}
