using System.ComponentModel.DataAnnotations;
using Pulse.Domain.Users;

namespace Pulse.Api.Endpoints.Users;

public sealed record CreateUserRequest(
    [Required, StringLength(256)] string Email,
    [Required, StringLength(100)] string Name,
    UserRole Role,
    [Required, StringLength(128)] string Password);

public sealed record UpdateUserRequest(
    [Required, StringLength(100)] string Name,
    UserRole Role,
    bool IsActive);

public sealed record ResetUserPasswordRequest([Required, StringLength(128)] string Password);
