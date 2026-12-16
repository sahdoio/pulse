# Pulse — development commands.
#
# Hybrid setup: PostgreSQL runs in Docker (compose.yaml); the ASP.NET Core API and the Next.js
# app run on the host with hot reload. Every target loads .env.
#
#   make            list the targets
#   make go         first run / daily start: database, deps, migrations, seed, then API + web

-include .env
export

# Fixed, so it never clashes with the sibling projects. Fails loudly if busy.
WEB_PORT ?= 3032

ConnectionStrings__Pulse ?= Host=localhost;Port=$(POSTGRES_PORT);Database=$(POSTGRES_DB);Username=$(POSTGRES_USER);Password=$(POSTGRES_PASSWORD)

DC          := docker compose
BACKEND     := cd backend &&
WEB         := cd frontend &&
EF          := dotnet ef
EF_PROJECTS := --project src/Pulse.Infrastructure --startup-project src/Pulse.Api

# Positional argument: `make db-migration AddApplications`
ifeq ($(firstword $(MAKECMDGOALS)),db-migration)
ARGS := $(wordlist 2,$(words $(MAKECMDGOALS)),$(MAKECMDGOALS))
$(ARGS):
	@:
endif

.DEFAULT_GOAL := help
.PHONY: help go go-hard env up down restart ps logs setup dev api web \
	db-migrate db-migration db-seed db-status db-reset db-shell \
	test test-unit test-integration lint lint-api lint-web fmt build build-api build-web

help: ## Show this help
	@printf "\nUsage: make <target> [args]\n\n"
	@grep -hE '^[a-zA-Z_-]+:.*?## .*$$' Makefile | awk 'BEGIN {FS = ":.*?## "}; {printf "  \033[36m%-16s\033[0m %s\n", $$1, $$2}'
	@printf "\n"

# ---------------------------------------------------------------------------- lifecycle

go: env up setup db-migrate db-seed dev ## Start everything: database, deps, migrations, seed, API + web

go-hard: env ## Full reset: wipe the database volume, then `make go`
	$(DC) down --volumes
	@$(MAKE) go

env: .env ## Create .env from .env.example when missing

# make creates this file and reloads it before running any target.
.env:
	@cp .env.example .env && echo "Created .env from .env.example"

up: env ## Start PostgreSQL (waits until healthy)
	$(DC) up -d --wait

down: ## Stop the containers (data is kept)
	$(DC) down

restart: down up ## Restart the containers

ps: ## Show the containers
	$(DC) ps

logs: ## Follow the container logs
	$(DC) logs -f --tail=20

setup: ## Restore .NET tools and packages and install npm packages
	$(BACKEND) dotnet tool restore && dotnet restore
	$(WEB) npm install

# ---------------------------------------------------------------------------- run

dev: up db-migrate db-seed ## Run the API and the web app together (hot reload)
	@printf "\n  Web  http://localhost:$(WEB_PORT)\n  API  http://localhost:5080/api/status\n\n"
	@$(MAKE) -j2 api web

api: ## Run only the API (dotnet watch)
	$(BACKEND) dotnet watch --non-interactive --project src/Pulse.Api run

web: ## Run only the web app (next dev)
	$(WEB) npm run dev -- --port $(WEB_PORT)

# ---------------------------------------------------------------------------- database

db-migrate: ## Apply pending migrations
	$(BACKEND) $(EF) database update $(EF_PROJECTS)

db-migration: ## Create a migration: make db-migration AddApplications
	@test -n "$(ARGS)" || { echo "Usage: make db-migration AddApplications"; exit 1; }
	$(BACKEND) $(EF) migrations add $(ARGS) $(EF_PROJECTS) --output-dir Persistence/Migrations

db-seed: ## Create the initial administrator when missing
	$(BACKEND) dotnet run --project src/Pulse.Api -- seed

db-status: ## List migrations and their state
	$(BACKEND) $(EF) migrations list $(EF_PROJECTS)

db-reset: ## Drop the development database, then migrate and seed it again
	$(BACKEND) $(EF) database drop --force $(EF_PROJECTS)
	@$(MAKE) db-migrate db-seed

db-shell: ## Open psql on the development database
	$(DC) exec postgres psql -U $(POSTGRES_USER) -d $(POSTGRES_DB)

# ---------------------------------------------------------------------------- quality

test: test-unit test-integration ## Run all tests (integration tests need Docker)

test-unit: ## Run only the unit tests
	$(BACKEND) dotnet test tests/Pulse.UnitTests

test-integration: ## Run only the integration tests
	$(BACKEND) dotnet test tests/Pulse.IntegrationTests

lint: lint-api lint-web ## Check formatting, lint and types

lint-api:
	$(BACKEND) dotnet format --verify-no-changes

lint-web:
	$(WEB) npm run lint && npm run typecheck

fmt: ## Format the C# code
	$(BACKEND) dotnet format

build: build-api build-web ## Build both applications

build-api:
	$(BACKEND) dotnet build --configuration Release

build-web:
	$(WEB) npm run build
