using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Users.ListUsers;

public sealed class ListUsersUseCase(IUserAccounts accounts)
{
    public Task<IReadOnlyList<UserAccount>> ExecuteAsync(CancellationToken cancellationToken) =>
        accounts.ListAsync(cancellationToken);
}
