using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Application.UseCases.Users.UpdateUser;

public sealed class UpdateUserUseCase(IUserAccounts accounts)
{
    public async Task<UserAccountResult> ExecuteAsync(UpdateUserInput input, CancellationToken cancellationToken)
    {
        // Keeps at least one active administrator: nobody can remove their own access.
        if (input.ActingUserId == input.UserId)
        {
            if (!input.IsActive)
            {
                return UserAccountResult.Rejected(
                    new UserAccountError("isActive", "You cannot deactivate your own account."));
            }

            if (input.Role != UserRole.Administrator)
            {
                return UserAccountResult.Rejected(
                    new UserAccountError("role", "You cannot remove your own administrator role."));
            }
        }

        return await accounts.UpdateAsync(
            input.UserId,
            input.Name.Trim(),
            input.Role,
            input.IsActive,
            cancellationToken);
    }
}
