using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Users.CreateUser;

public sealed class CreateUserUseCase(IUserAccounts accounts)
{
    public Task<UserAccountResult> ExecuteAsync(CreateUserInput input, CancellationToken cancellationToken) =>
        accounts.CreateAsync(
            input.Email.Trim(),
            input.Name.Trim(),
            input.Role,
            input.Password,
            cancellationToken);
}
