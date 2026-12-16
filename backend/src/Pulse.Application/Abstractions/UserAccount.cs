using Pulse.Domain.Users;

namespace Pulse.Application.Abstractions;

public sealed record UserAccount(
    Guid Id,
    string Email,
    string Name,
    UserRole Role,
    bool IsActive,
    DateTimeOffset CreatedAt);
