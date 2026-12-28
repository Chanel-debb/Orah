# Contract: developer commands

The setup guide and CI use exactly these commands (FR-029). If one changes, the guide, CI and this file change in the same PR.

All commands run from the repo root unless a folder is named.

## Backend and database

| Purpose | Command | CI job that runs it |
|---------|---------|---------------------|
| One-time: local settings | `cp .env.example .env` (Windows PowerShell: `Copy-Item .env.example .env`) | `compose-smoke` |
| Start database, migrations, API and Worker | `docker compose up --build --wait` | `compose-smoke` |
| Check health | `curl http://localhost:5080/v1/health` | `compose-smoke` |
| Stop everything | `docker compose down` | `compose-smoke` |
| Start only the database and migrations (to run the API or Worker from an editor) | `docker compose run --build --rm migrate` (starts the database too, waits until it's healthy, and exits with the migrations' result) | `compose-smoke` |
| Run the API from the command line | `dotnet run --project src/Orah.Api` | none (covered by the integration tests) |
| Run the Worker from the command line | `dotnet run --project src/Orah.Worker` | none |
| Add a migration | `dotnet ef migrations add <Name> --project src/Orah.Infrastructure` (Infrastructure has a design-time factory, so no host project is needed) | none (new migrations are checked by the integration tests) |

## Backend checks

| Purpose | Command | CI job |
|---------|---------|--------|
| Restore tools | `dotnet tool restore` | `dotnet` (all three systems) |
| Build (warnings are errors) | `dotnet build` | `dotnet` (all three systems) |
| Check formatting | `dotnet format --verify-no-changes` | `dotnet` (all three systems) |
| All tests (unit, architecture, integration; Docker must be running) | `dotnet test` | `dotnet (linux)` |
| Unit and architecture tests only (no Docker needed) | `dotnet test --project tests/Orah.Core.Tests` and `dotnet test --project tests/Orah.Architecture.Tests` | `dotnet (windows)`, `dotnet (macos)` |

## App

| Purpose | Command | CI job |
|---------|---------|--------|
| Install (from the repo root) | `npm ci` | `app`, `native-ios`, `native-android` |
| Web | `npm run web --workspace apps/mobile` | none (covered by `app` tests) |
| Android development build | `npm run android --workspace apps/mobile` (`expo run:android`) | `native-android` builds the same project |
| iPhone development build (Mac only) | `npm run ios --workspace apps/mobile` (`expo run:ios`) | `native-ios` builds the same project |
| Type check | `npm run typecheck --workspace apps/mobile` | `app` |
| Lint | `npm run lint --workspace apps/mobile` | `app` |
| Formatting | `npm run format:check --workspace apps/mobile` | `app` |
| Tests | `npm test --workspace apps/mobile` | `app` |
| Regenerate API types | `npm run api:generate --workspace apps/mobile` | `api-types` (fails if the result differs from what's committed) |

## Repo checks

| Purpose | Command | CI job |
|---------|---------|--------|
| Licenses | `reuse lint` (with the REUSE tool installed, or `pipx run reuse lint`) | `licenses` |
| Secrets in staged changes (before a commit) | Lefthook runs `gitleaks git --staged` | `secrets` scans the PR's commits |

## Required check names

These names are what `main`'s ruleset requires. Renaming a job means updating the ruleset in the same PR.

| Check | Skipped when |
|-------|--------------|
| `pr-title` | never |
| `dotnet (linux)`, `dotnet (windows)`, `dotnet (macos)` | no backend, test or build-config files changed |
| `compose-smoke` | no backend, Dockerfile or compose files changed |
| `app (linux)`, `app (windows)` | no app files changed |
| `api-types` | neither the API nor the app changed |
| `native-ios` | the app's native setup didn't change (always runs on `main`) |
| `native-android` | same |
| `licenses` | never |
| `secrets` | never |
| `dependency-review` | never (passes when no dependency changed) |
| `codeql (csharp)`, `codeql (javascript-typescript)` | never |
| `cla` (existing) | handled by the CLA workflow |

Not required: `images` (runs only on `main`, after merging).
