using System.Net;
using System.Net.Http.Json;
using Pulse.Api.Endpoints.Platform;
using Pulse.IntegrationTests.Support;

namespace Pulse.IntegrationTests.Endpoints.Platform;

[Collection(PostgresCollection.Name)]
public class PlatformStatusTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Returns_200_when_database_is_available()
    {
        await using var factory = new PulseApiFactory(postgres.ConnectionString);

        var response = await factory.CreateClient().GetAsync("/api/status");
        var body = await response.Content.ReadFromJsonAsync<PlatformStatusResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("healthy", body?.Status);
        Assert.Equal("available", body?.Database);
    }

    [Fact]
    public async Task Returns_503_when_database_is_unavailable()
    {
        await using var factory = new PulseApiFactory("Host=127.0.0.1;Port=1;Database=none;Username=none;Timeout=2");

        var response = await factory.CreateClient().GetAsync("/api/status");
        var body = await response.Content.ReadFromJsonAsync<PlatformStatusResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("unhealthy", body?.Status);
        Assert.Equal("unavailable", body?.Database);
    }
}
