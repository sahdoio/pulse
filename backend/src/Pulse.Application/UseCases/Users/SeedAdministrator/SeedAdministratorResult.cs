using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Users.SeedAdministrator;

public sealed record SeedAdministratorResult(string Email, bool Created, IReadOnlyList<UserAccountError> Errors);
