using Microsoft.AspNetCore.Identity;
using Pulse.Application.Abstractions;

namespace Pulse.Infrastructure.Identity;

internal sealed class SessionManager(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : ISessionManager
{
    public async Task<UserAccount?> SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            // Spend the same time as a real check, so timing does not reveal which emails exist.
            userManager.PasswordHasher.HashPassword(new ApplicationUser { Name = string.Empty }, password);
            return null;
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return null;
        }

        await signInManager.SignInAsync(user, isPersistent: false);

        return user.ToAccount();
    }

    public Task SignOutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return signInManager.SignOutAsync();
    }
}
