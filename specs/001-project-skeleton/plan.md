# Implementation Plan: Project skeleton

**Branch**: `docs/plan-project-skeleton` (the plan; the code comes in the PRs below) | **Date**: 2026-12-15 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-project-skeleton/spec.md`

## Summary

Build the empty Orah skeleton from [code-structure.md](../../docs/03-architecture/code-structure.md) so milestone 1 starts with Deb, not setup. It has four parts:

- **Backend:** a .NET 10 solution with Core, Infrastructure, the API and the Worker. The database runs in Docker Compose, migrations run as their own step, and the API offers a `/v1/health` check.
- **App:** an Expo SDK 58 app that runs as a development build on iPhone and Android and in a browser. It shows whether it can reach the health check.
- **CI:** one GitHub Actions workflow that checks every PR (build, format, tests, architecture rules, licenses, secrets, PR title, API types, dependency licenses, CodeQL), with native app builds only when the native setup changes. Backend checks run on Linux, Windows and macOS, and app checks on Linux and Windows ([R22](research.md#r22-every-operating-system)).
- **Upkeep:** Dependabot, a local secret check before each commit, and container image builds on `main`.

No new tech is chosen here. Versions are pinned and checked as of today in [research.md](research.md). Three decisions are big enough for ADRs, and those get written before the code that depends on them.

The work lands in **9 small PRs**, each leaving `main` working and checked by CI.

## Technical Context

**Language/Version**: C# on .NET 10 (SDK 10.0.405, runtime 10.0.16). TypeScript 6.0.3 on Node 26.15.0 LTS.

**Primary Dependencies**: ASP.NET Core 10 (minimal APIs, built-in OpenAPI, health checks). EF Core 10.0.16 with Npgsql 10.0.4 and EFCore.NamingConventions 10.0.1. Expo SDK 58 (React Native 0.88.2, React 19.3.0, Expo Router, expo-dev-client). openapi-typescript 7.13.0 and openapi-fetch 0.17.0. Full list with licenses: [research.md §1](research.md#1-versions).

**Storage**: PostgreSQL 18 with pgvector 0.8.6, matching what RDS supports for stage 1. One migration (enables `vector`). No tables yet.

**Testing**: xUnit v3 4.0.4 on the .NET 10 test runner. ArchUnitNET 0.13.5. Testcontainers 4.17.0 with real PostgreSQL. Jest 30 with jest-expo and React Native Testing Library 14.

**Target Platform**: Backend in Linux containers (amd64 and arm64). App on iOS 16.4+, Android 7+ and current browsers. Contributors on macOS, Windows or Linux (iPhone builds need a Mac).

**Project Type**: Monorepo ([ADR 0008](../../docs/adr/0008-monorepo.md)): a .NET modular monolith with two hosts, plus an Expo app.

**Performance Goals**: The health check answers in under 1 second normally, and within about 2 seconds when the database is down (its timeout). The app gives up after 5 seconds. A typical PR's checks finish in under 15 minutes (SC-005). The app recovers within 10 seconds of "try again" (SC-006).

**Constraints**: No user data. No new outside service ([ADR 0021](../../docs/adr/0021-privacy-architecture.md)). Permissive dependencies only. Every check works on fork PRs without secrets. Nothing secret in tracked files.

**Scale/Scope**: 4 backend projects, 3 test projects, 1 app screen, 1 endpoint, 1 CI workflow (plus the existing CLA workflow), and about 15 required checks (the `dotnet` and `app` checks run once per operating system).

## Constitution Check

*GATE: checked before research and again after design. Both pass.*

| Principle or rule | How this plan meets it | Result |
|-------------------|------------------------|--------|
| **I. In your corner, honestly** | No Deb behavior yet. The placeholder text is plain and not in Deb's voice. | Pass (not affected) |
| **II. Looks out for you** | No check-ins or moods yet. The app fails safe: it always says plainly when it can't reach the backend, and never shows a blank screen. | Pass |
| **III. Trust first** | No outside content, no actions. | Pass (not affected) |
| **IV. Privacy we can prove** | No user data and no new outside service, so ADR 0021's table is unchanged. Logs hold event names only, never connection strings or exception text. The health check reveals only healthy or unhealthy. CI and the guide turn off .NET, test platform and Expo telemetry. No tables, so `user_id` doesn't apply yet. | Pass |
| **V. Built to last** | Ports and adapters enforced from the first PR by architecture tests that also cover future projects (R19). Three long-lasting choices get ADRs first (below). Versions chosen for the long run: .NET 10 LTS, Node 26 LTS, PostgreSQL matching RDS. | Pass, once ADRs 0024 to 0026 are accepted |
| **VI. Everyone can use it** | iPhone, Android and web from the first app PR. Accessibility labels, text scaling and announced state changes, checked by app tests. | Pass |
| **VII. Test-first core** | `SystemHealth` in Core is written test-first by Deborah. No real clock is used. Integration tests use a local PostgreSQL container, never a live outside service. | Pass |
| **Hard limits** | Money, deletion, one chat: not affected. Secrets: `.env` is git-ignored, gitleaks runs in CI and before each commit. Licenses: every package checked at its exact version (research §1); the REUSE tool's GPL license only matters inside CI (R12). Scope: this is the roadmap's Foundations item, not new scope. | Pass |
| **Workflow** | Spec, then plan, then tasks. Every change is a PR with a Conventional Commits title, AI help disclosed, and a threat model check (below). | Pass |

**Post-design re-check:** the design (data model, contracts, quickstart) added nothing that changes the table. The one new public surface, the health check, is covered under IV and in the threat model check. No violations, so Complexity Tracking is empty.

## ADRs this plan needs

Written and accepted **before** the PR that depends on them (PR 0). Claude drafts them, Deborah decides.

| ADR | Decision | Why it's ADR-sized | Needed by |
|-----|----------|--------------------|-----------|
| **0024** Database migrations run as their own step | An EF Core migration bundle runs once before the API and Worker start, never inside them ([R6](research.md#r6-how-migrations-run-adr-needed)) | Sets how every schema change reaches every deployment stage. Lets the API run without rights to change the schema, which row-level security will want. | PR 2 |
| **0025** Native app projects are generated, not committed | `ios/` and `android/` come from `expo prebuild`. Native code lives in `modules/` and config plugins ([R4](research.md#r4-native-app-projects-generated-not-committed-adr-needed)) | Decides how every native piece (ADR 0011's voice in notifications, later widgets and the wake word) gets built, and how SDK upgrades go | PR 4 |
| **0026** Screens and navigation with Expo Router | Screens in `app/` with Expo Router ([R3](research.md#r3-screens-and-navigation-expo-router-adr-needed)) | code-structure.md left navigation "decided later", and it shapes every screen | PR 4 |

**Considered, and not ADR-sized** (written down in research.md so nothing is decided quietly): Node 26 over 24 (R2), PostgreSQL 18 and pgvector 0.8.6 following RDS (R5), noble-chiseled images (R7), the .NET 10 test runner (R8), npm workspaces (R13), `Orah.slnx` (R15), the gitleaks CLI instead of its action (R12), required-but-skippable checks (R12). Each is a version or tooling detail that can change in an ordinary PR. If you'd rather have any of them as an ADR, R5 is the strongest candidate.

## Project Structure

### Documentation (this feature)

```text
specs/001-project-skeleton/
├── spec.md
├── plan.md               # this file
├── research.md           # versions, licenses, decisions R1 to R21
├── data-model.md         # SystemHealth, health response, app connection state
├── quickstart.md         # how to prove each story works
├── contracts/
│   ├── health-v1.openapi.yaml
│   └── dev-commands.md   # commands shared by the setup guide and CI, plus required check names
├── checklists/requirements.md
└── tasks.md              # next step: /speckit-tasks
```

### Source code (repository root)

```text
Orah/
├── global.json                      # SDK 10.0.405, test runner
├── Directory.Build.props            # warnings as errors, nullable, analyzers
├── Directory.Packages.props         # central package versions
├── .editorconfig
├── .config/dotnet-tools.json        # dotnet-ef 10.0.16
├── Orah.slnx
├── compose.yaml                     # db, migrate, api, worker
├── .env.example                     # local-only values, no real secrets
├── .nvmrc                           # 26.15.0
├── package.json                     # npm workspaces: apps/*, plus lefthook
├── package-lock.json
├── lefthook.yml
├── src/
│   ├── Orah.Core/                   # SystemHealth. No package references at all.
│   ├── Orah.Infrastructure/         # OrahDbContext, Migrations/Initial, naming conventions
│   ├── Orah.Api/                    # /v1/health, OpenAPI, CORS, ProblemDetails, Dockerfile
│   │   └── openapi/orah-api-v1.json # generated at build, committed
│   └── Orah.Worker/                 # BackgroundService that logs worker_started, Dockerfile
├── deploy/
│   └── migrate.Dockerfile           # builds and runs the migration bundle
├── tests/
│   ├── Orah.Core.Tests/             # SystemHealth rules
│   ├── Orah.Architecture.Tests/     # R19: references, type rules, completeness
│   └── Orah.Integration.Tests/      # migrations, health check against real PostgreSQL
├── apps/
│   └── mobile/
│       ├── app/                     # Expo Router: _layout.tsx, index.tsx (the connection screen)
│       ├── src/
│       │   ├── api/                 # schema.ts (generated), client.ts (openapi-fetch)
│       │   ├── config/              # backend address (R10)
│       │   └── connection/          # connection state and its tests
│       ├── assets/                  # Expo template images (0BSD, annotated in REUSE.toml)
│       ├── app.json
│       └── package.json
├── docs/
│   ├── setup.md                     # the one setup guide
│   └── adr/0024…0026
└── .github/
    ├── workflows/ci.yml             # every check except the PR title and the CLA
    ├── workflows/pr-title.yml       # reruns when a title is edited (research R12)
    └── dependabot.yml
