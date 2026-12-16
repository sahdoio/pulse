namespace Pulse.Application.Abstractions;

public interface ISessionManager
{
    /// <summary>
    /// Opens a session. Returns null when the credentials are wrong or the account is
    /// locked or inactive, without telling the cases apart.
    /// </summary>
    Task<UserAccount?> SignInAsync(string email, string password, CancellationToken cancellationToken);

    Task SignOutAsync(CancellationToken cancellationToken);
}
