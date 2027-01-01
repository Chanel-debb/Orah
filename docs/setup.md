# Setting up Orah for development

Orah is an open source AI companion, and its assistant is named Deb.

This guide takes you from a fresh clone to a working development setup on macOS, Windows or Linux. It grows with the code: today it covers the backend (the database, the API and the Worker) and its checks. The app gets its own section when it arrives.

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

## Run the backend

The backend is four parts: PostgreSQL with the pgvector extension, a migration step that sets up the database, the API, and the Worker. Docker runs all of them, so you don't install PostgreSQL yourself. Docker must be running for these steps.

**Once, after cloning:** copy the local settings file. It holds the local database's user, name and password. They are for your machine only and aren't secrets, and Git ignores your copy.

| System | Command |
|--------|---------|
| macOS and Linux | `cp .env.example .env` |
| Windows (PowerShell) | `Copy-Item .env.example .env` |

### Everything in Docker

**Start everything:**

```
docker compose up --build --wait
```

This builds the images, starts the database, applies the migrations, then starts the API and the Worker. It returns when they are all running. The first time takes a few minutes, because Docker downloads the base images.

**Check that it works:**

```
curl http://localhost:5080/v1/health
```

You should see `{"status":"healthy","parts":[{"name":"api","status":"healthy"},{"name":"database","status":"healthy"}]}`. If the database is down, the API answers `503` with `"database"` set to `"unhealthy"`.

**See the logs:** `docker compose logs api` (or `worker`, `db`, `migrate`). Each line is one JSON object.

**Stop everything:** `docker compose down`. Your data stays in a Docker volume and is there the next time you start.

### The API or Worker from an editor

To debug the API or the Worker, run only the database in Docker, and the rest from your editor or the command line.

**1. Start the database and apply the migrations:**

```
docker compose run --build --rm migrate
```

This starts the database, waits until it's ready, applies any migrations it doesn't have yet, and stops with the result. The database keeps running afterwards, at `127.0.0.1:5433`, reachable only from your machine. (It uses 5433 instead of PostgreSQL's usual 5432, so it can run next to another PostgreSQL.) Run the same command again whenever you pull new migrations: it applies only the ones that are missing.

**2. Once: tell the API where the database is.** The connection string goes in .NET user secrets, which live in your user folder, never in the repo. The values are the ones in `.env.example`; if you changed them in your `.env`, use yours.

```
dotnet user-secrets set ConnectionStrings:Orah "Host=localhost;Port=5433;Database=orah;Username=orah;Password=orah-local-only" --project src/Orah.Api
```

**3. Run it:**

| Part | Command |
|------|---------|
| API, at http://localhost:5080 | `dotnet run --project src/Orah.Api` |
| Worker | `dotnet run --project src/Orah.Worker` |

Your editor's Run and Debug button runs the same thing. The API uses the `Orah.Api` profile in `src/Orah.Api/Properties/launchSettings.json`: the Development environment (which reads the user secrets), port 5080, and the Expo web address as the one origin browsers may call it from. In Development, the API also serves its OpenAPI document at http://localhost:5080/openapi/v1.json.

If the API is also running in Docker, stop that one first (`docker compose stop api`), because both use port 5080.

### If something goes wrong

| What you see | What it means | What to do |
|--------------|---------------|------------|
| `required variable ... is missing a value: Copy .env.example to .env first` | There's no `.env` file. | Copy it, as in "Once, after cloning" above. |
| An error that mentions the Docker daemon, `docker.sock` or `dockerDesktopLinuxEngine` | Docker isn't running. | Start Docker Desktop (or the Docker service on Linux), wait until it's ready, and run the command again. |
| `port is already allocated`, `address already in use` or `ports are not available` | Another program has port 5080 (the API) or 5433 (the database). Often it's an API still running from your editor, or another project's container. | Stop that program, then run the command again. To find it: `lsof -i :5080` on macOS and Linux, or `Get-NetTCPConnection -LocalPort 5080` in PowerShell. |
| The API stops at once with `The connection string ConnectionStrings:Orah is not set` | Running from an editor without the user secret. | Do step 2 of "The API or Worker from an editor". |
| `/v1/health` answers `503` with `"database":"unhealthy"` | The API is running, but it can't reach the database. | Check that the database is running (`docker compose ps`) and, when running from an editor, that the user secret has the right port (5433). |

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
