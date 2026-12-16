using System.Net;
using System.Net.Http.Json;
using Pulse.Api.Endpoints.Users;
using Pulse.Application.UseCases.Users.SeedAdministrator;
using Pulse.Domain.Users;
using Pulse.IntegrationTests.Support;

namespace Pulse.IntegrationTests.Endpoints.Auth;

[Collection(PostgresCollection.Name)]
public class AuthTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Login_opens_a_session_and_logout_closes_it()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var client = api.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        var login = await IdentityApi.LoginAsync(client, SeedAdministratorUseCase.DefaultEmail, IdentityApi.Password);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("pulse_session=", cookie);
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);
        var user = await client.GetFromJsonAsync<UserResponse>("/api/auth/me", IdentityApi.Json);
        Assert.Equal(SeedAdministratorUseCase.DefaultEmail, user?.Email);
        Assert.Equal(UserRole.Administrator, user?.Role);

        var logout = await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData(SeedAdministratorUseCase.DefaultEmail, "wrong-password")]
    [InlineData("nobody@example.com", IdentityApi.Password)]
    public async Task Login_rejects_wrong_credentials(string email, string password)
    {
        await using var api = await IdentityApi.StartAsync(postgres);

        var response = await IdentityApi.LoginAsync(api.CreateClient(), email, password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Login_locks_the_account_after_repeated_failures()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var client = api.CreateClient();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await IdentityApi.LoginAsync(client, SeedAdministratorUseCase.DefaultEmail, "wrong-password");
        }

        var response = await IdentityApi.LoginAsync(client, SeedAdministratorUseCase.DefaultEmail, IdentityApi.Password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/register")]
    [InlineData("/api/register")]
    [InlineData("/register")]
    public async Task There_is_no_self_registration(string path)
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var body = new { email = "new@example.com", name = "New", password = IdentityApi.Password };

        // The fallback policy answers first for visitors; an administrator sees that nothing is there.
        var anonymous = await api.CreateClient().PostAsJsonAsync(path, body);
        var admin = await (await api.SignInAsync()).PostAsJsonAsync(path, body);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, admin.StatusCode);
    }

    [Fact]
    public async Task Seeding_again_keeps_the_existing_administrator()
    {
        await using var api = await IdentityApi.StartAsync(postgres);

        var result = await api.SeedAsync("another-long-password");

        Assert.False(result.Created);
        Assert.Empty(result.Errors);
        var admin = await api.SignInAsync();
        var users = await admin.GetFromJsonAsync<UserResponse[]>("/api/users", IdentityApi.Json);
        Assert.Single(users!);
    }
}
