using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Pulse.Api.Endpoints.Auth;
using Pulse.Api.Endpoints.Users;
using Pulse.Application.UseCases.Users.SeedAdministrator;
using Pulse.Domain.Users;
using Pulse.Infrastructure.Persistence;

namespace Pulse.IntegrationTests.Support;

/// <summary>The API on its own migrated and seeded database.</summary>
public sealed class IdentityApi : IAsyncDisposable
{
    public const string Password = "integration-test-password";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    private readonly PulseApiFactory _factory;

    private IdentityApi(PulseApiFactory factory) => _factory = factory;

    public static async Task<IdentityApi> StartAsync(PostgresFixture postgres)
    {
        var connection = new NpgsqlConnectionStringBuilder(postgres.ConnectionString)
        {
            Database = $"identity_{Guid.NewGuid():N}",
        };
        var api = new IdentityApi(new PulseApiFactory(connection.ConnectionString));

        await using (var scope = api._factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<PulseDbContext>().Database.MigrateAsync();
        }

        await api.SeedAsync(Password);

        return api;
    }

    public async Task<SeedAdministratorResult> SeedAsync(string? password)
    {
        await using var scope = _factory.Services.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<SeedAdministratorUseCase>()
            .ExecuteAsync(email: null, password, CancellationToken.None);
    }

    /// <summary>Each client keeps its own cookies, like a separate browser.</summary>
    public HttpClient CreateClient() => _factory.CreateClient();

    public async Task<HttpClient> SignInAsync(string email = SeedAdministratorUseCase.DefaultEmail, string password = Password)
    {
        var client = CreateClient();
        (await LoginAsync(client, email, password)).EnsureSuccessStatusCode();

        return client;
    }

    public static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

    public static async Task<UserResponse> CreateUserAsync(
        HttpClient admin,
        string email,
        UserRole role = UserRole.User)
    {
        var response = await admin.PostAsJsonAsync(
            "/api/users", new CreateUserRequest(email, "Someone", role, Password), Json);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<UserResponse>(Json))!;
    }

    public ValueTask DisposeAsync() => _factory.DisposeAsync();
}
