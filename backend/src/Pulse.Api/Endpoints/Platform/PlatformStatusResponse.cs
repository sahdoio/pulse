namespace Pulse.Api.Endpoints.Platform;

public sealed record PlatformStatusResponse(string Status, string Database, DateTimeOffset CheckedAt);
