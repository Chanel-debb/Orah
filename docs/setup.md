# Setting up Orah for development

Orah is an open source AI companion, and its assistant is named Deb.

This guide takes you from a fresh clone to a working development setup on macOS, Windows or Linux. It grows with the code: today it covers the local database and the .NET backend's build and tests. The API and the app get their own sections as they arrive.

## What you need

| Tool | Version | Needed for |
|------|---------|------------|
| Git | any recent | everything |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0.405, or a newer 10.0.4xx | backend |
| Docker Desktop (or Docker Engine with Compose v2) | current | database, running the backend, integration tests |
| Node.js | 26.15.0 | app |
| Android Studio with an emulator, and JDK 17 | current | Android app |
| Xcode | 26.4 or newer, on a Mac | iPhone app |
| gitleaks | 8.30.1 | checking for secrets before each commit |

**For now, Git, the .NET SDK and Docker are enough.** The other tools are for parts that aren't in the repo yet.

To check your .NET SDK, run this from the repo root:

```
dotnet --version
```

If the SDK is missing or too old, the command says which version the repo needs. That version is set in [global.json](../global.json).

## Turn off telemetry (optional)

The .NET command line and the .NET test platform send usage data to Microsoft by default. Orah's CI turns both off. To do the same on your machine, set two environment variables.

**macOS and Linux:** add these lines to `~/.zshrc` (or `~/.bashrc` if you use Bash), then open a new terminal.

```
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export TESTINGPLATFORM_TELEMETRY_OPTOUT=1
```

**Windows:** run these in PowerShell, then open a new terminal.

```powershell
[Environment]::SetEnvironmentVariable('DOTNET_CLI_TELEMETRY_OPTOUT', '1', 'User')
[Environment]::SetEnvironmentVariable('TESTINGPLATFORM_TELEMETRY_OPTOUT', '1', 'User')
```

## The local database

Orah uses PostgreSQL with the pgvector extension. Docker runs it for you, so you don't install PostgreSQL yourself. Docker must be running for these steps.

**Once, after cloning:** copy the local settings file. It holds the local database's user, name and password. They are for your machine only and aren't secrets, and Git ignores your copy.

| System | Command |
|--------|---------|
| macOS and Linux | `cp .env.example .env` |
| Windows (PowerShell) | `Copy-Item .env.example .env` |

**Start the database and apply the migrations:**

```
docker compose run --build --rm migrate
```

This starts the database, waits until it's ready, applies any migrations it doesn't have yet, and stops with the result. The database keeps running afterwards, at `127.0.0.1:5433`, reachable only from your machine. (It uses 5433 instead of PostgreSQL's usual 5432, so it can run next to another PostgreSQL.) Run the same command again whenever you pull new migrations: it applies only the ones that are missing.

**Stop the database:** `docker compose down`. Your data stays in a Docker volume and is there the next time you start it.

**If port 5433 is already in use**, another program on your machine has it. Stop that program, then run the command again.

## Backend checks

CI runs these on every pull request that changes the backend, so run them before you open one. All commands run from the repo root.

| What it does | Command |
|--------------|---------|
| Restore the repo's .NET tools (once, and again when they change) | `dotnet tool restore` |
| Build (warnings are errors) | `dotnet build` |
| Check formatting | `dotnet format --verify-no-changes` |
| Run all tests (Docker must be running) | `dotnet test` |
| Run only the unit tests | `dotnet test --project tests/Orah.Core.Tests` |
| Run only the architecture tests | `dotnet test --project tests/Orah.Architecture.Tests` |

The integration tests start their own database container, separate from the one above, so you don't need to start the local database first. Docker only has to be running.

If the formatting check fails, `dotnet format` fixes it for you.

If an architecture test fails, a project depends on something it shouldn't. The message names it, and [ADR 0007](adr/0007-ports-and-adapters.md) explains the rule.