```

**Structure decision:** the monorepo layout from code-structure.md, with only the projects that hold something now (spec Q2). Adapter projects and `Orah.Evals` come with the first feature that needs them. Two additions to that doc: `deploy/` for the migration image (it belongs to no single project), and root files for npm workspaces and Lefthook. PR 1 updates code-structure.md (FR-001a, plus `Orah.sln` becoming `Orah.slnx`).

## Implementation in pull requests

Each PR leaves `main` building and green. CI grows with the code, so nothing merges unchecked. After each PR merges, its new check names are added to `main`'s ruleset (a manual step in GitHub settings, done by Deborah).

"Who writes it" follows [CLAUDE.md](../../CLAUDE.md). It's a suggestion: Deborah decides.

| # | PR title | Story | What's in it | Why `main` still works after | Who writes it |
|---|----------|-------|--------------|-------------------------------|---------------|
| 0 | `docs(adr): migrations step, generated native projects, Expo Router` | all | ADRs 0024, 0025, 0026 | Docs only | Claude drafts, Deborah decides |
| 1 | `build: add the .NET solution, Core and architecture tests` | 1, 3 | `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, tool manifest, `Orah.slnx`, `Orah.Core` with `SystemHealth`, `Orah.Core.Tests`, `Orah.Architecture.Tests` (all three rule kinds), `.gitattributes`, `ci.yml` with the `changes` job and the `dotnet` job on Linux, Windows and macOS, code-structure.md update, `docs/setup.md` started (prerequisites, backend checks) | Builds and tests pass. The three `dotnet` checks become required. | **Deborah** writes `SystemHealth` test-first. Claude drafts the build config, architecture tests and CI, and Deborah goes through them line by line. |
| 2 | `feat(infra): add the database, first migration and integration tests` | 1 | `Orah.Infrastructure` (DbContext, snake_case, `Initial` migration), `Orah.Integration.Tests` (migrations apply, `vector` exists, and the test image matches `compose.yaml`), `compose.yaml` with `db` and `migrate`, `deploy/migrate.Dockerfile`, `.env.example`, guide section | Nothing runs the database except tests and Compose, and both are new | **Deborah** writes the DbContext and migration (new to her). Claude drafts Compose, the Dockerfile and test plumbing. |
| 3 | `feat(api): add the API and Worker with the health check` | 1 | `Orah.Api` (`/v1/health`, OpenAPI file at build, CORS, ProblemDetails, JSON logs), `Orah.Worker`, their Dockerfiles, `api` and `worker` in Compose, integration tests for healthy, unhealthy and "no details leak", the `compose-smoke` job, threat model note (below), guide section | Story 1 complete. `compose-smoke` becomes required. | **Deborah** writes the health endpoint and the mapping to `SystemHealth`. Claude drafts the Dockerfiles, Compose and CI. |
| 4 | `feat(mobile): add the Expo app with the connection screen` | 2 | `.nvmrc`, root `package.json` (workspaces), `apps/mobile` from Expo's SDK 58 template with Expo Router and expo-dev-client, ESLint, Prettier, Jest, `api:generate` and `schema.ts`, backend address (R10), the screen and its three states, tests including accessibility, `.gitignore` for native folders, REUSE annotation for template assets, `app` (Linux and Windows) and `api-types` jobs, guide section | The app is new and checked by CI. Checked by hand on web, Android and iPhone. | **Deborah** writes the screen and connection logic (React Native is familiar). Claude drafts config and the CI jobs. |
| 5 | `ci(mobile): build the iPhone and Android apps when native setup changes` | 2, 3 | `native-ios` and `native-android` jobs (R20), skipped unless the native setup changes, always run on `main` | Both jobs skip on PRs that don't touch the native setup, so nothing waits | Claude drafts |
| 6 | `ci: check PR titles, licenses, secrets, dependencies and code scanning` | 3 | `pr-title`, `licenses`, `secrets`, `dependency-review`, `codeql` jobs. All required checks added to the ruleset. The 10 test PRs from [quickstart.md](quickstart.md#story-3-checks-on-every-pr-p3), including one from a fork. | Story 3 complete | Claude drafts. **Deborah** updates the ruleset and opens the fork test PR. |
| 7 | `chore: add Dependabot, Lefthook and image builds on main` | 4 | `dependabot.yml` (weekly groups, Expo packages grouped together, ignore rules for .NET 11 majors and for PostgreSQL and pgvector above RDS), `lefthook.yml` with gitleaks, `images` job (amd64 and arm64, not published) | Story 4 complete | Claude drafts |
| 8 | `docs: finish the setup guide after fresh-machine tests` | all | Troubleshooting section, telemetry opt-outs, links from README and CONTRIBUTING, SC-001 and SC-002 results, roadmap's skeleton item ticked | Docs only | Claude drafts. Deborah runs the fresh-machine tests on macOS and Linux. A Windows test is asked for in a "help wanted" issue and doesn't block. |

**Size check:** PRs 2, 3 and 4 are the largest. If one grows past what's comfortable to review, PR 3 splits into API and Worker, and PR 4 into app shell and connection screen.

## Threat model check

- **New surface: a public health endpoint.** It reveals only healthy or unhealthy per part. The database check has a timeout, so a slow database can't hang the API. Rate limiting arrives with stage 1's Caddy. PR 3 adds one line to [02-threat-model.md](../../docs/02-threat-model.md) saying so.
- **Supply chain.** Actions pinned to SHAs, least permissions, `pull_request` (not `pull_request_target`) for every new job, dependency review with a license allow-list, Dependabot, and downloaded binaries checked against their checksums.
- **Local development** uses plain HTTP on the local network only. Expo's development builds limit that to local addresses.
- **ADR 0021:** no new outside service. Docker Hub, the Microsoft container registry, npm, NuGet and GitHub Actions are build tools that never see user data. Expo's cloud build service isn't used (spec Q1).

## Risks

| Risk | What we do |
|------|------------|
| openapi-typescript expects TypeScript 5, and Expo 58 uses 6.0.3. It has had no release in 10 months. | npm override if install fails, and check the generated file compiles (R9). A long stall is a reason to revisit the standards in its own PR. |
| GitHub's dependency graph may not read NuGet central package versions | PR 6 checks it. The fallback is a small license-listing job using the same allow-list (R12). |
| ArchUnitNET.xUnitV3 built against an older xUnit assert package | Fall back to the core ArchUnitNET package (R19) |
| ESLint 10 support in Expo's config | Fall back to ESLint 9.39.5 |
| iPhone CI builds are slow | They run only on `main` and on native-setup PRs (R20) |
| Node 26 issues with native tooling | Fall back to Node 24.24.0 (R2) |
| Expo SDK 59 ships soon after this plan | Stay on 58 for the skeleton. Upgrading is a normal PR later, made easier by generated native folders (ADR 0025). |
| Windows and macOS runners are slower than Linux | They run in parallel with the Linux jobs. If a typical PR goes past 15 minutes, the macOS leg of `dotnet` moves to `main` only (R22). |

## Complexity Tracking

No constitution violations to justify.
