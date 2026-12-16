using Pulse.Application.Abstractions;

namespace Pulse.Application.UseCases.Users.SeedAdministrator;

public sealed record SeedAdministratorResult(bool Created, IReadOnlyList<UserAccountError> Errors);
