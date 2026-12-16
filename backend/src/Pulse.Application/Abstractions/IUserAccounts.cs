using Pulse.Domain.Users;

namespace Pulse.Application.Abstractions;

/// <summary>
/// User accounts and their credentials. Every write is validated and saved by the
/// identity provider at once, so use cases do not commit a unit of work for it.
/// </summary>
public interface IUserAccounts
{
    Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken);

    Task<UserAccountResult> CreateAsync(
        string email,
        string name,
        UserRole role,
        string password,
        CancellationToken cancellationToken);

    /// <summary>Deactivating an account also ends its open sessions.</summary>
    Task<UserAccountResult> UpdateAsync(
        Guid id,
        string name,
        UserRole role,
        bool isActive,
        CancellationToken cancellationToken);

    /// <summary>Also unlocks the account and ends its open sessions.</summary>
    Task<UserAccountResult> ResetPasswordAsync(Guid id, string password, CancellationToken cancellationToken);
}
