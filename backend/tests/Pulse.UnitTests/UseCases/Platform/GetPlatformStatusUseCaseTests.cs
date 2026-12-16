using Pulse.Application.Abstractions;
using Pulse.Application.UseCases.Platform.GetPlatformStatus;

namespace Pulse.UnitTests.UseCases.Platform;

public class GetPlatformStatusUseCaseTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Health_follows_database_availability(bool databaseAvailable)
    {
        var useCase = new GetPlatformStatusUseCase(new StubProbe(databaseAvailable), new FixedTime());

        var status = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.Equal(databaseAvailable, status.DatabaseAvailable);
        Assert.Equal(databaseAvailable, status.IsHealthy);
        Assert.Equal(Now, status.CheckedAt);
    }

    private sealed class StubProbe(bool available) : IDatabaseProbe
    {
        public Task<bool> CanConnectAsync(CancellationToken cancellationToken) => Task.FromResult(available);
    }

    private sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
