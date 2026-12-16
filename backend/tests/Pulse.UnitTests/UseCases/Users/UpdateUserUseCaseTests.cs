using Pulse.Application.Abstractions;
using Pulse.Application.UseCases.Users.UpdateUser;
using Pulse.Domain.Users;
using Pulse.UnitTests.Support;

namespace Pulse.UnitTests.UseCases.Users;

public class UpdateUserUseCaseTests
{
    private readonly FakeUserAccounts _accounts = new();

    [Theory]
    [InlineData(UserRole.Administrator, false, "isActive")]
    [InlineData(UserRole.User, true, "role")]
    public async Task Administrators_cannot_remove_their_own_access(UserRole role, bool isActive, string field)
    {
        var admin = _accounts.Add("admin@example.com", UserRole.Administrator);

        var result = await ExecuteAsync(new UpdateUserInput(admin.Id, admin.Id, "Admin", role, isActive));

        Assert.Equal(field, Assert.Single(result.Errors).Field);
        Assert.Equal(admin, _accounts.Accounts[admin.Id]);
    }

    [Fact]
    public async Task Administrators_can_rename_themselves()
    {
        var admin = _accounts.Add("admin@example.com", UserRole.Administrator);

        var result = await ExecuteAsync(
            new UpdateUserInput(admin.Id, admin.Id, "  New name  ", UserRole.Administrator, true));

        Assert.Equal("New name", result.Account?.Name);
    }

    [Fact]
    public async Task Administrators_can_deactivate_and_demote_others()
    {
        var admin = _accounts.Add("admin@example.com", UserRole.Administrator);
        var other = _accounts.Add("other@example.com", UserRole.Administrator);

        var result = await ExecuteAsync(new UpdateUserInput(admin.Id, other.Id, "Other", UserRole.User, false));

        Assert.Equal(UserRole.User, result.Account?.Role);
        Assert.False(result.Account?.IsActive);
    }

    private Task<UserAccountResult> ExecuteAsync(UpdateUserInput input) =>
        new UpdateUserUseCase(_accounts).ExecuteAsync(input, CancellationToken.None);
}
