# Setting up Orah for development

Orah is an open source AI companion, and its assistant is named Deb.

This guide takes you from a fresh clone to a working development setup on macOS, Windows or Linux. It grows with the code: today it covers the .NET backend's build and tests. The database, the API and the app get their own sections as they arrive.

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

**For now, Git and the .NET SDK are enough.** The other tools are for parts that aren't in the repo yet.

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

## Backend checks

CI runs these on every pull request that changes the backend, so run them before you open one. All commands run from the repo root.

| What it does | Command |
|--------------|---------|
| Restore the repo's .NET tools (once, and again when they change) | `dotnet tool restore` |
| Build (warnings are errors) | `dotnet build` |
| Check formatting | `dotnet format --verify-no-changes` |
| Run all tests | `dotnet test` |
| Run only the unit tests | `dotnet test --project tests/Orah.Core.Tests` |
| Run only the architecture tests | `dotnet test --project tests/Orah.Architecture.Tests` |

If the formatting check fails, `dotnet format` fixes it for you.

If an architecture test fails, a project depends on something it shouldn't. The message names it, and [ADR 0007](adr/0007-ports-and-adapters.md) explains the rule.
