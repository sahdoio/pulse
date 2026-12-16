using Pulse.Domain.Users;

namespace Pulse.Application.UseCases.Users.UpdateUser;

/// <param name="ActingUserId">The administrator making the change.</param>
public sealed record UpdateUserInput(Guid ActingUserId, Guid UserId, string Name, UserRole Role, bool IsActive);
