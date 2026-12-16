# Pulse

AI-powered application monitoring and incident diagnostics built with C#, ASP.NET Core and Next.js.

Pulse is under construction. The monorepo foundation and user management are ready; monitoring, incidents and the AI analyst come next.

## Stack

- **Backend:** C#, .NET 10 LTS, ASP.NET Core with Identity, Entity Framework Core, PostgreSQL
- **Frontend:** Next.js, React, TypeScript, Tailwind CSS
- **Tests:** xUnit, Testcontainers

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (macOS: `brew install dotnet@10`)
- Node.js 24 (`nvm use`)
- Docker with Compose
- GNU Make

## Getting started

```bash
git clone https://github.com/sahdoio/pulse.git
cd pulse
make go
```

`make go` creates `.env`, starts PostgreSQL, installs dependencies, applies migrations, creates the initial administrator and runs the API and the frontend with hot reload. Use it for the first run and every day after. Stop the apps with `Ctrl+C` and the database with `make down`.

Sign in with the `Administrator__Email` and `Administrator__Password` from `.env`. There is no public registration: administrators create the other users in the **Users** page.

If your `.env` is older than these settings, copy them from `.env.example`.

| Service | Address |
| --- | --- |
| Frontend | http://localhost:3032 |
| API status | http://localhost:5080/api/status |
| OpenAPI document | http://localhost:5080/openapi/v1.json |
| PostgreSQL | `localhost:5437` |

## Commands

Run `make` to list every command. The most common ones:

| Command | Purpose |
| --- | --- |
| `make go` | Start everything |
| `make go-hard` | Wipe the database and start everything |
| `make dev` | Start without reinstalling dependencies |
| `make down` | Stop the database, keeping its data |
| `make test` | Run all tests (Docker required) |
| `make lint` | Check formatting, lint and types |
| `make build` | Build both applications |
| `make db-migration AddSomething` | Create a migration |
| `make db-migrate` | Apply pending migrations |
| `make db-seed` | Create the initial administrator when missing |
| `make db-shell` | Open psql |

## Structure

```text
backend/     Modular monolith: Domain, Application, Infrastructure and API
frontend/    Next.js application
```

See [backend/README.md](backend/README.md) for the architecture and [frontend/README.md](frontend/README.md) for the web app. Coding agents should start at [AGENTS.md](AGENTS.md).
