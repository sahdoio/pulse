using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Platform.GetPlatformStatus;

public sealed class GetPlatformStatusUseCase(IDatabaseProbe databaseProbe, TimeProvider timeProvider)
{
    public async Task<PlatformStatus> ExecuteAsync(CancellationToken cancellationToken)
    {
        var databaseAvailable = await databaseProbe.CanConnectAsync(cancellationToken);

        return new PlatformStatus(databaseAvailable, timeProvider.GetUtcNow());
    }
}
