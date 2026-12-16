using Pulse.Domain.Users;

namespace Pulse.Application.UseCases.Users.CreateUser;

public sealed record CreateUserInput(string Email, string Name, UserRole Role, string Password);
