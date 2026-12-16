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

The session cookies are encrypted with ASP.NET Core Data Protection keys, which live in the home directory of the user running the API by default.

## Authentication and users

ASP.NET Core Identity stores the users and issues the `pulse_session` cookie. It lives in `Pulse.Infrastructure/Identity`, behind the `IUserAccounts` and `ISessionManager` ports.

- Every endpoint requires a session by default. Public ones opt out with `AllowAnonymous`; administrative ones require `AuthorizationPolicies.Administrator`.
- A session lasts 8 hours. It is checked against the database on every request, so deactivating a user, changing a role or resetting a password applies at once.
- Five wrong passwords lock an account for five minutes. Login gives the same answer for wrong credentials, locked and inactive accounts.
- `IUserAccounts` saves each write by itself, because Identity validates and commits together. It does not use `IUnitOfWork`.

`make db-seed` creates the initial administrator from `Administrator__Email` (default `admin@pulse.local`) and `Administrator__Password`. Running it again changes nothing, even if the password in the environment is different. A different email creates another administrator and keeps the first one.

| Endpoint | Access |
| --- | --- |
| `POST /api/auth/login` | Public |
| `POST /api/auth/logout`, `GET /api/auth/me` | Signed-in users |
| `GET`, `POST /api/users` | Administrators |
| `PUT /api/users/{id}`, `PUT /api/users/{id}/password` | Administrators |

## Migrations

```bash
make db-migration AddSomething
make db-migrate
```

Migrations live in `Pulse.Infrastructure/Persistence/Migrations` and are applied explicitly, never at API startup. `InitialCreate` is intentionally empty: it sets the baseline before the first entities arrive.

On an empty database, EF Core logs one failed query on `__EFMigrationsHistory` before creating that table. This is expected.
