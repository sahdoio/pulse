# Pulse

Application monitoring and incident diagnostics. Monorepo with a C# backend and a Next.js frontend.

Read the guide for the area you are changing:

- [backend/AGENTS.md](backend/AGENTS.md)
- [frontend/AGENTS.md](frontend/AGENTS.md)

## Workflow

- Work from one spec at a time on the [project board](https://github.com/users/sahdoio/projects/10) (private). Do not implement later specs early.
- Use the `Makefile` commands; run `make` to list them.
- Before finishing, run `make lint`, `make test` and `make build`.
- Use Conventional Commits, for example `feat: add health checks`.
- Write code, comments and documentation in English.

## Rules

- This repository is public. Never commit secrets, `.env` files or personal data.
- Add new environment variables to `.env.example` with a safe placeholder.
- Prefer framework features over new dependencies, and add abstractions only when something uses them.
- Out of scope for the MVP: public sign-up, billing, multi-tenancy, automated remediation and microservices.
