# Research: Project skeleton

**Feature**: [spec.md](spec.md) · **Plan**: [plan.md](plan.md) · **Checked**: 2026-12-15

Every version below was checked on 2026-12-15 against the official source (NuGet, npm, nodejs.org, Microsoft's .NET release data, Docker Hub, the Microsoft container registry, GitHub releases and the AWS RDS release notes). Tech choices come from the ADRs and the [engineering standards](../../docs/04-engineering-standards.md). This file doesn't reopen them; it pins them and settles the details they left open.

Decisions big enough for an ADR are marked **ADR needed** and listed in [plan.md](plan.md#adrs-this-plan-needs). Everything else here is small enough to change in a normal PR.

---

## 1. Versions

### 1.1 Runtimes and SDKs

| What | Pin | Why this one | Where it's pinned |
|------|-----|--------------|-------------------|
| .NET SDK | **10.0.405** | Latest .NET 10 SDK, released 2026-12-08 with runtime 10.0.16 (a security release). .NET 10 is LTS, supported until 2028-11-14. | `global.json` |
| .NET runtime | **10.0.16** | Comes with SDK 10.0.405. Container images use the same number. | Dockerfiles |
| Node.js | **26.15.0** (LTS "Lithium") | See R2. Released 2026-12-07 (a security release). | `.nvmrc`, root `package.json` `engines` and `devEngines` |
| npm | **11.21.3** | Ships with Node 26.15.0, so contributors don't install it separately. | root `package.json` `devEngines` |
| Expo SDK | **58** (`expo` 58.1.3) | Current stable SDK, released 2026-12-12. SDK 59 is only on npm's `next` tag (beta). | `apps/mobile/package.json` |
| React Native | **0.88.2** | The version Expo SDK 58 is built and tested with. React Native 0.89.0 exists, but Expo 58 doesn't support it. | same |
| React / React DOM | **19.3.0** | Expo SDK 58's pin (19.3.1 exists, but Expo pins 19.3.0). | same |
| TypeScript | **6.0.3** | Expo SDK 58's template pins `~6.0.3`. TypeScript 7.0.2 (the new native compiler) is out, but Expo 58 doesn't support it yet. | same |
| PostgreSQL | **18** (image ships 18.x; RDS has 18.7) | See R5. | `compose.yaml`, integration tests |
| pgvector | **0.8.6** | The version RDS supports on PostgreSQL 18.7. | same |
| JDK (Android builds) | **17** (Temurin) | React Native 0.88 compiles Android with Java 17 (`jvmToolchain(17)`). | CI `setup-java`, setup guide |
| Xcode (iPhone builds) | **26.4 or newer** | Expo SDK 58's minimum. CI uses the newest stable Xcode 26.x on GitHub's macOS 26 runner. | CI, setup guide |

**About "latest stable":** for the backend, "latest" means the latest **.NET 10** release of each package, not the newest major. EF Core 11, Npgsql 11 and ASP.NET Core 11 packages (11.0.x) exist, but they target only .NET 11, a short-term release. Our stack is .NET 10 LTS. For the app, "latest" means the version **Expo SDK 58 pins** (what `npx expo install` picks), because Expo tests those versions together. Where the newest npm release is newer than Expo's pin, Expo's pin wins.

### 1.2 Backend packages (NuGet)

Licenses were checked at the exact version, including every transitive package not published by Microsoft.

| Package | Version | License | Used for |
|---------|---------|---------|----------|
| Microsoft.AspNetCore.OpenApi | 10.0.16 | MIT | The OpenAPI contract ([standards §10](../../docs/04-engineering-standards.md#10-api-standards)) |
| Microsoft.Extensions.ApiDescription.Server | 10.0.16 | MIT | Writes the OpenAPI file at build time, so the app's types can be generated from it |
| Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions | 10.0.16 | MIT | `IHealthCheck`, for the database part of the health check in Orah.Infrastructure. No dependencies. Replaced Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore while building PR 3 (see R11). |
| Microsoft.Extensions.Hosting | 10.0.16 | MIT | The Worker's host. The Worker SDK doesn't include it. Added while building PR 3; its dependencies are all Microsoft.Extensions packages (MIT). |
| Microsoft.EntityFrameworkCore, .Relational, .Design | 10.0.16 | MIT | Migrations ([data-model.md](../../docs/03-architecture/data-model.md)). `.Design` is build-time only. |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | PostgreSQL License (permissive, like MIT) | The PostgreSQL provider. Brings Npgsql 10.0.4 (same license). |
| EFCore.NamingConventions | 10.0.1 | Apache-2.0 | snake_case names ([standards §9](../../docs/04-engineering-standards.md#9-database-changes)) |
| dotnet-ef (local tool) | 10.0.16 | MIT | Creating migrations and the migration bundle (R6) |
| xunit.v3 | 4.0.4 | Apache-2.0 | Tests. Brings xunit.v3.mtp-v2, xunit.v3.assert, xunit.analyzers (all Apache-2.0) and Microsoft.Testing.Platform 2.5.3 packages (MIT). |
| TngTech.ArchUnitNET.xUnitV3 | 0.13.5 | Apache-2.0 | Architecture tests. Released 2026-10-26. Brings Mono.Cecil 0.11.6, Newtonsoft.Json 13.0.4, CycleDetection 2.0.0 and JetBrains.Annotations 2026.2.0 (all MIT). |
| Testcontainers.PostgreSql | 4.17.0 | MIT | Real PostgreSQL in integration tests. Released 2026-11-16. Brings BouncyCastle.Cryptography 2.7.0, Docker.DotNet.Enhanced 4.3.3, SSH.NET 2026.0.0 and SharpZipLib 1.4.2 (all MIT). |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.16 | MIT | Runs the API in memory in integration tests |

**Not added:** NSubstitute (nothing to fake yet), `Microsoft.NET.Test.Sdk` and `xunit.runner.visualstudio` (not needed with the .NET 10 test runner, see R8), Pgvector.EntityFrameworkCore (no vector columns until milestone 3), any API versioning package (a `/v1` route group is enough).

### 1.3 App packages (npm)

Direct dependencies only. Transitive npm packages run into the hundreds, so the dependency review check (R12) enforces the license allow-list on all of them, on every PR.

| Package | Version | License | Used for |
|---------|---------|---------|----------|
| expo | 58.1.3 | MIT | The app framework ([ADR 0004](../../docs/adr/0004-apps-react-native-expo.md)) |
| react-native | 0.88.2 | MIT | same |
| react, react-dom | 19.3.0 | MIT | same, plus web |
| react-native-web | ~0.21.4 (Expo's pin) | MIT | Web |
| @expo/metro-runtime | ~58.0.19 | MIT | Web |
| expo-router | ~58.1.0 | MIT | Screens in `app/` (R3, **ADR needed**) |
| expo-constants, expo-linking, expo-status-bar | ~58.0.16, ~58.0.17, ~58.0.6 | MIT | Router requirements and the backend address default (R10) |
| react-native-safe-area-context, react-native-screens | ~5.11.1, ~4.31.0 | MIT | Router requirements |
| expo-dev-client | ~58.0.23 | MIT | Development builds (spec Q1) |
| openapi-fetch | 0.17.0 | MIT | Calls the API with the generated types ([standards §10](../../docs/04-engineering-standards.md#10-api-standards)). Brings openapi-typescript-helpers 0.1.0 (MIT). |
| typescript (dev) | ~6.0.3 | Apache-2.0 | Type checking |
| openapi-typescript (dev) | 7.13.0 | MIT | Generates the API types. See risk R9. |
| jest (dev) | ^30.5.2 | MIT | App tests ([standards §5](../../docs/04-engineering-standards.md#5-testing)) |
| jest-expo (dev) | ~58.0.16 | MIT | Jest preset for Expo |
| @testing-library/react-native (dev) | 14.1.1 | MIT | Screen tests. Needs test-renderer 1.3.3 (MIT) as a peer. |
| eslint (dev) | 10.17.0 | MIT | Lint (`npx expo lint`). Fallback 9.39.5 if Expo's config isn't ready for ESLint 10. |
| eslint-config-expo (dev) | ~58.0.4 | MIT | Expo's ESLint rules |
| prettier (dev) | 3.10.3 | MIT | Formatting |
| eslint-config-prettier (dev) | 10.2.0 | MIT | Stops ESLint and Prettier from fighting |
| @types/react (dev) | ~19.3.0 | MIT | Types |
| lefthook (dev, repo root) | 2.3.3 | MIT | Local pre-commit checks (R14) |

### 1.4 Containers

| Image | Pin | Notes |
|-------|-----|-------|
| Database | `pgvector/pgvector:0.8.6-pg18-trixie`, pinned by digest | Multi-arch (amd64 and arm64). License: PostgreSQL License, pgvector also PostgreSQL License. |
| Build | `mcr.microsoft.com/dotnet/sdk:10.0.405` | Build stage only |
| API | `mcr.microsoft.com/dotnet/aspnet:10.0.16-noble-chiseled` | R7 |
| Worker and migration step | `mcr.microsoft.com/dotnet/runtime:10.0.16-noble-chiseled` | R7 |

### 1.5 CI actions and tools

Pinned to the commit SHA of the release shown ([standards §6](../../docs/04-engineering-standards.md#6-continuous-integration-github-actions)). The SHA is looked up again when each workflow is written, and Dependabot keeps it current after that.

| Action or tool | Release | License |
|----------------|---------|---------|
| actions/checkout | v7.0.1 | MIT |
| actions/setup-dotnet | v6.1.0 | MIT |
| actions/setup-node | v7.2.0 | MIT |
| actions/setup-java | v6.3.0 | MIT |
| actions/dependency-review-action | v5.0.1 | MIT |
| github/codeql-action | v4 line, release of 2026-12-14 | MIT |
| amannn/action-semantic-pull-request | v6.1.4 | MIT |
| dorny/paths-filter | v4.0.3 | MIT |
| fsfe/reuse-action | v6.0.0 | GPL-3.0-or-later (see R12) |
| docker/setup-buildx-action, docker/build-push-action | v4.4.1, v7.4.0 | Apache-2.0 |
| gitleaks (CLI, not the action) | v8.30.1 | MIT (see R12) |

---

## 2. Decisions

### R1. .NET SDK pin

- **Decision:** `global.json` pins `10.0.405` with `rollForward: latestPatch`, and sets the test runner to Microsoft.Testing.Platform (R8). CI installs the exact version from `global.json`.
- **Rationale:** `latestPatch` still means "10.0.405 or a newer 10.0.4xx patch", so a contributor who has a newer security patch isn't blocked, while CI builds with exactly the pinned version. Dependabot updates the pin.
- **Alternatives:** `rollForward: disable` (the strictest, but blocks anyone with a newer patch for no real gain). `latestFeature` (too loose: lets a different SDK band in).

### R2. Node LTS: 26, not 24

- **Decision:** Node **26.15.0**.
- **Rationale:** Node 26 became Active LTS in October 2026 and is supported until April 2029. Node 24 moved to maintenance and ends in April 2028, a year earlier. Expo 58 (`^22.13.0 || ^24.3.0 || ^26.0.0`), React Native 0.88, Jest 30, ESLint 10 and React Native Testing Library 14 all accept Node 26. Choosing for the long run means taking the one with the longest support.
- **Alternatives:** Node 24 (the most widely used LTS today, but a year less support and another upgrade sooner). Node 22 (ends April 2027).
- **Risk:** some native build tools get tested on a new LTS later than on the older one. If something breaks on 26, the fallback is 24.24.0, also checked today.

### R3. Screens and navigation: Expo Router (**ADR needed**)

- **Decision:** use Expo Router, with screens in `apps/mobile/app/`.
- **Rationale:** [code-structure.md](../../docs/03-architecture/code-structure.md) already puts screens in `app/`, which is Expo Router's convention, and Expo's default SDK 58 template uses it. It's MIT, made by Expo and released with each SDK. It gives real web URLs, which matters for the hosted web app.
- **Why an ADR:** code-structure.md lists "the exact React Native libraries (navigation, audio, the Aura's canvas)" as decided later. Navigation shapes every screen for years, so it shouldn't be decided quietly inside a skeleton PR.
- **Alternatives:** React Navigation directly (more manual setup, and Expo Router is built on it anyway). No navigation in the skeleton (possible for one screen, but then the `app/` folder means nothing, and milestone 1 makes the choice under pressure).

### R4. Native app projects: generated, not committed (**ADR needed**)

- **Decision:** `apps/mobile/ios` and `apps/mobile/android` are **not committed**. They're generated from the app's config by `npx expo prebuild` (Expo calls this Continuous Native Generation). Custom native code goes in `apps/mobile/modules/` as local Expo modules, plus config plugins. Contributors build development builds locally with `npx expo run:ios` and `npx expo run:android` (spec Q1).
- **Rationale:** native folders that nobody hand-edits can be regenerated for each SDK upgrade instead of merged by hand, which is the most painful part of keeping a React Native app current. `modules/` already exists in code-structure.md for exactly this.
- **Why an ADR:** it decides how every future native piece (Deb's voice in notifications, [ADR 0011](../../docs/adr/0011-deb-voice-in-notifications.md); later the wake word and widgets) gets written and built.
- **Alternatives:** commit the native folders (full control, but every SDK upgrade becomes a large manual merge, and generated files end up in reviews).
- **Follow-up:** `.gitignore` gets `apps/mobile/ios/` and `apps/mobile/android/`. Its current native-build lines stay harmless.

### R5. PostgreSQL 18 with pgvector 0.8.6

- **Decision:** local and test databases use `pgvector/pgvector:0.8.6-pg18-trixie`.
- **Rationale:** [ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md) uses RDS from stage 1. PostgreSQL 19 came out on 2026-11-19, but on RDS it's still preview only. RDS supports PostgreSQL 18.7 with pgvector 0.8.6. Running the same versions locally means stage 1 holds no surprises. PostgreSQL 18 is supported until November 2030.
- **Rule for Dependabot:** take PostgreSQL 18 minor updates, but ignore pgvector and PostgreSQL major versions above what RDS supports. Moving up is a normal PR once RDS supports the newer version.
- **Not an ADR:** ADR 0005 already chose PostgreSQL with pgvector. This is a version pin plus a "local follows RDS" rule, written down here and in the Dependabot config.
- **Alternatives:** PostgreSQL 19 (newest, but RDS can't run it yet). pgvector 1.0.0, released 2026-12-08 (same reason).

### R6. How migrations run (**ADR needed**)

- **Decision:** migrations run as a **separate one-time step**, never when the API or Worker starts. Locally, a `migrate` service in Docker Compose runs an EF Core migration bundle (a small program built by `dotnet ef migrations bundle`). The API and Worker start only after it finishes successfully. Integration tests apply the same migrations to their own container.
- **Rationale:** with two hosts ([ADR 0009](../../docs/adr/0009-api-and-worker-hosts.md)), and later several copies of each, migrating on startup means hosts racing each other to change the schema. A separate step also lets the API run with a database user that can't change the schema, which matters for row-level security later. The same bundle works on the laptop, on EC2 and on Fargate ([ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md): "same containers at every stage").
- **Why an ADR:** it fixes how every schema change reaches every deployment stage for years.
- **Alternatives:** migrate when the API starts (simplest, but races, and the API would need schema-changing rights). Generated SQL scripts run by hand (easy to forget a step, against [standards §9](../../docs/04-engineering-standards.md#9-database-changes)).
- **Skeleton content:** one migration, `Initial`, that enables the `vector` extension. There are no tables yet.
- **Design-time factory:** `Orah.Infrastructure` has an `IDesignTimeDbContextFactory` that reads the connection string from the `ConnectionStrings__Orah` environment variable. Migrations can then be created before any host exists, and the bundle reads its connection from the environment, which matters because the chiseled runtime image has no shell to expand variables.

### R7. Container images

- **Decision:** multi-stage Dockerfiles for the API, the Worker and the migration step. Runtime images are Microsoft's **noble-chiseled** images (Ubuntu with only what .NET needs: no shell, no package manager, runs as a non-root user). On `main`, CI builds them for amd64 and arm64 on GitHub's native runners for each architecture, without publishing.
- **Rationale:** small images with very little attack surface. Arm64 matches Graviton ([ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md)), and amd64 covers self-hosters. Dockerfiles, rather than the SDK's built-in container publishing, so Dependabot can see and update the base images.
- **Alternatives:** the full Debian images (bigger, with a shell an attacker could use). `dotnet publish /t:PublishContainer` (no Dockerfile, but Dependabot can't see the base image).

### R8. Test runner

- **Decision:** the .NET 10 test runner on Microsoft.Testing.Platform (`global.json` `"test": { "runner": "Microsoft.Testing.Platform" }`), with xUnit v3's `mtp-v2` packages. The test projects are executables.
- **Rationale:** the standards chose xUnit v3 for working natively with the .NET 10 runner. It also needs two fewer packages.
- **Telemetry:** the Microsoft testing platform, the .NET CLI and the Expo CLI send usage telemetry by default. CI sets `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `TESTINGPLATFORM_TELEMETRY_OPTOUT=1` and `EXPO_NO_TELEMETRY=1`, and the setup guide tells contributors how to do the same. This isn't user data, but it fits "send the minimum".

### R9. API contract and generated app types

- **Decision:** ASP.NET Core writes the OpenAPI document at build time to `src/Orah.Api/openapi/orah-api-v1.json`, which is committed. The app generates `apps/mobile/src/api/schema.ts` from it with openapi-typescript (`npm run api:generate`), also committed. CI rebuilds both and fails if either differs from what's committed.
- **Rationale:** both files show up in PR diffs, so a contract change is visible in review. Committing the generated types means the app builds without the .NET toolchain.
- **Risk:** openapi-typescript 7.13.0 (February 2026) declares a peer dependency on TypeScript 5, while Expo 58 uses TypeScript 6.0.3. The project is active (last commit 2026-11-29, about 8,400 stars), but it hasn't published a release in 10 months. Plan: since it's only a code generator, add an npm `overrides` entry if the peer check blocks install, and check that the output compiles under TypeScript 6. If it stays unreleased for long, that's a reason to revisit the standards' choice in its own PR, not inside this feature.

### R10. How the app finds the backend

- **Decision:** the address comes from `EXPO_PUBLIC_ORAH_API_URL` if set. Otherwise, in development, it's built from the host the app's dev server runs on (Expo knows this from `hostUri`), plus the API's local port. On the web it defaults to `http://localhost:5080`.
- **Rationale:** a phone on the same Wi-Fi reaches the laptop with no setup, and the Android emulator and iPhone simulator work the same way. The environment variable covers anything else (FR-016). It never holds a secret.
- **Local HTTP:** development uses plain HTTP on the local network. Expo's development builds allow this for local addresses only. HTTPS arrives with stage 1 (Caddy, [ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md)).

### R11. The health check

- **Decision:** `GET /v1/health`, no sign-in. It returns `200` when every part is healthy and `503` when any part isn't, with the same small body in both cases ([contract](contracts/health-v1.openapi.yaml)). The database part runs with a 2-second timeout. The body never contains exception text, versions, hostnames or connection details.
- **Where the logic lives:** the rule "the system is healthy only when every part is healthy" is a small `SystemHealth` model in `Orah.Core`, written test-first. `Orah.Api` turns ASP.NET Core's health report into it, then into the response. That keeps Core free of ASP.NET and gives Core.Tests a real first test ([data-model.md](data-model.md)).
- **The database part** (changed while building PR 3): `DatabaseHealthCheck` in Orah.Infrastructure opens one new connection that isn't from the pool, with Npgsql's connect timeout set to the check's limit. EF Core's `AddDbContextCheck` was the plan, but when the database hangs instead of refusing connections, Npgsql ignores the health check's cancellation. Measured with Npgsql 10.0.4 against a paused database: a new connection waited 15 seconds (its default connect timeout), and a query on a pooled connection 60 seconds, because cancelling it needs the database to answer. Npgsql enforces its own connect timeout, so the new check always finishes in time and leaves nothing running.
- **Alternatives:** use ASP.NET Core's `MapHealthChecks` response as is (it isn't in the OpenAPI document, so the app couldn't get generated types for it, and its default writer can include exception details). Leave Core empty (then Core.Tests and the architecture tests would have nothing real to check).

### R12. Checks on every PR

- **One workflow, no workflow-level path filters.** Path filters at the workflow level leave a required check "waiting" forever when the workflow doesn't run. Instead, a first `changes` job (dorny/paths-filter) decides what changed, and each job uses `if:`. A job skipped that way reports **skipped**, which GitHub counts as passing for required checks. This covers docs-only PRs (FR-023) and the native builds (FR-020a, Q3: required, and skipped when the native setup isn't touched). On `main`, everything runs.
- **What counts as "native setup":** `apps/mobile/app.json` (or `app.config.ts`), `apps/mobile/package.json`, the lockfile, `apps/mobile/modules/**` and `apps/mobile/plugins/**`.
- **Fork PRs:** every job uses the `pull_request` event with read-only permissions and no secrets. The existing CLA workflow stays as it is.
- **PR title:** amannn/action-semantic-pull-request, with the types and scopes from [standards §2](../../docs/04-engineering-standards.md#2-commit-messages-and-versions), plus `ci` and `build` as scopes for workflow and build changes. It lives in its own small workflow (`pr-title.yml`) because it must rerun when the title is edited, and that event shouldn't rerun every other check. It has no path filter, so it can't leave a PR waiting.
- **Secrets:** the gitleaks CLI (MIT), downloaded at a pinned version and checked against its published checksum. Not the gitleaks GitHub Action, which has its own license terms and needs a license key for organization accounts. If Orah moves to an organization later, that would bite.
- **Licenses:** `reuse lint` through fsfe/reuse-action. The REUSE tool is GPL-3.0-or-later. That's fine here: it runs only in CI and is never part of Orah's server or apps, so the permissive-dependency rule (which covers what we ship) isn't affected, and [ADR 0023](../../docs/adr/0023-licensing-agpl-and-cla.md) already chose REUSE.
- **Dependency review:** actions/dependency-review-action with an allow-list: MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, ISC, 0BSD, PostgreSQL, Unlicense, CC0-1.0, BlueOak-1.0.0, Python-2.0, CC-BY-4.0. **Risk:** GitHub's dependency graph may not read NuGet's central package versions (`Directory.Packages.props`). PR 6 checks this. If it can't, a small job lists NuGet packages with their licenses and fails on anything outside the same allow-list.
- **CodeQL:** C# with `build-mode: none` (fast, no build needed) and JavaScript/TypeScript.
- **Expo template assets:** the icon and splash images from Expo's template are 0BSD. `REUSE.toml` gets an annotation for `apps/mobile/assets/**` until Orah has its own images.

### R13. Package manager and repo root

- **Decision:** npm with **workspaces**. A small root `package.json` lists `apps/mobile` as a workspace and holds Lefthook. There's one lockfile, at the root.
- **Rationale:** npm comes with Node, so it's the fewest tools for contributors. Expo supports npm workspaces in monorepos with no extra config. A root package lets Lefthook install itself for the whole repo, and leaves room for a shared package later without moving anything.
- **Alternatives:** pnpm or Yarn (faster, but one more tool to install and explain). A package only in `apps/mobile` (then Lefthook wouldn't install for someone working only on the backend).

### R14. Local pre-commit checks

- **Decision:** Lefthook runs `gitleaks git --staged` before each commit. If gitleaks isn't installed, the hook stops with a message saying how to install it, rather than silently passing.
- **Rationale:** [standards §7](../../docs/04-engineering-standards.md#7-security-habits). Formatting stays a CI check for now, so the hook stays fast and needs only one tool.

### R15. Solution file

- **Decision:** `Orah.slnx`, the XML solution format that .NET 10 creates by default.
- **Rationale:** it's the default from .NET 10 on, and much easier to read and merge than `.sln`. The PR that adds it also updates the `Orah.sln` line in code-structure.md.

### R16. Local secrets and settings

- **Decision:** the root `.env.example` holds local-only values (the local database password, clearly marked as not a secret). The contributor copies it to `.env`, which is git-ignored. Compose uses `${POSTGRES_PASSWORD:?Copy .env.example to .env first}`, so a missing `.env` gives a clear message. To run the API or Worker from an editor, the connection string goes in .NET user secrets.
- **Rationale:** FR-011, [standards §14](../../docs/04-engineering-standards.md#14-local-development). `appsettings.Development.json` is already git-ignored.

### R17. Logging

- **Decision:** the built-in `ILogger` with the JSON console formatter in containers. Logs contain event names and IDs only. The connection string is never logged, and the health check logs only "database unreachable", not the exception message (which can contain the host).
- **Deferred:** OpenTelemetry and the redaction step arrive with the first feature that handles user content (spec Assumptions).

### R18. CORS

- **Decision:** the API allows browser requests only from the origins in `Cors:AllowedOrigins`. In development that's the Expo web dev server (`http://localhost:8081`). Any other origin is refused.

### R19. Architecture tests that cover future projects

- **Decision:** three kinds of rules in `Orah.Architecture.Tests`:
  1. **Assembly references:** `Orah.Core` references only .NET's own assemblies (an allow-list), never another `Orah.*` assembly and never a third-party package. This catches any future adapter automatically, because it reads Core's references and doesn't need to know what the adapters are called.
  2. **Type rules (ArchUnitNET):** no type in `Orah.Core` depends on a type in `Orah.Infrastructure`, `Orah.Adapters.*`, `Orah.Api` or `Orah.Worker`. Infrastructure and adapters never depend on the hosts.
  3. **Completeness:** a test reads `src/*/*.csproj` and fails if the architecture test project doesn't reference every project there. Adding a project without adding it to the architecture tests fails the build.
- **Rationale:** FR-002 says the test must cover future projects "without anyone having to remember". Rule 3 enforces that, and rule 1 still protects Core even if someone skips rule 3.
- **Risk:** ArchUnitNET.xUnitV3 0.13.5 was built against an older `xunit.v3.assert`. If it clashes with xUnit v3 4.0.4, use the core `TngTech.ArchUnitNET` package (same version, same license) and plain `Assert`.

### R20. Native builds in CI (spec Q3)

- **iPhone:** macOS 26 runner, `npx expo prebuild --platform ios`, then `xcodebuild` for the simulator with signing off. No Apple account or secrets needed, so it works on fork PRs too.
- **Android:** Ubuntu runner with JDK 17, `npx expo prebuild --platform android`, then `./gradlew assembleDebug`.
- **Cost:** macOS runners are free for public repos. The job runs only on `main` and on PRs that touch the native setup (R12), so most PRs stay under 15 minutes (SC-005).

### R21. The setup guide stays true (FR-029)

- **Decision:** a `compose-smoke` CI job runs the guide's exact commands: copy `.env.example` to `.env`, `docker compose up --build --wait`, call `/v1/health` and expect `healthy`, then `docker compose down`. The guide and the job share a commands list ([contracts/dev-commands.md](contracts/dev-commands.md)). Changing one means changing the other.
- **Fresh-machine test** (SC-002): done by hand on macOS and Linux before the milestone closes, with a Windows test requested from a volunteer (R22), recorded in the final PR.

### R22. Every operating system

- **Decision:** the backend checks run as three jobs, one per operating system (Linux, Windows and macOS), with the check names `dotnet (linux)`, `dotnet (windows)` and `dotnet (macos)`, so updating a runner image never renames a required check. Three jobs rather than a matrix, because GitHub checks `if` before it expands a matrix: a skipped matrix reports one check name, and the three required checks would wait forever. On Windows and macOS it runs the unit and architecture tests. The integration tests run on Linux only, because GitHub's Windows and macOS runners can't run Linux containers. The `app` job runs on Linux and Windows. A root `.gitattributes` (`* text=auto eol=lf`) stores text files with LF line endings everywhere, matching `.editorconfig`.
- **Rationale:** many .NET developers work on Windows, and system differences (file paths, line endings, letter case in file names) cause bugs that only show up there. The matrix catches them on every PR, in parallel, at no cost for a public repo. macOS app checks are covered by daily development on a Mac and the `native-ios` build.
- **By hand (SC-002):** Deborah tests the setup guide on macOS (a fresh user account) and Linux (an Ubuntu virtual machine, for example with UTM) before the milestone closes. A "help wanted" issue asks for a Windows test by a real person. It doesn't block the milestone, and what it finds gets fixed when found.
- **Alternatives:** Linux only (cheapest, but Windows bugs reach contributors first). The app checks on all three (little extra value).
