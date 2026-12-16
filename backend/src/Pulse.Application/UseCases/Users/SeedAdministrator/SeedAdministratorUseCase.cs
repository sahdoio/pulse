using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Application.UseCases.Users.SeedAdministrator;

/// <summary>
/// Creates the initial administrator once. Later runs leave the account untouched, so
/// they never undo a password or profile change. A different email creates another account.
/// </summary>
public sealed class SeedAdministratorUseCase(IUserAccounts accounts)
{
    public const string DefaultEmail = "admin@pulse.local";

    public async Task<SeedAdministratorResult> ExecuteAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        email = string.IsNullOrWhiteSpace(email) ? DefaultEmail : email.Trim();

        if (await accounts.FindByEmailAsync(email, cancellationToken) is not null)
        {
            return new SeedAdministratorResult(email, Created: false, []);
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return new SeedAdministratorResult(
                email,
                Created: false,
                [new UserAccountError("password", "The initial administrator password is missing.")]);
        }

        var result = await accounts.CreateAsync(
            email,
            "Administrator",
            UserRole.Administrator,
            password,
            cancellationToken);

        return new SeedAdministratorResult(email, result.Account is not null, result.Errors);
    }
}
