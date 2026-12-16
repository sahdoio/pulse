-include .env
export

ConnectionStrings__Pulse ?= Host=localhost;Port=$(POSTGRES_PORT);Database=$(POSTGRES_DB);Username=$(POSTGRES_USER);Password=$(POSTGRES_PASSWORD)

EF := dotnet ef
EF_PROJECTS := --project src/Pulse.Infrastructure --startup-project src/Pulse.Api

.DEFAULT_GOAL := help
.PHONY: help setup install db-up db-down db-reset migrate migration dev api web \
	build build-api build-web test test-unit test-integration lint lint-api lint-web

help: ## List available commands
	@awk -F ':.*## ' '/^[a-z-]+:.*## / { printf "  %-18s %s\n", $$1, $$2 }' $(MAKEFILE_LIST)

setup: .env ## Prepare everything for the first run
	@$(MAKE) install db-up migrate

.env:
	cp .env.example .env

install: ## Restore backend and frontend dependencies
	cd backend && dotnet tool restore && dotnet restore
	cd frontend && npm ci

db-up: .env ## Start PostgreSQL
	docker compose up -d --wait

db-down: ## Stop PostgreSQL, keeping its data
	docker compose down

db-reset: ## Delete the local database and recreate it
	docker compose down --volumes
	@$(MAKE) db-up migrate

migrate: ## Apply pending migrations
	cd backend && $(EF) database update $(EF_PROJECTS)

migration: ## Create a migration: make migration name=AddSomething
	@test -n "$(name)" || { echo "Usage: make migration name=AddSomething"; exit 1; }
	cd backend && $(EF) migrations add $(name) $(EF_PROJECTS) --output-dir Persistence/Migrations

dev: db-up ## Run the API and the frontend
	@$(MAKE) -j2 api web

api: ## Run the API on http://localhost:5080
	cd backend && dotnet watch --non-interactive --project src/Pulse.Api run

web: ## Run the frontend on http://localhost:3000
	cd frontend && npm run dev

build: build-api build-web ## Build both applications

build-api:
	cd backend && dotnet build --configuration Release

build-web:
	cd frontend && npm run build

test: test-unit test-integration ## Run all tests (integration tests need Docker)

test-unit: ## Run unit tests
	cd backend && dotnet test tests/Pulse.UnitTests

test-integration: ## Run integration tests
	cd backend && dotnet test tests/Pulse.IntegrationTests

lint: lint-api lint-web ## Check formatting, lint and types

lint-api:
	cd backend && dotnet format --verify-no-changes

lint-web:
	cd frontend && npm run lint && npm run typecheck
