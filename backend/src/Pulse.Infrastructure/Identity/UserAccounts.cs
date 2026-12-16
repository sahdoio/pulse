using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Infrastructure.Identity;

// UserManager takes no CancellationToken: AspNetUserManager uses the one of the current request.
internal sealed class UserAccounts(UserManager<ApplicationUser> userManager, TimeProvider timeProvider) : IUserAccounts
{
    public async Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        (await FindAsync(id, cancellationToken))?.ToAccount();

    public async Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return (await userManager.FindByEmailAsync(email))?.ToAccount();
    }

    public async Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .ToListAsync(cancellationToken);

        return [.. users.Select(user => user.ToAccount())];
    }

    public async Task<UserAccountResult> CreateAsync(
        string email,
        string name,
        UserRole role,
        string password,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            Name = name,
            Role = role,
            CreatedAt = timeProvider.GetUtcNow(),
        };

        return ToResult(user, await userManager.CreateAsync(user, password));
    }

    public async Task<UserAccountResult> UpdateAsync(
        Guid id,
        string name,
        UserRole role,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);
        if (user is null)
        {
            return UserAccountResult.NotFound;
        }

        var deactivated = user.IsActive && !isActive;
        user.Name = name;
        user.Role = role;
        user.IsActive = isActive;

        // A new security stamp invalidates every open session. It saves the other changes too.
        return ToResult(user, deactivated
            ? await userManager.UpdateSecurityStampAsync(user)
            : await userManager.UpdateAsync(user));
    }

    public async Task<UserAccountResult> ResetPasswordAsync(
        Guid id,
        string password,
        CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);
        if (user is null)
        {
            return UserAccountResult.NotFound;
        }

        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        return ToResult(user, await userManager.ResetPasswordAsync(user, token, password));
    }

    private Task<ApplicationUser?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        userManager.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    private static UserAccountResult ToResult(ApplicationUser user, IdentityResult result)
    {
        if (result.Succeeded)
        {
            return UserAccountResult.Success(user.ToAccount());
        }

        // The user name mirrors the email, so its errors only repeat the email ones.
        return UserAccountResult.Rejected(
        [
            .. result.Errors
                .Where(error => !error.Code.Contains("UserName", StringComparison.Ordinal))
                .Select(error => new UserAccountError(FieldOf(error.Code), error.Description)),
        ]);
    }

    private static string FieldOf(string code) =>
        code.StartsWith("Password", StringComparison.Ordinal) ? "password"
        : code.Contains("Email", StringComparison.Ordinal) ? "email"
        : "account";
}
