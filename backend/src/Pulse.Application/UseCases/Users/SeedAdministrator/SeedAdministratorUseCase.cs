using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Application.UseCases.Users.SeedAdministrator;

/// <summary>
/// Creates the initial administrator once. Later runs leave the account untouched, so
/// they never undo a password or profile change.
/// </summary>
public sealed class SeedAdministratorUseCase(IUserAccounts accounts)
{
    public const string Email = "admin@pulse.local";

    public async Task<SeedAdministratorResult> ExecuteAsync(string? password, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(Email, cancellationToken) is not null)
        {
            return new SeedAdministratorResult(Created: false, []);
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return new SeedAdministratorResult(
                Created: false,
                [new UserAccountError("password", "The initial administrator password is missing.")]);
        }

        var result = await accounts.CreateAsync(
            Email,
            "Administrator",
            UserRole.Administrator,
            password,
            cancellationToken);

        return new SeedAdministratorResult(result.Account is not null, result.Errors);
    }
}
