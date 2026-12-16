# Pulse

AI-powered application monitoring and incident diagnostics built with C#, ASP.NET Core and Next.js.

Pulse is under construction. The monorepo foundation is ready; monitoring, incidents and the AI analyst come in the next specs of the [project board](https://github.com/users/sahdoio/projects/10).

## Stack

- **Backend:** C#, .NET 10 LTS, ASP.NET Core, Entity Framework Core, PostgreSQL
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
make setup
make dev
```

`make setup` creates `.env`, installs dependencies, starts PostgreSQL and applies migrations.

| Service | Address |
| --- | --- |
| Frontend | http://localhost:3000 |
| API status | http://localhost:5080/api/status |
| OpenAPI document | http://localhost:5080/openapi/v1.json |
| PostgreSQL | `localhost:5437` |

## Commands

Run `make` to list every command. The most common ones:

| Command | Purpose |
| --- | --- |
| `make dev` | Run the API and the frontend |
| `make test` | Run all tests (Docker required) |
| `make lint` | Check formatting, lint and types |
| `make build` | Build both applications |
| `make migration name=AddSomething` | Create a migration |
| `make migrate` | Apply pending migrations |
| `make db-reset` | Delete and recreate the local database |

## Structure

```text
backend/     Modular monolith: Domain, Application, Infrastructure and API
frontend/    Next.js application
```

See [backend/README.md](backend/README.md) for the architecture and [frontend/README.md](frontend/README.md) for the web app. Coding agents should start at [AGENTS.md](AGENTS.md).
