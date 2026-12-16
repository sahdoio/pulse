# Pulse backend

A modular monolith in C# on .NET 10. Code is organized by layer first and by module inside each layer.

```text
src/
  Pulse.Domain/            Entities, domain rules and repository contracts
  Pulse.Application/       Use cases, services and ports
  Pulse.Infrastructure/    EF Core, repositories and external integrations
  Pulse.Api/               HTTP endpoints and application startup
tests/
  Pulse.UnitTests/         Use cases and domain rules, without I/O
  Pulse.IntegrationTests/  API and persistence against a real PostgreSQL
```

## Dependencies between layers

```text
Api -> Infrastructure -> Application -> Domain
Api -> Application
```

Domain and Application know nothing about HTTP, EF Core or PostgreSQL. `Pulse.Api` references Infrastructure only to register it at startup.

## Patterns

- **Use case:** one class per operation with an `ExecuteAsync` method, in `UseCases/<Module>/<Operation>/`.
- **Repository:** `IRepository<TEntity>` covers basic persistence. An entity that needs its own queries gets a specific interface in Domain and an implementation in Infrastructure.
- **Unit of work:** repositories only track changes; the use case calls `IUnitOfWork.SaveChangesAsync` once to commit.
- **Service:** logic reused by several use cases, in `Pulse.Application/Services/<Module>/`. Create one when the second use case needs it.

`GET /api/status` is the reference example: endpoint, use case, port and infrastructure implementation.

## Configuration

The API requires `ConnectionStrings__Pulse`. The root `Makefile` builds it from `.env`; set it yourself when running from an IDE.

## Migrations

```bash
make db-migration AddSomething
make db-migrate
```

Migrations live in `Pulse.Infrastructure/Persistence/Migrations` and are applied explicitly, never at API startup. `InitialCreate` is intentionally empty: it sets the baseline before the first entities arrive.

On an empty database, EF Core logs one failed query on `__EFMigrationsHistory` before creating that table. This is expected.
