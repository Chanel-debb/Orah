---
description: "Task list for the Orah project skeleton (spec 001)"
---

# Tasks: Project skeleton

**Input**: Design documents from `specs/001-project-skeleton/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Tests**: Included. The spec requires architecture tests (FR-002), integration tests against a real database (FR-008, FR-020), app tests with accessibility checks (FR-018), and the constitution requires test-first Core (VII). Test tasks come before the code they test, and must fail first.

**Organization**: Grouped by user story, then by pull request. Each task names its PR from [plan.md](plan.md#implementation-in-pull-requests), so a PR is a run of tasks that leaves `main` working.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependency on an unfinished task)
- **[Story]**: The user story it serves (US1 to US4)
- **Deborah writes**: Core logic or something new to Deborah. Claude reviews and explains, and doesn't write it unless she says "fix it" ([CLAUDE.md](../../CLAUDE.md)). Every other task: Claude may draft, Deborah reads and approves.

## Rules for every task

- Versions and licenses come from [research.md §1](research.md#1-versions). Never use a newer version than listed without checking its license and .NET 10 / Expo SDK 58 compatibility first.
- Commands come from [contracts/dev-commands.md](contracts/dev-commands.md). If a task changes a command, it changes that file, `docs/setup.md` and CI together (FR-029).
- GitHub Actions: pin each action to the commit SHA of the release in research §1.5, looked up when writing the workflow. Set `permissions:` explicitly. Use `pull_request`, never `pull_request_target`. No secrets.
- Plain English in docs, no em dashes. Every PR description says which parts had AI help.

---

## Phase 1: Setup (shared infrastructure)

**Purpose**: The ADRs the plan needs, and the repo-wide .NET build settings.

### PR 0: `docs(adr): migrations step, generated native projects, Expo Router`

- [ ] T001 [P] Draft ADR 0024 "Database migrations run as their own step" in docs/adr/0024-database-migrations-as-their-own-step.md, using the template in docs/adr/0001-record-architecture-decisions.md and the content of research.md R6
- [ ] T002 [P] Draft ADR 0025 "Native app projects are generated, not committed" in docs/adr/0025-generated-native-app-projects.md from research.md R4, linking ADR 0004 and ADR 0011
- [ ] T003 [P] Draft ADR 0026 "Screens and navigation with Expo Router" in docs/adr/0026-navigation-expo-router.md from research.md R3, noting that it settles the navigation item left open in docs/03-architecture/code-structure.md
- [ ] T004 Deborah reviews T001 to T003, sets each status to Accepted (or changes the decision), and PR 0 merges. If any decision changes, update research.md and plan.md before going on.

### PR 1, part 1: build settings

- [X] T005 Create global.json pinning SDK 10.0.405 with `rollForward: latestPatch` and `"test": { "runner": "Microsoft.Testing.Platform" }` (research.md R1, R8)
- [X] T006 [P] Create Directory.Build.props: target `net10.0`, `Nullable` enable, `ImplicitUsings` enable, `TreatWarningsAsErrors` true, `AnalysisLevel` latest-recommended, `EnforceCodeStyleInBuild` true (standards §11)
- [X] T007 [P] Create Directory.Packages.props with `ManagePackageVersionsCentrally` true and `PackageVersion` entries only for the packages PR 1 uses (xunit.v3 4.0.4, TngTech.ArchUnitNET.xUnitV3 0.13.5). Later PRs add their own entries.
- [X] T008 [P] Create .editorconfig with the C# naming rules from standards §11 (PascalCase types and methods, `_camelCase` private fields, `I` prefix for interfaces, `Async` suffix), set as warnings so the build enforces them Also create .gitattributes with `* text=auto eol=lf`, so text files have the same line endings on every operating system (FR-003a, research.md R22).
- [X] T009 [P] Create .config/dotnet-tools.json with dotnet-ef 10.0.16
- [X] T010 Create Orah.slnx with `src` and `tests` solution folders (research.md R15)

---

## Phase 2: Foundational (blocking prerequisites)

**Purpose**: Core, the architecture rules and the first CI job. Every story builds on these, and nothing merges unchecked after this.

**Blocks**: all user stories.

### PR 1, part 2: `build: add the .NET solution, Core and architecture tests`

- [X] T011 Create src/Orah.Core/Orah.Core.csproj with no `PackageReference` and no `ProjectReference`, and add it to Orah.slnx
- [X] T012 Create tests/Orah.Core.Tests/Orah.Core.Tests.csproj (xunit.v3, `OutputType` Exe, references Orah.Core) and add it to Orah.slnx
- [X] T013 **Deborah writes** failing tests first in tests/Orah.Core.Tests/Health/SystemHealthTests.cs for the five rules under data-model.md "Core: SystemHealth" (SystemHealth.Overall, SystemHealth.Parts, HealthPart.Name, HealthPart.State). Run `dotnet test` and confirm they fail.
- [X] T014 **Deborah writes** src/Orah.Core/Health/HealthState.cs, src/Orah.Core/Health/HealthPartName.cs, src/Orah.Core/Health/HealthPart.cs and src/Orah.Core/Health/SystemHealth.cs implementing data-model.md HealthState, HealthPart.Name, HealthPart.State, SystemHealth.Parts and SystemHealth.Overall, until T013 passes
- [X] T015 Create tests/Orah.Architecture.Tests/Orah.Architecture.Tests.csproj (xunit.v3, TngTech.ArchUnitNET.xUnitV3, references every project under src/) and add it to Orah.slnx. If ArchUnitNET.xUnitV3 0.13.5 clashes with xunit.v3 4.0.4, switch to TngTech.ArchUnitNET 0.13.5 with plain `Assert` (research.md R19).
- [X] T016 [P] Write rule 1 in tests/Orah.Architecture.Tests/CoreReferenceTests.cs: Orah.Core's referenced assemblies are only on an allow-list of .NET's own assemblies, never an `Orah.*` assembly or a third-party package (research.md R19)
- [X] T017 [P] Write rule 2 in tests/Orah.Architecture.Tests/LayerRuleTests.cs with ArchUnitNET: no type in `Orah.Core` depends on `Orah.Infrastructure`, `Orah.Adapters.*`, `Orah.Api` or `Orah.Worker`, and nothing in `Orah.Infrastructure` or `Orah.Adapters.*` depends on a host. Written against namespace patterns so the rules hold before those projects exist.
- [X] T018 [P] Write rule 3 in tests/Orah.Architecture.Tests/ProjectCoverageTests.cs: find the repo root by walking up to Orah.slnx, list src/*/*.csproj, and fail with a clear message naming any project that tests/Orah.Architecture.Tests/Orah.Architecture.Tests.csproj doesn't reference
- [X] T019 Prove the rules bite: on a scratch branch, add a `ProjectReference` in src/Orah.Core/Orah.Core.csproj to a throwaway project and confirm T016 and T018 fail with readable messages. Delete the branch. Record the result in the PR description.
- [X] T020 Create .github/workflows/ci.yml with a `changes` job (dorny/paths-filter with filters `backend`, `compose`, `app`, `native`, `docs`, using the "native setup" file list in research.md R12) and a `dotnet` job that runs when `backend` changed or on `main`, as three jobs, one per operating system (Linux, Windows and macOS), with the stable check names `dotnet (linux)`, `dotnet (windows)` and `dotnet (macos)` (research.md R22). Steps: setup-dotnet from global.json, `dotnet tool restore`, `dotnet build`, `dotnet format --verify-no-changes`, `dotnet test`. Triggers: `pull_request` and `push` to `main`. `permissions: contents: read`. Env: `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `TESTINGPLATFORM_TELEMETRY_OPTOUT=1` (research.md R8, R12). **Changed while building:** three named jobs that share their steps, not a matrix. GitHub checks a job's `if` before it expands the matrix, so a skipped matrix never reports the three required names and would block docs-only PRs (FR-023).
- [X] T021 [P] Update docs/03-architecture/code-structure.md: add the line that each project is created when the first feature needs it (FR-001a), change `Orah.sln` to `Orah.slnx`, add `deploy/` and the root npm and Lefthook files to the tree, and mark navigation as decided (ADR 0026)
- [X] T022 [P] Start docs/setup.md: what Orah is in one line, the prerequisites table from quickstart.md (with versions), how to turn off .NET and test platform telemetry, and the "Backend checks" commands from contracts/dev-commands.md
- [X] T023 Run `pipx run reuse lint` locally and confirm every new file is covered by REUSE.toml
- [ ] T024 After PR 1 merges, Deborah adds the three `dotnet` checks to the required checks in `main`'s ruleset, matching the name in contracts/dev-commands.md "Required check names"

