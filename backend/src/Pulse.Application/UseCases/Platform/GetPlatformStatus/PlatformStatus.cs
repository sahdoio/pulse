namespace Pulse.Application.UseCases.Platform.GetPlatformStatus;

public sealed record PlatformStatus(bool DatabaseAvailable, DateTimeOffset CheckedAt)
{
    public bool IsHealthy => DatabaseAvailable;
}
