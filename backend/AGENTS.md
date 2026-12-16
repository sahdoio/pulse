# Pulse backend

Read [README.md](README.md) for the architecture and patterns.

## Where code goes

| Code | Location |
| --- | --- |
| Entity, value object, domain rule | `Pulse.Domain/<Module>/` |
| Repository contract | `Pulse.Domain/Repositories/` |
| Use case with its input and output | `Pulse.Application/UseCases/<Module>/<Operation>/` |
| Logic shared by use cases | `Pulse.Application/Services/<Module>/` |
| Port for an external dependency | `Pulse.Application/Abstractions/` |
| Repository, EF Core mapping, migration | `Pulse.Infrastructure/Persistence/` |
| Endpoint with its request and response | `Pulse.Api/Endpoints/<Module>/` |

## Rules

- Keep the dependency direction. Domain and Application must not reference EF Core, ASP.NET Core or Infrastructure.
- Endpoints translate HTTP and call one use case. They contain no business rules and never use repositories or `PulseDbContext`.
- Use cases do not call other use cases; extract a service instead.
- Repositories never call `SaveChangesAsync`. The use case commits through `IUnitOfWork`.
- Endpoints require a session by default. Use `AllowAnonymous` or `AuthorizationPolicies` explicitly when that is not enough.
- Do not return domain entities from the API.
- Pass `CancellationToken` through every asynchronous call and use `TimeProvider` for the current time.
- Register services in the `DependencyInjection.cs` of their layer.
- Map entities with `IEntityTypeConfiguration<T>`. Do not edit a migration that is already on `main`.
- Do not name a module `System`; it conflicts with the .NET namespace.
- Package versions live in `Directory.Packages.props`. Warnings are build errors.

## Tests

- Cover use cases and domain rules with unit tests, using small hand-written fakes.
- Cover endpoints and persistence with integration tests on PostgreSQL. Do not use the EF Core in-memory provider.
