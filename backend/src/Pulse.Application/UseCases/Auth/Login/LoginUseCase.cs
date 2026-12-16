using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Auth.Login;

public sealed class LoginUseCase(ISessionManager sessions)
{
    public Task<UserAccount?> ExecuteAsync(string email, string password, CancellationToken cancellationToken) =>
        sessions.SignInAsync(email.Trim(), password, cancellationToken);
}
