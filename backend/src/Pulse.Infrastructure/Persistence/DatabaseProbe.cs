using Pulse.Application.Abstractions;

namespace Pulse.Infrastructure.Persistence;

internal sealed class DatabaseProbe(PulseDbContext context) : IDatabaseProbe
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken) =>
        context.Database.CanConnectAsync(cancellationToken);
}
