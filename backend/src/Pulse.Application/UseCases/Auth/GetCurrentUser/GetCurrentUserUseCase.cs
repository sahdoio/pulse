using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Auth.GetCurrentUser;

public sealed class GetCurrentUserUseCase(IUserAccounts accounts)
{
    public Task<UserAccount?> ExecuteAsync(Guid userId, CancellationToken cancellationToken) =>
        accounts.FindByIdAsync(userId, cancellationToken);
}
