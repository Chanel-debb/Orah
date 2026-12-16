# Feature Specification: Project skeleton

**Feature Branch**: `docs/spec-project-skeleton` (the spec). The code arrives later in its own small PRs.

**Created**: 2026-12-15

**Status**: Draft

**Input**: User description: "The project skeleton for Orah (the Foundations milestone in docs/05-roadmap.md). Goal: a contributor can clone the repo and, by following one setup guide, run everything locally: the empty backend (API and worker), the database, and the Orah app on iPhone, Android and web. Every pull request is checked automatically: it builds, tests pass, code style and the architecture rules (ports and adapters) are enforced, every file has a license, and the PR title follows Conventional Commits. No Deb features yet: the app shows a placeholder screen that confirms it can reach the backend's health check. Follow docs/03-architecture/code-structure.md, docs/04-engineering-standards.md and the constitution."

**Roadmap**: the "empty skeleton" item of [Foundations in code](../../docs/05-roadmap.md#foundations-in-code-about-3-to-5-weeks-of-work). The prototypes, the domain and the personality guide in that milestone are separate work.

## Clarifications

### Session 2026-12-15

- Q: How do contributors run the app on iPhone? → A: Development builds made on the contributor's own computer. iPhone needs a Mac with Xcode. Expo's sandbox app and its cloud build service aren't used.
- Q: Which projects get created now? → A: Only the projects that hold something now. Each adapter project, and Evals, is created when the first feature needs it. The code PR adds a line saying so to code-structure.md.
- Q: Does CI build the real iPhone and Android apps? → A: Yes, on `main` and on PRs that touch the app's native setup. That check must never leave a PR waiting: either it isn't a required check, or it reports "skipped" when it doesn't run.
- Q: How do we make sure setup works on every operating system, not just one Mac? → A: Two layers. Automatic: every PR's backend checks run on Linux, Windows and macOS, and the app checks on Linux and Windows (checks that need containers run on Linux only). By hand: Deborah tests the setup guide on macOS (a fresh user account) and Linux (a fresh virtual machine) before the milestone closes, and a Windows test by a real person is requested in a "help wanted" issue that doesn't block the milestone. Text files use the same line endings on every system.

## User Scenarios & Testing *(mandatory)*

The people in these stories are **contributors**: Deborah, and anyone from the open source community who clones the repo. Nobody chats with Deb yet.

### User Story 1 - Run the backend and database locally (Priority: P1)

A contributor clones the repo, installs the prerequisites the setup guide lists, and starts the database, the API and the worker with one command. They open the API's health check and see that the backend is up and can reach the database. The worker shows in its log that it started.

**Why this priority**: Everything else (the app, the tests, every future feature) depends on the backend and database running the same way on every laptop. This is also the base of the self-hosting path ([ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md), stage 0).

**Independent Test**: On a clean machine with only the listed prerequisites, follow the backend part of the setup guide. The health check reports "healthy", the worker reports it started, and stopping everything with one command leaves nothing running.

**Acceptance Scenarios**:

1. **Given** a fresh clone and the prerequisites installed, **When** the contributor runs the one start command from the setup guide, **Then** the database, API and worker all start, and the health check reports healthy.
2. **Given** everything is running, **When** the database is stopped, **Then** the health check reports "unhealthy" (database unreachable) instead of crashing, and reports healthy again once the database is back.
3. **Given** a contributor who wants to debug, **When** they follow the guide's "run from your editor" steps, **Then** they can run the API or the worker outside a container, against the same local database.
4. **Given** the backend has started at least once, **When** the database schema is checked, **Then** it was created by the versioned migration process, not by hand.

---

### User Story 2 - See the Orah app reach the backend on iPhone, Android and web (Priority: P2)

A contributor starts the app on the web, on Android and on iPhone. Each one opens a placeholder screen that says Orah is connected to the backend. If the backend can't be reached, the screen says so in plain words, shows which address it tried, and offers a way to try again.

**Why this priority**: The constitution says a feature isn't done until it works on all three platforms. Proving the app runs on all three, and can talk to the backend, before any Deb feature exists means milestone 1 starts with Deb, not setup.

**Independent Test**: With the backend from Story 1 running, open the app on each platform and see "connected". Stop the backend and see "can't reach the backend". Start it again, tap "try again", and see "connected".

**Acceptance Scenarios**:

1. **Given** the backend is running, **When** the app opens in a web browser, **Then** the placeholder screen shows "connected".
2. **Given** the backend is running, **When** the app opens on an Android emulator or Android phone, **Then** the placeholder screen shows "connected".
3. **Given** the backend is running, **When** the app opens on an iPhone simulator or iPhone, **Then** the placeholder screen shows "connected". The app runs on iPhone as a development build made on the contributor's own Mac, the same kind of build the app will need once it has its own native pieces.
4. **Given** the backend is stopped, **When** the app opens on any platform, **Then** the screen says it can't reach the backend, shows the address it tried, and offers "try again". It never shows a blank screen or a technical error dump.
5. **Given** a phone on the same network as the contributor's laptop, **When** the contributor sets the backend address as the setup guide explains, **Then** the phone reaches the backend running on the laptop.
6. **Given** a screen reader is on, or the phone's text size is set to the largest, **When** the placeholder screen opens, **Then** every element has a spoken label and the text grows without being cut off.

---

### User Story 3 - Every pull request is checked automatically (Priority: P3)

A contributor opens a pull request. Without anyone doing anything, the PR gets checked: everything builds, all tests pass, formatting and code style are right, the architecture rules hold, every file has a license, no secrets are in it, the PR title follows Conventional Commits, and the app's generated API types match the backend's API. The PR can't merge into `main` until every required check passes.

**Why this priority**: These checks guard the rules in the constitution (ports and adapters, licenses, no secrets) for every contributor, from the first line of code. They can only be proven once there is code from Stories 1 and 2 to check, which is why this comes third, but the milestone isn't done until they are green.

**Independent Test**: Open 10 test PRs, each breaking exactly one rule: a bad title, a wrong license header, a badly formatted file, a compiler warning, a failing test, the core referencing an adapter, a fake secret, out-of-date API types, a dependency with a non-permissive license, and a change to the app's native setup that breaks its build. Each one is blocked by the matching check with a message that says what to fix. A clean PR passes every check.

**Acceptance Scenarios**:

1. **Given** a PR titled "updated stuff", **When** checks run, **Then** the title check fails and explains the expected format (for example `feat(api): add health check`).
2. **Given** a PR that makes the core project depend on the infrastructure project or any adapter, **When** checks run, **Then** the architecture check fails and names the broken rule.
3. **Given** a PR that adds a file whose license information is missing or wrong (for example a header naming a license the repo doesn't have, such as pasted GPL code; the repo's license map already covers files with no header), **When** checks run, **Then** the license check fails and names the file.
4. **Given** a PR with code that isn't formatted to the project's style, or that has a compiler warning, **When** checks run, **Then** the build or style check fails.
5. **Given** a PR that changes the backend's API without regenerating the app's API types, **When** checks run, **Then** the "API types up to date" check fails.
6. **Given** a PR that contains something that looks like a secret, **When** checks run, **Then** the secret scan fails.
7. **Given** a PR from a fork by an outside contributor, **When** checks run, **Then** every check runs and passes or fails on its merits, without needing any of the repo's secrets, and the existing CLA check still asks them to sign.
8. **Given** any required check failed, **When** someone tries to merge, **Then** `main`'s protection blocks it.
9. **Given** a PR that adds a dependency whose license isn't permissive (MIT, Apache 2.0, BSD and similar), **When** checks run, **Then** the dependency review check flags it.
10. **Given** a PR that changes the app's native setup in a way that breaks the iPhone or Android build, **When** checks run, **Then** the native build check fails. On a PR that doesn't touch the native setup, the check doesn't run and never blocks the merge.

---

### User Story 4 - The repo keeps itself safe and up to date (Priority: P4)

The repo watches for security problems and outdated dependencies on its own, and contributors catch the most common mistakes (a secret, bad formatting) before they even commit.

**Why this priority**: The engineering standards turn these on "with the first code". They matter for the long run but nothing in Stories 1 to 3 depends on them.

**Independent Test**: After merging, a code scanning run shows results for both the backend and the app code, dependency update PRs start arriving on the weekly schedule, and a commit containing a fake secret is stopped on the contributor's laptop when the local checks are installed.

**Acceptance Scenarios**:

1. **Given** the skeleton is merged, **When** a PR is opened or `main` changes, **Then** code scanning runs on the backend and the app code.
2. **Given** an outdated dependency in the backend, the app, the CI workflows or the container images, **When** the weekly update runs, **Then** a grouped update PR is opened, and it goes through the same checks as any other PR.
3. **Given** the contributor installed the local checks as the setup guide explains, **When** they try to commit a fake secret, **Then** the commit is stopped with a message saying why.
4. **Given** a change lands on `main`, **When** the main branch checks run, **Then** the API and worker container images are built (not published), so a broken image is caught early.

---

### Edge Cases

- **Container runtime not running, or a port already in use:** the start command stops with a message that names the problem and points to the guide's troubleshooting section, rather than a long stack trace.
- **Database still starting when the API starts:** the API keeps running and reports "unhealthy" until the database is ready, then reports healthy, without a restart.
- **Contributor on Windows or Linux:** the backend, database, web app and Android app work on macOS, Windows and Linux. Running the app on iPhone needs a Mac with Xcode, and the guide says so up front, so contributors without a Mac know they can still do everything else.
- **Phone can't reach the laptop** (different network, firewall, or the address still says "localhost"): the placeholder screen shows the address it tried, and the guide's troubleshooting section covers these cases.
- **Backend stops while the app is open:** the next check shows "can't reach the backend", and "try again" recovers once the backend is back.
- **Health check is open to anyone:** it answers without sign-in, so it reveals only "healthy" or "unhealthy" and which part is failing (API or database). It never reveals versions, connection details, hostnames or anything about users.
- **The browser blocks the web app's requests to the backend:** the backend accepts browser requests from the local web app's address, and from no other site.
- **A PR changes only docs:** the code checks still report a result (passing or skipped), so a docs-only PR is never stuck waiting for a check that never runs.
- **A PR doesn't touch the app's native setup:** the native app build doesn't run, and the PR still merges without waiting for it (FR-020a).
- **Someone pins a CI action to a tag instead of a fixed version, or gives a workflow more permissions than it needs:** this is caught in review, following the CI hygiene rules in the engineering standards.

## Requirements *(mandatory)*

### Functional Requirements

**Repo shape and architecture**

- **FR-001**: The repo MUST follow the layout in [code-structure.md](../../docs/03-architecture/code-structure.md): the app under `apps/mobile`, the backend projects under `src`, the test projects under `tests`. Only projects that hold something now get created: the core, infrastructure, API and worker projects, plus the core unit tests, architecture tests and integration tests. Adapter projects and the evals project are created by the first feature that needs them, and none of them is created empty.
- **FR-001a**: The code PR MUST add a line to [code-structure.md](../../docs/03-architecture/code-structure.md) saying that each project is created when the first feature needs it, so the doc and the repo don't seem to disagree.
- **FR-002**: The core project MUST NOT depend on the infrastructure project, any adapter project or any host. An automated architecture test MUST enforce this, and MUST also cover projects added later (for example any future adapter project), without anyone having to remember to update the test.
- **FR-003**: Shared build settings MUST be set once for all backend projects: compiler warnings fail the build, nullable checks are on, the recommended code analyzers are on, and every package version is set in one central place.
- **FR-003a**: Text files MUST be stored with the same line endings on every operating system, so builds and formatting checks give the same result on Windows, macOS and Linux.
- **FR-004**: The API and the worker MUST be two separate programs built from the same codebase ([ADR 0009](../../docs/adr/0009-api-and-worker-hosts.md)). Neither holds any Deb feature yet.

**Backend and database**

- **FR-005**: The API MUST offer a health check that reports "healthy" when the API is running and can reach the database, and "unhealthy" otherwise, naming which part failed. It MUST NOT reveal versions, connection details or any user information.
- **FR-006**: The health check MUST be described in the API's published contract, under the versioned URL scheme from the engineering standards, so the app's API types can be generated from it.
- **FR-007**: The worker MUST start, report in its log that it started, and shut down cleanly when asked to stop.
- **FR-008**: The database MUST be the one chosen in [ADR 0005](../../docs/adr/0005-data-postgres-pgvector.md), with vector search available, and its schema MUST be created only through versioned migrations. The skeleton creates no tables that hold user data.
- **FR-009**: One command MUST start the database, the API and the worker for local development, and one command MUST stop them. The same setup is the starting point for self-hosting ([ADR 0020](../../docs/adr/0020-deployment-stages-and-running-costs.md)).
- **FR-010**: Contributors MUST be able to run the API or the worker from their editor (for debugging) against the same local database.
- **FR-011**: Local secrets and settings MUST live outside tracked files. The skeleton needs no real secret to run; any local-only value (such as the local database password) comes from an example file the contributor copies, which holds no real secret.
- **FR-012**: The backend MUST accept browser requests only from the app's known local addresses, not from any website.
- **FR-013**: Logs from the API and worker MUST be structured, and MUST NOT contain secrets or connection strings.

**The app**

- **FR-014**: The app MUST run on web, Android and iPhone from one codebase.
- **FR-015**: The app MUST open on a placeholder screen that calls the backend's health check and shows one of three states in plain words: checking, connected, or can't reach the backend (with the address it tried and a "try again" action).
- **FR-016**: The backend address the app uses MUST be configurable without changing code, so the app can reach a backend on the same machine, on another machine on the local network, or (later) a hosted one.
- **FR-017**: The app MUST call the backend only through API types generated from the backend's published contract.
- **FR-018**: The placeholder screen MUST meet the accessibility rules in the engineering standards: spoken labels for every element, text that follows the phone's text size setting, and colors that meet contrast requirements. App tests MUST check its accessibility labels.
- **FR-019**: The app MUST NOT add any outside service (analytics, crash reporting, cloud builds) unless [ADR 0021](../../docs/adr/0021-privacy-architecture.md) and the threat model are updated in the same PR.

**Checks on every pull request**

- **FR-020**: Every PR MUST automatically run, and `main` MUST require passing:
  - the PR title check (Conventional Commits, with the types and scopes from the engineering standards),
  - backend: build with warnings as errors, formatting and style, unit tests, architecture tests, and integration tests against a real database in a container,
  - app: type check, lint, formatting and tests,
  - the "generated API types are up to date" check,
  - the license check (every file has license information),
  - the secret scan,
  - code scanning for the backend and app code, and dependency review that flags non-permissive licenses,
  - the existing CLA check.
- **FR-020a**: CI MUST build the real iPhone and Android apps on `main` and on every PR that touches the app's native setup. This check MUST never leave a PR waiting: either it isn't a required check, or it reports "skipped" on PRs where it doesn't run.
- **FR-020b**: The backend checks MUST run on Linux, Windows and macOS, and the app checks on Linux and Windows. Checks that need containers (integration tests, the Compose smoke test) run on Linux only, because GitHub's Windows and macOS machines can't run Linux containers.
- **FR-021**: Every check MUST work on PRs from forks without any repository secret.
- **FR-022**: Every check MUST say what failed and, where possible, how to fix it.
- **FR-023**: A PR MUST never be left waiting on a required check that never runs, whether it changes only docs or skips the native build.
- **FR-024**: CI workflows MUST follow the CI hygiene rules in the engineering standards: third-party actions pinned to a fixed version, the least permissions each workflow needs, and no secrets in workflow files.
- **FR-025**: On `main`, CI MUST also build the API and worker container images (without publishing them).

**Upkeep and local checks**

- **FR-026**: Automatic dependency updates MUST be on for the backend, the app, CI workflows and container images: grouped weekly, with security fixes right away.
- **FR-027**: The setup guide MUST explain how to install local checks that scan for secrets before each commit.

**The setup guide**

- **FR-028**: There MUST be one setup guide, linked from the README and CONTRIBUTING, that takes a contributor from a fresh clone to everything running: prerequisites (with versions) for macOS, Windows and Linux, the start and stop commands, running the app on each platform, running all the tests and checks locally, and a troubleshooting section for the edge cases above.
- **FR-029**: Every command in the setup guide MUST be one that CI or a fresh-machine test actually runs, so the guide can't quietly go out of date.

**Licenses and dependencies**

- **FR-030**: Every new file MUST be covered by the repo's license map: code under AGPL-3.0-only, docs under CC BY 4.0 ([ADR 0023](../../docs/adr/0023-licensing-agpl-and-cla.md)).
- **FR-031**: Every dependency added by the skeleton MUST have a permissive license (MIT, Apache 2.0, BSD or similar) and be actively maintained, checked at the exact version added. Big or hard-to-swap choices made while planning get an ADR.

### Key Entities

- **Health status**: what the health check reports. Overall state (healthy or unhealthy) and the state of each part checked (API, database). Holds no user data and nothing about the server's setup.
- **Backend address**: the setting that tells the app where the backend is. Differs per machine and per platform; never contains a secret.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A contributor who has never seen the repo, with the listed prerequisites already installed, goes from a fresh clone to the backend healthy and the app showing "connected" on web and Android in under 30 minutes, following only the setup guide and without asking anyone.
- **SC-002**: Before the milestone closes, the setup guide is tested by hand on macOS (a fresh user account) and Linux (a fresh virtual machine), and every problem found is fixed in the guide. A Windows test by a real person is requested in a "help wanted" issue. It doesn't block closing the milestone, and anything it finds is fixed when found.
- **SC-003**: The placeholder screen shows "connected" on all three platforms: web, Android and iPhone.
- **SC-004**: Each of the 10 rule-breaking test PRs in Story 3 is caught by the matching check, 10 out of 10, and a clean PR passes every check.
- **SC-005**: All checks on a typical PR finish in under 15 minutes.
- **SC-006**: After the backend or the database is stopped and started again, the app shows the right state within 10 seconds of "try again", with no restart of the app.
- **SC-007**: Zero new outside services: the "Who hears what" list in ADR 0021 is unchanged by this feature (or updated in the same PR if planning finds one is needed).
- **SC-008**: The roadmap's Foundations "done when" for the skeleton is met: CI is green on `main` with the empty app.

## Assumptions

- **Tech choices are already made** in the ADRs and engineering standards (backend, app framework, database, test tools, CI platform). This spec doesn't reopen them; the plan applies them.
- **No Deb features, no user data.** No sign-in, no chat, no tables holding user data. The "every record has a `user_id`" rule and row-level security start with milestone 1's first table.
- **Log redaction and tracing** (engineering standards section 8) arrive with the first feature that handles user content. The skeleton only sets up structured logs and keeps secrets out of them.
- **Deb's evals and Maestro flows** don't run yet: there's no Deb behavior to test. Their workflows come with milestone 1 or later.
- **No hosting.** The skeleton runs only on contributors' machines. Container images are built in CI to catch problems but not published. AWS starts at milestone 5.
- **Branch protection** already exists on `main`. The new checks get added to its required list by hand in GitHub's settings once they've run once; the setup guide or the PR notes say which ones.
- **Prerequisite install time** (for example the iPhone and Android development tools, which are large downloads) isn't counted in SC-001.
- **The setup guide** lives in `docs/` and is linked from the README and CONTRIBUTING, which keeps the README short.
- **Text on the placeholder screen** is plain and friendly, but it isn't Deb speaking. Deb's voice and personality start in milestone 1.