**Checkpoint**: `main` has Core, architecture rules and a required `dotnet` check. User story work can start.

---

## Phase 3: User Story 1 - Run the backend and database locally (Priority: P1) 🎯 MVP

**Goal**: One command starts the database, migrations, API and Worker. The health check reports healthy, and unhealthy when the database is down.

**Independent Test**: [quickstart.md Story 1](quickstart.md#story-1-backend-and-database-p1), steps 1 to 8, on a clean clone.

### PR 2: `feat(infra): add the database, first migration and integration tests`

- [X] T025 [US1] Create src/Orah.Infrastructure/Orah.Infrastructure.csproj referencing Orah.Core, with Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4, EFCore.NamingConventions 10.0.1, and Microsoft.EntityFrameworkCore.Design 10.0.16 (`PrivateAssets` all). Add their `PackageVersion` entries to Directory.Packages.props, also pinning Microsoft.EntityFrameworkCore and Microsoft.EntityFrameworkCore.Relational to 10.0.16. Add the project to Orah.slnx and to the references in tests/Orah.Architecture.Tests/Orah.Architecture.Tests.csproj (T018 fails otherwise). Then remove `.WithoutRequiringPositiveResults()` from the Infrastructure rule in tests/Orah.Architecture.Tests/LayerRuleTests.cs, since the rule now has types to check.
- [X] T026 [P] [US1] Create tests/Orah.Integration.Tests/Orah.Integration.Tests.csproj (xunit.v3, Testcontainers.PostgreSql 4.17.0, references Orah.Infrastructure) and tests/Orah.Integration.Tests/Database/PostgresFixture.cs, which starts `pgvector/pgvector:0.8.6-pg18-trixie` pinned by digest (research.md R5). Keep the image string in one public constant. Add the project to Orah.slnx. In CI, this project runs only on the Linux leg of the `dotnet` job, because Windows and macOS runners can't run Linux containers (research.md R22).
- [X] T027 [US1] Write failing tests in tests/Orah.Integration.Tests/Database/MigrationTests.cs: all migrations apply to an empty database, the `vector` extension exists afterwards, no migrations are pending, and applying again changes nothing (data-model.md "Database")
- [X] T028 [P] [US1] Write a failing test in tests/Orah.Integration.Tests/Database/ComposeImageTests.cs that reads compose.yaml and checks the `db` service's image equals the constant in PostgresFixture.cs
- [X] T029 [US1] **Deborah writes** src/Orah.Infrastructure/Persistence/OrahDbContext.cs (no entities, `HasPostgresExtension("vector")`) and src/Orah.Infrastructure/DependencyInjection.cs with an `AddOrahDatabase` extension that registers the context with Npgsql and `UseSnakeCaseNamingConvention()`
- [X] T030 [US1] **Deborah writes** src/Orah.Infrastructure/Persistence/DesignTimeDbContextFactory.cs, which reads the connection string from the `ConnectionStrings__Orah` environment variable (research.md R6)
- [X] T031 [US1] Create the `Initial` migration in src/Orah.Infrastructure/Migrations/ with `dotnet ef migrations add Initial --project src/Orah.Infrastructure`, and check it only enables `vector` (data-model.md "Database"). T027 should now pass.
- [X] T032 [P] [US1] Create deploy/migrate.Dockerfile: build stage on `mcr.microsoft.com/dotnet/sdk:10.0.405` runs `dotnet tool restore` and `dotnet ef migrations bundle --project src/Orah.Infrastructure` for the target architecture. The runtime stage on `mcr.microsoft.com/dotnet/runtime:10.0.16-noble-chiseled` runs the bundle as the non-root user, with the connection string coming from `ConnectionStrings__Orah` through the design-time factory (no shell in chiseled images).
- [X] T033 [P] [US1] Create .env.example with `POSTGRES_USER`, `POSTGRES_DB` and `POSTGRES_PASSWORD`, each commented as local-only and not a secret, and confirm .gitignore still ignores `.env` (research.md R16)
- [X] T034 [US1] Create compose.yaml with `db` (image from T026's constant, `POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?Copy .env.example to .env first}`, a `pg_isready` healthcheck, a named volume, port `127.0.0.1:5433:5432`, so it can run next to another PostgreSQL) and `migrate` (built from deploy/migrate.Dockerfile, `depends_on` db healthy, `restart: "no"`, `ConnectionStrings__Orah` built from the `.env` values). T028 should now pass.
- [X] T035 [US1] Add to docs/setup.md: copy `.env.example`, `docker compose run --build --rm migrate`, and running `dotnet test` (Docker must be running)
- [ ] T036 [US1] Run `docker compose run --build --rm migrate` (compose.yaml) and `dotnet test` locally, and confirm the build, format and tests pass in CI before merging PR 2. **Changed while building:** the command was `docker compose up --wait db migrate`, but `--wait` fails when `migrate` exits, even with code 0. Compose accepts a finished one-shot service only when a service it is starting depends on it with `service_completed_successfully`, and naming `db migrate` leaves out the services that do (Compose 2.40). `run` starts `db`, waits until it's healthy, and returns the migrations' exit code. The full `docker compose up --build --wait` still works once `api` and `worker` depend on `migrate` (PR 3).

### PR 3: `feat(api): add the API and Worker with the health check`

- [X] T037 [US1] Create src/Orah.Api/Orah.Api.csproj (Web SDK, references Orah.Core and Orah.Infrastructure, Microsoft.AspNetCore.OpenApi 10.0.16, Microsoft.Extensions.ApiDescription.Server 10.0.16 writing to `openapi/orah-api-v1.json`, Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 10.0.16, a `UserSecretsId`). Add the `PackageVersion` entries, and add the project to Orah.slnx and the architecture test references.
- [X] T038 [P] [US1] Create src/Orah.Worker/Orah.Worker.csproj (Worker SDK, references Orah.Core only). Add it to Orah.slnx and the architecture test references.
- [X] T039 [US1] Add Microsoft.AspNetCore.Mvc.Testing 10.0.16 and a reference to Orah.Api in tests/Orah.Integration.Tests/Orah.Integration.Tests.csproj, then write failing tests in tests/Orah.Integration.Tests/Api/HealthEndpointTests.cs: (a) database up returns `200` with the exact body shape of contracts/health-v1.openapi.yaml; (b) database stopped returns `503` with `database` unhealthy within 3 seconds, and the API keeps answering; (c) database started again returns `200` without restarting the API; (d) the body never contains anything outside the contract (no exception text, versions or hostnames); (e) the response for data-model.md SystemHealth.Overall matches the status code rule in data-model.md "API: the health response" **Changed while building:** (b) and (c) pause the database container instead of stopping it. A stopped Testcontainers container gets a new host port when it starts again, so the running API could never reconnect. A paused database also stops answering without refusing connections, which is the harder case: it only passes if the 2-second limit really holds.
- [X] T040 [P] [US1] Write failing tests in tests/Orah.Integration.Tests/Api/CorsAndErrorTests.cs: a request from `http://localhost:8081` gets CORS headers, one from any other origin doesn't (research.md R18), and an unknown route returns ProblemDetails with no stack trace
- [X] T041 [P] [US1] Write a failing test in tests/Orah.Integration.Tests/Worker/WorkerStartupTests.cs: the Worker host starts, logs the `worker_started` event, and stops cleanly within 5 seconds when cancelled
- [X] T042 [US1] **Deborah writes** src/Orah.Api/Health/HealthResponse.cs and src/Orah.Api/Health/HealthEndpoints.cs: `GET /v1/health` in a `/v1` route group, allowed without sign-in. It runs the health checks, maps the report to Core's `SystemHealth` (data-model.md HealthPart.Name, HealthPart.State, SystemHealth.Overall), then to `HealthResponse`. It returns `200` or `503` per data-model.md "API: the health response", with enum values serialized in lowercase as in the contract.
- [X] T043 [US1] Write src/Orah.Api/Program.cs and src/Orah.Api/appsettings.json: `AddOrahDatabase` with `ConnectionStrings:Orah`, `AddHealthChecks().AddDbContextCheck<OrahDbContext>()` tagged `database` with a 2-second timeout, `AddOpenApi`, `AddProblemDetails` with `UseExceptionHandler`, CORS from `Cors:AllowedOrigins`, and the JSON console log formatter. No migrations at startup (ADR 0024). No connection string or secret in appsettings.json. The health check logs only "database unreachable", never the exception message (research.md R11, R17, R18). T039 and T040 should now pass. **Changed while building:** the database check is `DatabaseHealthCheck` in Orah.Infrastructure, registered with `AddTypeActivatedCheck`, not `AddDbContextCheck`. When the database hangs, Npgsql ignores the health check's cancellation: `AddDbContextCheck` answered after 34 to 60 seconds in T039's paused-database tests. The new check opens one unpooled connection with Npgsql's connect timeout set to the check's 2-second limit, which Npgsql enforces itself. So Orah.Api no longer needs Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore, and Orah.Infrastructure uses Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions. 404s become ProblemDetails through `UseStatusCodePages`.
- [X] T044 [US1] Build Orah.Api to generate src/Orah.Api/openapi/orah-api-v1.json, compare it with contracts/health-v1.openapi.yaml (same path, operations, response codes, schema names and enum values), fix any difference in the API, and commit the file
- [X] T045 [P] [US1] Write src/Orah.Worker/Program.cs and src/Orah.Worker/StartupNotice.cs: a `BackgroundService` that logs the `worker_started` event (event name and ID only) and returns cleanly on cancellation, with the JSON console formatter. T041 should now pass.
- [X] T046 [P] [US1] Create src/Orah.Api/Dockerfile: multi-stage from `sdk:10.0.405` to `aspnet:10.0.16-noble-chiseled`, listening on 8080, running as the non-root user (research.md R7)
- [X] T047 [P] [US1] Create src/Orah.Worker/Dockerfile: multi-stage from `sdk:10.0.405` to `runtime:10.0.16-noble-chiseled`, non-root
- [X] T048 [US1] Add `api` (built from src/Orah.Api/Dockerfile, `depends_on` migrate `service_completed_successfully`, port `127.0.0.1:5080:8080`, `ConnectionStrings__Orah`, `Cors__AllowedOrigins__0=http://localhost:8081`) and `worker` (same dependency) to compose.yaml
- [X] T049 [US1] Add a `compose-smoke` job to .github/workflows/ci.yml that runs when `backend` or `compose` changed, or on `main`. It runs exactly the contracts/dev-commands.md commands: copy `.env.example` to `.env`, `docker compose up --build --wait`, call `/v1/health` with retries for up to 30 seconds and expect `200` and `"status":"healthy"`, then `docker compose down -v` in an always-run step (research.md R21).
- [X] T050 [P] [US1] Add one line to docs/02-threat-model.md about the public health endpoint: it reveals only healthy or unhealthy per part, its database check has a timeout, and rate limiting arrives with stage 1's Caddy
- [X] T051 [P] [US1] Add to docs/setup.md: start and stop everything, call the health check, run the API or Worker from an editor (with `dotnet user-secrets set ConnectionStrings:Orah ...`), and troubleshooting for a missing `.env`, Docker not running, and a port already in use
- [X] T052 [US1] Run quickstart.md Story 1 steps 1 to 8 and note the results in the PR 3 description. After merging, Deborah adds `compose-smoke` to the required checks.

**Checkpoint**: Story 1 works on its own: the backend and database run locally with one command, and the health check is right in both states.

---

## Phase 4: User Story 2 - See the Orah app reach the backend on iPhone, Android and web (Priority: P2)

**Goal**: The app opens on web, Android and iPhone and shows whether it can reach the backend.

**Independent Test**: [quickstart.md Story 2](quickstart.md#story-2-the-app-on-web-android-and-iphone-p2), steps 1 to 10, with Story 1's backend running.

### PR 4: `feat(mobile): add the Expo app with the connection screen`

- [ ] T053 [US2] Create .nvmrc (`26.15.0`) and a root package.json: `private`, `workspaces: ["apps/*"]`, `engines.node` `>=26.15.0 <27`, and `devEngines` for Node 26.15.0 and npm 11.21.3 (research.md R2, R13)
- [ ] T054 [US2] Create apps/mobile from `expo-template-blank-typescript@58.0.39`. Then add Expo Router and its requirements, react-native-web, react-dom, @expo/metro-runtime and expo-dev-client with `npx expo install`, so every version matches research.md §1.3. Set `"main": "expo-router/entry"`.
- [ ] T055 [US2] Deborah picks the development app identifier (iOS `bundleIdentifier`, Android `package`) and the URL scheme. Then write apps/mobile/app.json: name "Orah", slug `orah`, the chosen identifiers, the `expo-router` plugin, and web output. Note in the PR that the permanent identifier is settled when the domain is bought (roadmap), before any store build.
- [ ] T056 [P] [US2] Add `apps/mobile/ios/` and `apps/mobile/android/` to .gitignore (ADR 0025)
- [ ] T057 [P] [US2] Add a REUSE.toml annotation for `apps/mobile/assets/**` (0BSD, copyright 650 Industries, Inc. (Expo)) and add LICENSES/0BSD.txt with `reuse download 0BSD` (research.md R12)
- [ ] T058 [P] [US2] Add the app tooling: apps/mobile/tsconfig.json (`strict` true), apps/mobile/eslint.config.js (eslint-config-expo flat config plus eslint-config-prettier; fall back to ESLint 9.39.5 if needed), apps/mobile/.prettierrc, apps/mobile/.prettierignore (ignores src/api/schema.ts), the Jest config with the `jest-expo` preset, and these scripts in apps/mobile/package.json: `web`, `android` (`expo run:android`), `ios` (`expo run:ios`), `typecheck`, `lint`, `format:check`, `test`, `api:generate`
- [ ] T059 [US2] Add openapi-typescript 7.13.0 and openapi-fetch 0.17.0. Generate apps/mobile/src/api/schema.ts from src/Orah.Api/openapi/orah-api-v1.json with `npm run api:generate`, and check it compiles under TypeScript 6.0.3. If npm refuses openapi-typescript's TypeScript 5 peer, add an `overrides` entry in the root package.json and say why in a comment in the PR (research.md R9).
- [ ] T060 [P] [US2] Create apps/mobile/src/api/client.ts: an openapi-fetch client typed with `paths` from schema.ts, taking the base URL as a parameter
- [ ] T061 [P] [US2] Write failing tests in apps/mobile/src/config/backendAddress.test.ts for data-model.md "App: backend address" (Backend address.Source in order, and Backend address.Value accepting only `http://` or `https://` URLs)
- [ ] T062 [P] [US2] Write failing tests in apps/mobile/src/connection/checkConnection.test.ts for every transition in data-model.md "App: connection state" (`200` healthy, `503`, network error, 5-second timeout, try again), with the API client faked
- [ ] T063 [P] [US2] Write failing tests in apps/mobile/app/index.test.tsx: each state shows the text from data-model.md's state table, the "Try again" button appears in both "can't reach" states, the address tried is shown, every element has an accessibility label, and state changes are announced (FR-018)
- [ ] T064 [US2] **Deborah writes** apps/mobile/src/config/backendAddress.ts per data-model.md Backend address.Source and Backend address.Value, reading `EXPO_PUBLIC_ORAH_API_URL` and Expo's `hostUri` (research.md R10). It never reads or holds a secret (data-model.md Backend address.Secret). T061 should now pass.
- [ ] T065 [US2] **Deborah writes** apps/mobile/src/connection/checkConnection.ts and apps/mobile/src/connection/useConnection.ts: the state machine in data-model.md "App: connection state", with a 5-second timeout. T062 should now pass.
- [ ] T066 [US2] **Deborah writes** apps/mobile/app/_layout.tsx and apps/mobile/app/index.tsx: the connection screen with the texts from data-model.md, a "Try again" button, accessibility labels, announced state changes and font scaling, and colors that meet WCAG 2.2 AA contrast. T063 should now pass.
- [ ] T067 [US2] Add `app` and `api-types` jobs to .github/workflows/ci.yml. `app` runs on Linux and Windows (`app (linux)`, `app (windows)`) when `app` changed or on `main`: setup-node from .nvmrc, `npm ci`, then `typecheck`, `lint`, `format:check` and `test` (with `EXPO_NO_TELEMETRY=1`). `api-types` runs when `backend` or `app` changed: build Orah.Api, run `npm run api:generate`, then `git diff --exit-code` on src/Orah.Api/openapi/orah-api-v1.json and apps/mobile/src/api/schema.ts.
- [ ] T068 [P] [US2] Add to docs/setup.md: `npm ci` at the root, web, Android emulator and Android phone on the same Wi-Fi (JDK 17, Android Studio), iPhone simulator (Mac with Xcode 26.4 or newer, said up front), the `EXPO_PUBLIC_ORAH_API_URL` override, turning off Expo telemetry, and troubleshooting for a phone that can't reach the laptop
- [ ] T069 [US2] Run quickstart.md Story 2 steps 1 to 10 on web, an Android emulator or phone, and an iPhone simulator, and note the results (with screenshots of "Connected" on all three, SC-003) in the PR 4 description. After merging, Deborah adds `app (linux)`, `app (windows)` and `api-types` to the required checks.

**Checkpoint**: Stories 1 and 2 both work: the app shows "Connected" on web, Android and iPhone.

---

## Phase 5: User Story 3 - Every pull request is checked automatically (Priority: P3)

**Goal**: Every rule in the spec has a check that blocks a breaking PR, and no check can leave a PR waiting.

**Independent Test**: [quickstart.md Story 3](quickstart.md#story-3-checks-on-every-pr-p3): 10 rule-breaking PRs each caught, plus clean, docs-only, non-native and fork PRs.

### PR 5: `ci(mobile): build the iPhone and Android apps when native setup changes`

- [ ] T070 [US3] Add a `native-ios` job to .github/workflows/ci.yml that runs when `native` changed or on `main`. On the macOS 26 runner with the newest stable Xcode 26.x: `npm ci`, `npx expo prebuild --platform ios`, then `xcodebuild` for the iPhone simulator with code signing off (research.md R20).
- [ ] T071 [P] [US3] Add a `native-android` job to .github/workflows/ci.yml with the same conditions. On Ubuntu with Temurin JDK 17 (actions/setup-java): `npm ci`, `npx expo prebuild --platform android`, then `./gradlew assembleDebug` in apps/mobile/android.
- [ ] T072 [US3] Open a PR that touches only docs and confirm the `native-ios` and `native-android` jobs in .github/workflows/ci.yml show as skipped and the PR can merge (FR-020a). After merging, Deborah adds both to the required checks.

### PR 6: `ci: check PR titles, licenses, secrets, dependencies and code scanning`

- [ ] T073 [P] [US3] Create .github/workflows/pr-title.yml with a `pr-title` job using amannn/action-semantic-pull-request, triggered by `pull_request` types `opened`, `edited`, `synchronize` and `reopened`, allowing the types and scopes in docs/04-engineering-standards.md §2 plus the `ci` and `build` scopes, with `permissions: pull-requests: read` (research.md R12)
- [ ] T074 [P] [US3] Add a `licenses` job to .github/workflows/ci.yml that runs `reuse lint` with fsfe/reuse-action on every PR
- [ ] T075 [P] [US3] Add a `secrets` job to .github/workflows/ci.yml: check out the full history, download the gitleaks 8.30.1 Linux release, verify it against the published checksums file, and run `gitleaks git` over the PR's commits (base to head), or the pushed commits on `main`. Don't use the gitleaks GitHub Action (research.md R12).
- [ ] T076 [P] [US3] Add a `dependency-review` job to .github/workflows/ci.yml (pull requests only) with actions/dependency-review-action and `allow-licenses` set to the list in research.md R12
- [ ] T077 [P] [US3] Add `codeql` jobs to .github/workflows/ci.yml as a matrix over `csharp` (`build-mode: none`) and `javascript-typescript`, with `permissions: security-events: write` for that job only, running on PRs and on `main`. Turn off CodeQL "default setup" in the repo settings if it's on, so they don't clash.
- [ ] T078 [US3] Check in the repo's dependency graph (Insights) whether NuGet packages from Directory.Packages.props are listed. If they aren't, add a `nuget-licenses` job and .github/scripts/check-nuget-licenses.sh that lists every NuGet package, including transitive ones, with its license and fails on anything outside the research.md R12 allow-list.
- [ ] T079 [US3] Open the 10 rule-breaking test PRs from quickstart.md Story 3, plus a clean PR, a docs-only PR and one PR from a fork. Confirm each one behaves as listed, and that a typical PR finishes in under 15 minutes. Record the results in the PR 6 description, then close the test PRs (SC-004, SC-005).
- [ ] T080 [US3] Deborah updates `main`'s ruleset so every check in contracts/dev-commands.md "Required check names" is required, and confirms a failing check blocks the merge button (spec Story 3, scenario 8)

**Checkpoint**: Every rule in the constitution that a machine can check is checked on every PR.

---

## Phase 6: User Story 4 - The repo keeps itself safe and up to date (Priority: P4)

**Goal**: Dependency updates, a local secret check, and container images built on `main`.

**Independent Test**: [quickstart.md Story 4](quickstart.md#story-4-upkeep-p4), steps 1 to 4.

### PR 7: `chore: add Dependabot, Lefthook and image builds on main`

- [ ] T081 [P] [US4] Create .github/dependabot.yml for `nuget`, `npm`, `github-actions`, `docker`, `docker-compose` and `dotnet-sdk`. Weekly, grouped per ecosystem, security updates right away. In one group: Expo SDK packages (`expo`, `expo-*`, `@expo/*`, `react`, `react-dom`, `react-native`, `react-native-*`, `jest-expo`, `eslint-config-expo`), with their major versions ignored because SDK upgrades are done by hand with `npx expo install --fix`. Ignore major updates for `Microsoft.*`, `Npgsql*`, `EFCore.NamingConventions` and `dotnet-ef`, to stay on .NET 10 LTS. Ignore pgvector and PostgreSQL versions above what RDS supports (research.md R5), with a comment saying why.
- [ ] T082 [P] [US4] Add lefthook 2.3.3 as a dev dependency in the root package.json and create lefthook.yml with a `pre-commit` command that runs `gitleaks git --staged` and, if gitleaks isn't installed, stops with a message saying how to install it (research.md R14)
- [ ] T083 [P] [US4] Add an `images` job to .github/workflows/ci.yml that runs only on pushes to `main`. A matrix over `ubuntu-24.04` (amd64) and `ubuntu-24.04-arm` (arm64) builds src/Orah.Api/Dockerfile, src/Orah.Worker/Dockerfile and deploy/migrate.Dockerfile with docker/build-push-action and `push: false` (research.md R7).
- [ ] T084 [US4] Add to docs/setup.md: installing gitleaks, and what the pre-commit check does and how to fix a blocked commit
- [ ] T085 [US4] Run quickstart.md Story 4 steps 1 to 4 (CodeQL results, the first Dependabot PRs passing the checks, a fake secret blocked locally, and images built on `main`) and record the results

**Checkpoint**: All four stories work on their own.

---

## Phase 7: Polish and cross-cutting concerns

### PR 8: `docs: finish the setup guide after fresh-machine tests`

- [ ] T086 [P] Finish docs/setup.md: a troubleshooting section covering every edge case in spec.md, and a short "what you just ran" overview linking ADR 0009, ADR 0020 and ADR 0024
- [ ] T087 [P] Link docs/setup.md from README.md and CONTRIBUTING.md ("How code gets in")
- [ ] T088 Fresh-machine test: Deborah follows docs/setup.md on macOS (a fresh user account) and Linux (an Ubuntu virtual machine). Time it from a fresh clone (with prerequisites already installed) to "Connected" on web and Android, fix every problem in the guide, and record the times and fixes in the PR description (SC-001, SC-002). Open a "help wanted: test the setup guide on Windows" issue. It doesn't block this PR, and whatever it finds gets fixed when found (research.md R22).
- [ ] T089 [P] Mark the skeleton item done in docs/05-roadmap.md, and update "Current phase" in CLAUDE.md
- [ ] T090 Run every section of quickstart.md once more on `main`, including "Closing the milestone" (SC-003, SC-007: ADR 0021's table unchanged, SC-008: CI green on `main`)

---

## Dependencies and execution order

### Phase dependencies

- **Setup (Phase 1)**: PR 0 (ADRs) needs nothing. T005 to T010 can start once ADRs 0024 to 0026 are accepted, or alongside PR 0 since they don't depend on them.
- **Foundational (Phase 2)**: needs Setup. Blocks every story.
- **US1 (Phase 3)**: needs Foundational. PR 2 comes before PR 3 (the API uses Infrastructure).
- **US2 (Phase 4)**: needs US1's PR 3. The app generates its types from the API's OpenAPI file and connects to the running API.
- **US3 (Phase 5)**: PR 5 needs US2 (it builds the app). PR 6 needs only Foundational, but its test PRs exercise every check, so run them after PR 5.
- **US4 (Phase 6)**: the Dependabot and Lefthook tasks need only Foundational (Lefthook needs T053's root package.json). The `images` job needs PR 3's Dockerfiles.
- **Polish (Phase 7)**: needs everything.

### Story dependencies

Unlike a typical feature, these stories build on each other, because the skeleton is layered: US2's app needs US1's API, and US3's checks need code to check. Each story is still **testable on its own** at its checkpoint, with the quickstart section for that story.

### Inside each PR

- Tests are written first and fail before the code (T013, T027, T028, T039 to T041, T061 to T063).
- Project files before code, code before Dockerfiles, Dockerfiles before Compose, Compose before the CI job that runs it.
- A project is added to Orah.slnx and the architecture test references in the same task that creates it, so `main` never has a project the architecture tests don't see.

## Parallel opportunities

```text
PR 0:  T001, T002, T003 together
PR 1:  T006, T007, T008, T009 together; then T016, T017, T018 together; T021, T022 alongside
PR 2:  T026 and T028 alongside T025; T032 and T033 alongside T029 to T031
PR 3:  T038 alongside T037; T040, T041 alongside T039; T045, T046, T047 alongside T042 to T044; T050, T051 alongside T049
PR 4:  T056, T057, T058 together; T060 to T063 together (after T059)
PR 5:  T071 alongside T070
PR 6:  T073 to T077 together (all different jobs, but T074 to T077 share ci.yml, so merge with care)
PR 7:  T081, T082, T083 together
PR 8:  T086, T087, T089 together
```

Deborah's tasks (T013, T014, T029, T030, T042, T064 to T066) are on the critical path of their PRs. Claude's drafts for the same PR can be prepared alongside so they're ready for review.

## Parallel example: User Story 1, PR 3

```text
Together, after T037 and T038:
  T039 "Failing health endpoint tests in tests/Orah.Integration.Tests/Api/HealthEndpointTests.cs"
  T040 "Failing CORS and error tests in tests/Orah.Integration.Tests/Api/CorsAndErrorTests.cs"
  T041 "Failing Worker startup test in tests/Orah.Integration.Tests/Worker/WorkerStartupTests.cs"

Then together:
  T042 (Deborah) health endpoint, T045 Worker, T046 API Dockerfile, T047 Worker Dockerfile
```

## Implementation strategy

### MVP first (User Story 1)

1. PR 0 (ADRs), then PR 1 (Setup and Foundational).
2. PRs 2 and 3 (US1).
3. **Stop and validate:** quickstart.md Story 1. A contributor can run the whole backend with one command. That's a working base for self-hosting, and the point where the learning curve is steepest (C#, EF Core, ASP.NET Core).

### Incremental delivery

| After | What works |
|-------|-----------|
| PR 1 | The solution builds, Core's first rule is tested, and the architecture rules are enforced in CI |
| PR 3 | US1: backend and database with one command (MVP) |
| PR 4 | US2: the app on web, Android and iPhone shows "Connected" |
| PR 6 | US3: every PR checked; the full required-check list in the ruleset |
| PR 7 | US4: upkeep is automatic |
| PR 8 | The guide is proven on fresh machines; the Foundations skeleton item is done |

## Notes

- One task (or a small group) per commit. Squash merge keeps one commit per PR on `main`.
- A PR may merge only when CI is green and Deborah has read every line Claude drafted.
- If a fallback from plan.md's Risks table is used (ArchUnitNET core package, ESLint 9, Node 24, the npm override, the NuGet license job), say so in the PR and update research.md in the same PR.
