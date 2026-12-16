using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Pulse.Api.Endpoints.Users;
using Pulse.Domain.Users;
using Pulse.IntegrationTests.Support;

namespace Pulse.IntegrationTests.Endpoints.Users;

[Collection(PostgresCollection.Name)]
public class UserTests(PostgresFixture postgres)
{
    private const string Email = "person@example.com";

    [Fact]
    public async Task Only_administrators_reach_the_administrative_endpoints()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var user = await IdentityApi.CreateUserAsync(await api.SignInAsync(), Email);

        await AssertAllAsync(api.CreateClient(), user.Id, HttpStatusCode.Unauthorized);
        await AssertAllAsync(await api.SignInAsync(Email), user.Id, HttpStatusCode.Forbidden);

        static async Task AssertAllAsync(HttpClient client, Guid id, HttpStatusCode expected)
        {
            var create = new CreateUserRequest("new@example.com", "New", UserRole.Administrator, IdentityApi.Password);
            var update = new UpdateUserRequest("Someone", UserRole.Administrator, true);
            var password = new ResetUserPasswordRequest(IdentityApi.Password);

            Assert.Equal(expected, (await client.GetAsync("/api/users")).StatusCode);
            Assert.Equal(expected, (await client.PostAsJsonAsync("/api/users", create, IdentityApi.Json)).StatusCode);
            Assert.Equal(expected, (await client.PutAsJsonAsync($"/api/users/{id}", update, IdentityApi.Json)).StatusCode);
            Assert.Equal(expected, (await client.PutAsJsonAsync($"/api/users/{id}/password", password)).StatusCode);
        }
    }

    [Fact]
    public async Task Created_users_can_sign_in()
    {
        await using var api = await IdentityApi.StartAsync(postgres);

        var created = await IdentityApi.CreateUserAsync(await api.SignInAsync(), Email);

        var client = await api.SignInAsync(Email);
        var current = await client.GetFromJsonAsync<UserResponse>("/api/auth/me", IdentityApi.Json);
        Assert.NotNull(current);

        // PostgreSQL stores microseconds, while the Linux clock is more precise.
        Assert.Equal(created.CreatedAt, current.CreatedAt, TimeSpan.FromMicroseconds(1));
        Assert.Equal(created with { CreatedAt = current.CreatedAt }, current);
    }

    [Theory]
    [InlineData("not-an-email", "Someone", IdentityApi.Password, "email")]
    [InlineData("ADMIN@pulse.local", "Someone", IdentityApi.Password, "email")]
    [InlineData(Email, "   ", IdentityApi.Password, "name")]
    [InlineData(Email, "Someone", "short", "password")]
    public async Task Creation_reports_the_invalid_field(string email, string name, string password, string field)
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();

        var response = await admin.PostAsJsonAsync(
            "/api/users", new CreateUserRequest(email, name, UserRole.User, password), IdentityApi.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Equal(field, Assert.Single(problem!.Errors).Key);
    }

    [Fact]
    public async Task Updates_reject_an_incomplete_body()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();
        var user = await IdentityApi.CreateUserAsync(admin, Email);

        var response = await admin.PutAsJsonAsync($"/api/users/{user.Id}", new { name = "Renamed", role = "user" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Deactivation_ends_open_sessions_and_blocks_login_until_reactivated()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();
        var user = await IdentityApi.CreateUserAsync(admin, Email);
        var session = await api.SignInAsync(Email);

        await UpdateAsync(admin, user.Id, UserRole.User, isActive: false);

        Assert.Equal(HttpStatusCode.Unauthorized, (await session.GetAsync("/api/auth/me")).StatusCode);
        var login = await IdentityApi.LoginAsync(api.CreateClient(), Email, IdentityApi.Password);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);

        await UpdateAsync(admin, user.Id, UserRole.User, isActive: true);

        await api.SignInAsync(Email);
    }

    [Fact]
    public async Task Role_changes_apply_to_open_sessions()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();
        var user = await IdentityApi.CreateUserAsync(admin, Email, UserRole.Administrator);
        var session = await api.SignInAsync(Email);
        Assert.Equal(HttpStatusCode.OK, (await session.GetAsync("/api/users")).StatusCode);

        await UpdateAsync(admin, user.Id, UserRole.User, isActive: true);

        Assert.Equal(HttpStatusCode.Forbidden, (await session.GetAsync("/api/users")).StatusCode);
    }

    [Fact]
    public async Task Administrators_cannot_deactivate_themselves()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();
        var self = await admin.GetFromJsonAsync<UserResponse>("/api/auth/me", IdentityApi.Json);

        var response = await admin.PutAsJsonAsync(
            $"/api/users/{self!.Id}", new UpdateUserRequest("Admin", UserRole.Administrator, false), IdentityApi.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Password_reset_replaces_the_password_and_unlocks_the_account()
    {
        const string newPassword = "a-brand-new-password";
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();
        var user = await IdentityApi.CreateUserAsync(admin, Email);
        var session = await api.SignInAsync(Email);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await IdentityApi.LoginAsync(api.CreateClient(), Email, "wrong-password");
        }

        var response = await admin.PutAsJsonAsync(
            $"/api/users/{user.Id}/password", new ResetUserPasswordRequest(newPassword));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await session.GetAsync("/api/auth/me")).StatusCode);
        var oldLogin = await IdentityApi.LoginAsync(api.CreateClient(), Email, IdentityApi.Password);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        await api.SignInAsync(Email, newPassword);
    }

    [Fact]
    public async Task Unknown_users_return_404()
    {
        await using var api = await IdentityApi.StartAsync(postgres);
        var admin = await api.SignInAsync();

        var response = await admin.PutAsJsonAsync(
            $"/api/users/{Guid.NewGuid()}", new UpdateUserRequest("Someone", UserRole.User, true), IdentityApi.Json);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task UpdateAsync(HttpClient admin, Guid id, UserRole role, bool isActive)
    {
        var response = await admin.PutAsJsonAsync(
            $"/api/users/{id}", new UpdateUserRequest("Someone", role, isActive), IdentityApi.Json);

        response.EnsureSuccessStatusCode();
    }
}
