using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Auth.Logout;

public sealed class LogoutUseCase(ISessionManager sessions)
{
    public Task ExecuteAsync(CancellationToken cancellationToken) => sessions.SignOutAsync(cancellationToken);
}
