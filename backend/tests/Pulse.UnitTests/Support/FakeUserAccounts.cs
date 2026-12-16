using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.UnitTests.Support;

internal sealed class FakeUserAccounts : IUserAccounts
{
    public Dictionary<Guid, UserAccount> Accounts { get; } = [];

    public UserAccount Add(string email, UserRole role)
    {
        var account = new UserAccount(Guid.CreateVersion7(), email, "Someone", role, true, DateTimeOffset.UnixEpoch);
        Accounts.Add(account.Id, account);

        return account;
    }

    public Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Accounts.GetValueOrDefault(id));

    public Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(Accounts.Values.SingleOrDefault(account => account.Email == email));

    public Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<UserAccount>>([.. Accounts.Values]);

    public Task<UserAccountResult> CreateAsync(
        string email,
        string name,
        UserRole role,
        string password,
        CancellationToken cancellationToken) =>
        Task.FromResult(UserAccountResult.Success(Add(email, role)));

    public Task<UserAccountResult> UpdateAsync(
        Guid id,
        string name,
        UserRole role,
        bool isActive,
        CancellationToken cancellationToken)
    {
        if (!Accounts.TryGetValue(id, out var account))
        {
            return Task.FromResult(UserAccountResult.NotFound);
        }

        Accounts[id] = account with { Name = name, Role = role, IsActive = isActive };

        return Task.FromResult(UserAccountResult.Success(Accounts[id]));
    }

    public Task<UserAccountResult> ResetPasswordAsync(
        Guid id,
        string password,
        CancellationToken cancellationToken) => throw new NotSupportedException();
}
