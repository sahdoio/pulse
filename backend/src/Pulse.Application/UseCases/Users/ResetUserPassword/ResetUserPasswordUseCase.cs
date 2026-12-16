using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Users.ResetUserPassword;

public sealed class ResetUserPasswordUseCase(IUserAccounts accounts)
{
    public Task<UserAccountResult> ExecuteAsync(Guid userId, string password, CancellationToken cancellationToken) =>
        accounts.ResetPasswordAsync(userId, password, cancellationToken);
}
