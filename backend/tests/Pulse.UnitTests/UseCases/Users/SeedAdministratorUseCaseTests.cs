using Pulse.Application.UseCases.Users.SeedAdministrator;
using Pulse.Domain.Users;
using Pulse.UnitTests.Support;

namespace Pulse.UnitTests.UseCases.Users;

public class SeedAdministratorUseCaseTests
{
    private readonly FakeUserAccounts _accounts = new();

    [Theory]
    [InlineData(null, SeedAdministratorUseCase.DefaultEmail)]
    [InlineData("", SeedAdministratorUseCase.DefaultEmail)]
    [InlineData(" owner@example.com ", "owner@example.com")]
    public async Task Creates_the_administrator(string? email, string expectedEmail)
    {
        var result = await ExecuteAsync("a-long-password", email);

        Assert.True(result.Created);
        var account = Assert.Single(_accounts.Accounts.Values);
        Assert.Equal(expectedEmail, account.Email);
        Assert.Equal(expectedEmail, result.Email);
        Assert.Equal(UserRole.Administrator, account.Role);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Fails_without_a_password(string? password)
    {
        var result = await ExecuteAsync(password);

        Assert.False(result.Created);
        Assert.NotEmpty(result.Errors);
        Assert.Empty(_accounts.Accounts);
    }

    [Fact]
    public async Task Does_nothing_when_the_administrator_exists()
    {
        var existing = _accounts.Add(SeedAdministratorUseCase.DefaultEmail, UserRole.Administrator);

        var result = await ExecuteAsync(password: null);

        Assert.False(result.Created);
        Assert.Empty(result.Errors);
        Assert.Equal(existing, Assert.Single(_accounts.Accounts.Values));
    }

    private Task<SeedAdministratorResult> ExecuteAsync(string? password, string? email = null) =>
        new SeedAdministratorUseCase(_accounts).ExecuteAsync(email, password, CancellationToken.None);
}
