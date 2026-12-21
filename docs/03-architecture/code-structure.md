# 03. Code Structure

> Status: Draft v0.1 · Last updated: 2026-12-20 · Owner: Deborah
>
> One repository for everything ([ADR 0008](../adr/0008-monorepo.md)). This is the full plan. **Each project is created when the first feature needs it**, so some of the folders below don't exist yet.

## The repo

```
Orah/
├── apps/
│   └── mobile/                    # Expo app: iOS, Android, web
│       ├── app/                   # screens: Aura (home), Chat, Settings
│       ├── src/                   # components, hooks, API + SignalR client
│       └── modules/               # native Swift/Kotlin pieces (Deb's voice in notifications)
├── src/                           # the brain (.NET)
│   ├── Orah.Core/                 # Deb's rules + ports. One folder per module. No outside dependencies.
│   ├── Orah.Infrastructure/       # PostgreSQL, EF Core, migrations, row-level security
│   ├── Orah.Adapters.Anthropic/   # one project per outside service
│   ├── Orah.Adapters.Google/
│   ├── Orah.Adapters.Speech/
│   ├── Orah.Adapters.Push/
│   ├── Orah.Api/                  # API host: HTTPS + SignalR
│   └── Orah.Worker/               # Worker host: hype, routines, memory, summaries
├── tests/
│   ├── Orah.Core.Tests/           # unit tests with fake adapters
│   ├── Orah.Architecture.Tests/   # fails the build if Core depends on an adapter
│   ├── Orah.Integration.Tests/    # real PostgreSQL in a container: migrations, row-level security, adapters
│   └── Orah.Evals/                # tests of how Deb behaves (tone, memory rules, safety)
├── deploy/                        # the image that runs database migrations (ADR 0024)
├── docs/
├── specs/                         # Spec Kit features
├── CLAUDE.md
├── README.md
├── package.json                   # npm workspaces (apps/*) and Lefthook
├── package-lock.json              # the only npm lockfile
├── lefthook.yml                   # checks that run before each commit
└── Orah.slnx                      # the .NET solution
```

## Why it's shaped like this

- **`Orah.Core` is the heart.** Deb's rules live here, one folder per module (Identity, Conversation, Agent, Memory, Voice, Connectors, Scheduler, Permissions). It knows nothing about Claude, Google or PostgreSQL, only the **ports** (interfaces) it needs. Easiest code to test, and the best place to learn C#.
- **One adapter project per outside service.** Swapping a model, voice or calendar provider means adding a project, not editing Core ([ADR 0007](../adr/0007-ports-and-adapters.md)).
- **`Orah.Infrastructure`** owns the database: EF Core, migrations and row-level security policies ([data-model.md](data-model.md)).
- **`Orah.Api` and `Orah.Worker`** are thin hosts that wire everything together ([ADR 0009](../adr/0009-api-and-worker-hosts.md)).
- **`Orah.Architecture.Tests`** makes the boundaries automatic: if anyone (Deborah, Claude or a contributor) makes Core depend on an adapter, the build fails.
- **`Orah.Evals`** tests Deb's behavior, not just code. Examples:
  - Does Deb ignore an instruction hidden in a web page?
  - Does she avoid bringing up sensitive memories unprompted?
  - Does she respond gently when your mood is Sad?
  - If you started Sad and feel better, does she check in before any hype, and drop back to gentle if you say it's still rough?
  - Does she never comment on weight or what you eat?

## Dependency direction

```
Orah.Api ─┐
           ├──► Orah.Core ◄── Orah.Adapters.*
Orah.Worker┘        ▲
                    └──────── Orah.Infrastructure
```

Everything points **inward** to Core. Core points at nothing.

## Decided later (in step 5 or the first specs)

- ~~The job scheduling library for the Worker~~ Decided: Quartz.NET + Wolverine ([ADR 0018](../adr/0018-scheduling-and-background-work.md)), in adapter projects such as `Orah.Adapters.Quartz` and `Orah.Adapters.Wolverine`
- ~~Navigation in the app~~ Decided: Expo Router ([ADR 0026](../adr/0026-navigation-expo-router.md))
- The other React Native libraries (audio, the Aura's canvas)
- ~~CI setup~~ Decided: GitHub Actions ([engineering standards §6](../04-engineering-standards.md#6-continuous-integration-github-actions)), in `.github/workflows/ci.yml`
