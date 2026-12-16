using Microsoft.AspNetCore.Identity;
using Pulse.Application.Abstractions;
using Pulse.Domain.Users;

namespace Pulse.Infrastructure.Identity;

/// <summary>Persistence model of ASP.NET Core Identity. The email is also the user name.</summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser()
    {
        Id = Guid.CreateVersion7();
    }

    public required string Name { get; set; }

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; init; }

    public UserAccount ToAccount() => new(Id, Email!, Name, Role, IsActive, CreatedAt);
}
