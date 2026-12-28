# Quickstart: validating the project skeleton

**Feature**: [spec.md](spec.md) · **Plan**: [plan.md](plan.md)

How to prove the skeleton works, story by story. This isn't the setup guide (that's `docs/setup.md`, written during implementation). It's the checklist used to accept each PR and to close the milestone. Commands come from [contracts/dev-commands.md](contracts/dev-commands.md).

## Prerequisites

| Tool | Version | Needed for |
|------|---------|-----------|
| Git | any recent | everything |
| Docker Desktop (or Docker Engine with Compose v2) | current | database, backend, integration tests |
| .NET SDK | 10.0.405 (from `global.json`) | backend |
| Node.js | 26.15.0 (from `.nvmrc`) | app |
| Android Studio with an emulator, and JDK 17 | current | Android |
| Xcode | 26.4 or newer, on a Mac | iPhone |
| gitleaks | 8.30.1 | the local pre-commit check (Story 4) |

## Story 1: backend and database (P1)

1. Fresh clone, then `cp .env.example .env`.
2. `docker compose up --build --wait`.
   **Expect:** `db` and `migrate` finish first, then `api` and `worker` are running. The Worker's log shows `worker_started`.
3. `curl -i http://localhost:5080/v1/health`.
   **Expect:** `200` and `{"status":"healthy","parts":[{"name":"api","status":"healthy"},{"name":"database","status":"healthy"}]}`.
4. `docker compose stop db`, then call the health check again.
   **Expect:** `503`, `database` is `unhealthy`, and the API keeps running.
5. `docker compose start db`, then call the health check again within 10 seconds.
   **Expect:** `200`, healthy, without restarting the API.
6. Run `docker compose down`, then `docker compose run --build --rm migrate`, then `dotnet run --project src/Orah.Api` (after setting the user secret from the guide).
   **Expect:** the same health response on the same port.
7. `dotnet build`, `dotnet format --verify-no-changes` and `dotnet test`.
   **Expect:** no warnings, no formatting changes, all tests pass, including the integration tests against a real PostgreSQL container.
8. `docker compose down`.
   **Expect:** nothing from Orah is left running.

**Missing `.env`:** step 2 without step 1 stops with "Copy .env.example to .env first".

## Story 2: the app on web, Android and iPhone (P2)

With Story 1's backend running:

1. `npm ci` at the repo root.
2. Web: `npm run web --workspace apps/mobile`. **Expect:** "Connected to Orah's backend."
3. Android emulator: `npm run android --workspace apps/mobile`. **Expect:** "Connected".
4. Android phone on the same Wi-Fi: open the development build. **Expect:** "Connected", with no address typed in.
5. iPhone simulator (Mac): `npm run ios --workspace apps/mobile`. **Expect:** "Connected".
6. `docker compose stop api`, then tap "Try again". **Expect:** "Can't reach Orah's backend at http://…:5080", with the address shown.
7. `docker compose start api`, then tap "Try again". **Expect:** "Connected" within 10 seconds (SC-006).
8. `docker compose stop db`, then tap "Try again". **Expect:** "Orah's backend is running but can't reach its database."
9. Turn on VoiceOver or TalkBack, and set the largest text size. **Expect:** every element is read out, the state change is announced, and no text is cut off.
10. `npm run typecheck`, `lint`, `format:check` and `test` in `apps/mobile`. **Expect:** all pass. The tests cover all three states and the accessibility labels.

## Story 3: checks on every PR (P3)

Open these 10 test PRs from a branch (then close them). One of them also comes from a fork.

| # | Change | Expect |
|---|--------|--------|
| 1 | Title `updated stuff` | `pr-title` fails and shows the expected format |
| 2 | A new `.cs` file with the header `SPDX-License-Identifier: GPL-2.0-only` (pasted code under a license Orah doesn't use) | `licenses` fails and names the file and the missing license |
| 3 | Badly formatted C# | `dotnet` fails at the formatting step |
| 4 | An unused variable (a compiler warning) | `dotnet` fails at the build step |
| 5 | A failing test | `dotnet` fails at the test step |
| 6 | `Orah.Core` references `Orah.Infrastructure` | `dotnet` fails in the architecture tests, naming the rule |
| 7 | A fake AWS key in a file | `secrets` fails |
| 8 | Change the health response without running `api:generate` | `api-types` fails |
| 9 | Add an npm package with a GPL license | `dependency-review` fails |
| 10 | Break `app.json` so the native build fails | `native-ios` and/or `native-android` fail |

Also check:
- A clean PR passes every check (SC-004).
- A docs-only PR shows code checks as **skipped** and can merge (FR-023).
- A PR that doesn't touch the native setup shows `native-ios` and `native-android` as **skipped** and can merge (FR-020a).
- The fork PR runs every check without secrets, and the CLA bot asks for a signature (scenario 7).
- A failing required check blocks the merge button (scenario 8).
- A typical PR's checks finish in under 15 minutes (SC-005).

## Story 4: upkeep (P4)

1. After merging, the CodeQL results show C# and TypeScript scanned.
2. Within a week, Dependabot opens grouped update PRs for NuGet, npm, GitHub Actions and Docker, and they run the same checks.
3. `npm ci` installs Lefthook's hooks. Committing a file with a fake key is stopped, with a message. Uninstalling gitleaks and committing again stops with an install message, not a silent pass.
4. On `main`, the `images` job builds the API, Worker and migration images for amd64 and arm64, and publishes nothing.

## Closing the milestone

- SC-001: someone who hasn't seen the repo follows `docs/setup.md` from a fresh clone to "Connected" on web and Android in under 30 minutes (prerequisites already installed).
- SC-002: the guide has been followed on at least two of macOS, Windows and Linux, and fixes were made.
- SC-003: "Connected" on web, Android and iPhone.
- SC-007: ADR 0021's "Who hears what" table is unchanged.
- SC-008: CI is green on `main`.
