using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Api.Endpoints.Users;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string Name,
    UserRole Role,
    bool IsActive,
    DateTimeOffset CreatedAt)
{
    public static UserResponse From(UserAccount account) =>
        new(account.Id, account.Email, account.Name, account.Role, account.IsActive, account.CreatedAt);
}
