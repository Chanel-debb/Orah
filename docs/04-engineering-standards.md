# Engineering standards

How code gets written, tested, reviewed and shipped in Orah. These rules apply from the first line of code. If a rule gets in the way, change it here in a PR instead of quietly ignoring it.

Last updated: 2026-12-15

## 1. Git workflow

- **`main` always works.** Nothing lands on `main` without a pull request (PR), even when working solo.
- **Short-lived branches**, named by type and kebab-case:
  - `feat/hype-scheduling`, `fix/mood-reset-time`, `docs/privacy-screen`, `test/memory-rules`, `refactor/voice-port`, `chore/update-packages`
- **One PR, one change.** Small PRs are easier to review and easier to undo.
- **Squash merge.** Each PR becomes one commit on `main`, and the PR title is that commit's message. Delete the branch after merging.
- **Outside contributors sign the CLA** on their first PR ([ADR 0023](adr/0023-licensing-agpl-and-cla.md)). The CLA bot blocks the merge until they do.
- **Branch protection on `main`:** require a PR, require CI to pass, no force pushes, no deletion. GitHub only offers this on private repos with a paid plan, so it gets switched on when the repo goes public at the end of Phase 0, before any code is written.

## 2. Commit messages and versions

- **Conventional Commits**, which we already use for docs: `type(scope): what changed`
  - Types: `feat`, `fix`, `docs`, `test`, `refactor`, `perf`, `chore`, `ci`, `build`
  - Scopes (optional): `core`, `api`, `worker`, `mobile`, `infra`, `voice`, `memory`, `docs`
  - Examples: `feat(memory): add one-tap undo for memory chips`, `fix(worker): fire hype at the user's local time`
- **Breaking changes** add `!`: `feat(api)!: rename /messages to /chat`
- A CI check makes sure every PR title follows this format.
- **Versions follow Semantic Versioning** (`0.1.0`, `0.2.0`, ...). Release notes are generated from the commit history. The tool gets picked when we ship v0.1.

## 3. How a feature gets built (definition of done)

1. **Spec** with Spec Kit: what it does and why, linked to the scope in [01-users-and-scope.md](01-users-and-scope.md).
2. **Plan and tasks** with Spec Kit. Big or long-lasting choices get an ADR ([ADR 0001](adr/0001-record-architecture-decisions.md)).
3. **Threat model check:** does this feature touch any threat in [02-threat-model.md](02-threat-model.md) or any outside service in [ADR 0021](adr/0021-privacy-architecture.md)? If so, update them.
4. **Code with tests** (section 5). Core logic is test-first.
5. **Docs updated** where behavior changed.
6. **PR reviewed** (section 4) and **CI green** (section 6).
7. **Merged.** It's done when it's on `main`, not when it works on the laptop.

## 4. Code review

Every PR gets reviewed before it merges. Deborah writes the core logic; Claude reviews it and doesn't rewrite it unless she asks ([CLAUDE.md](../CLAUDE.md)).

**Review comments come in two kinds:**

| Kind | Examples | What happens |
|------|----------|--------------|
| **Must fix** | A bug or wrong logic, a security or privacy problem, a broken rule (money, deletion, ports and adapters), a missing test for core logic | The PR waits until it's fixed |
| **Suggestion** | Clearer naming, a simpler way to write it, a small performance tweak | The author decides |

**How a review goes:**
1. The author opens the PR, filling in the PR template (what changed, why, how it was tested, which spec it belongs to).
2. The reviewer explains each issue and why it matters. For a logic bug, the reviewer shows a test case that breaks it.
3. The author fixes it and pushes again. The reviewer re-checks.
4. If the author is stuck or short on time, they can say "fix it". Claude makes the change, and Deborah goes through it line by line until she can explain it.
5. **A known bug never merges.**

**Honesty about AI help:** when Claude drafted part of a PR, the PR description says which part. The README already says Orah is built with Claude as a pair programmer and reviewer.

## 5. Testing

### What gets tested, and how

| Layer | What it checks | Tools | When it runs |
|-------|----------------|-------|--------------|
| **Core unit tests** (`Orah.Core.Tests`) | Deb's rules: mood, hype, memory, permissions, deletion | xUnit v3, fakes for ports | Every PR |
| **Architecture tests** (`Orah.Architecture.Tests`) | Core never depends on an adapter; modules don't reach into each other | ArchUnitNET | Every PR |
| **Integration tests** (`Orah.Integration.Tests`) | Database, migrations, row-level security, adapters against real services or containers | xUnit v3, Testcontainers (real PostgreSQL with pgvector) | Every PR |
| **App tests** (`apps/mobile`) | Screens and components behave and are accessible | Jest, React Native Testing Library | Every PR |
| **End-to-end flows** | Real journeys on a simulator: sign in, send a voice note, see a memory chip | Maestro | Before each release, nightly later |
| **Deb's evals** (`Orah.Evals`) | How Deb behaves: tone matches mood, no hype when you're Upset, Sad or Stressed, memory rules, safety, never touching money | Our own eval runner | When prompts, models or Agent code change, and nightly. Not on every PR, because they cost money. |

### Rules

- **Test-first for `Orah.Core`.** Write a failing test that describes the rule, make it pass, then clean up. Everything else gets tests alongside the code.
- **Every bug fix starts with a test that reproduces the bug.**
- **Use fakes for our own ports** (a `FakeClock`, an in-memory memory store). Use NSubstitute only when a fake would be overkill.
- **Time is injected.** Core never calls `DateTime.UtcNow`; it uses .NET's `TimeProvider`, so tests can say "it's 4:59 am on a Monday" and check that the 5:00 hype fires.
- **Integration tests use real PostgreSQL** in a container, not an in-memory fake, so migrations and row-level security get tested for real.
- **Test data is made up.** Never put a real conversation, voice note or memory in a test, fixture or eval.
- **Coverage is a signal, not a target.** CI reports it, and Core's coverage must not go down. No writing tests just to raise a number.

### Why these tools

- **xUnit v3:** the most common choice for new .NET projects and the one the .NET team itself uses. It runs tests in parallel by default and works natively with the .NET 10 test runner.
- **No assertion library.** FluentAssertions switched from Apache 2.0 to a paid commercial license in version 8 (January 2025), which is exactly the kind of surprise our dependency rules guard against. xUnit's own `Assert` covers what we need.
- **NSubstitute** (BSD) instead of Moq, after Moq shipped SponsorLink in 2023 and quietly collected developers' email hashes at build time.
- **ArchUnitNET** (Apache 2.0): actively maintained, with an xUnit v3 package, and it handles module rules for a modular monolith, not just simple layer rules.
- **Maestro** (Apache 2.0): Expo documents it, and its tests are short YAML files. The local tool is free; its paid cloud is optional.

## 6. Continuous integration (GitHub Actions)

**On every PR:**
- Check the PR title format (section 2)
- .NET: restore, build (warnings are errors), check formatting, run unit, architecture and integration tests
- App: type check, lint, run tests
- Check that the generated TypeScript API client is up to date (section 10)
- Scan for secrets (gitleaks)
- Check that every contributor has signed the CLA, and that every file has a license (`reuse lint`)
- Once the repo is public: CodeQL code scanning (C# and TypeScript) and dependency review, both free for public repos

**On `main`:** everything above, plus building the container images.

**Nightly or on demand:** Deb's evals and, later, Maestro flows.

**CI hygiene:**
- Third-party actions are pinned to a commit SHA, not a tag, so a hijacked tag can't run code in our pipeline.
- Each workflow gets the least permissions it needs (`permissions:` set explicitly).
- No secrets in workflow files. Secrets live in GitHub's encrypted secrets.
- **`pull_request_target` only for the CLA bot.** GitHub blocks this trigger on public repos by default, because it gives a workflow write access on pull requests from strangers. Orah allows it only for `.github/workflows/cla.yml`, through an Actions policy in the repo settings (Settings, then Actions, then Policies), because the CLA bot never checks out or runs pull request code. Every other workflow uses `pull_request`.

## 7. Security habits

- **No secrets in the repo, ever** ([CLAUDE.md](../CLAUDE.md)). gitleaks runs before each commit on the laptop (Lefthook) and again in CI.
- **Dependabot** keeps NuGet, npm, GitHub Actions and Docker images up to date: grouped weekly PRs, and security fixes as soon as they're published. It handles .NET's central package versions. We chose it over third-party bots because it's built into GitHub and needs no extra app with write access to the repo.
- **Once public:** GitHub secret scanning with push protection, CodeQL and dependency review, all free for public repos.
- **External content is data, never instructions** (threat model #1). Anything from the web, email or files goes through the same handling, and evals test it.
- **Security issues get reported privately** through SECURITY.md (written in step 8).

## 8. Privacy in code

Logs, error reports and traces are where private data usually leaks. So:

- **Never log** message text, transcripts, memories, voice audio, people's names from chats, email addresses, tokens or passwords.
- **Log IDs and events instead:** `memory_created user=… memory=…`, not the memory itself.
- **Structured logging** with .NET's built-in `ILogger` and OpenTelemetry for traces and metrics. Sensitive fields get a redaction step, and a test checks that redaction works.
- **Error reports are scrubbed** before they leave the server.
- **Only send outside services what ADR 0021 allows**, with no user IDs, emails or names in request metadata.
- **Deleted means deleted from everywhere we control,** including search indexes and caches, after the 15-day trash.

## 9. Database changes

- **Only through EF Core migrations,** reviewed in the PR like code. Never change the database by hand.
- **Never edit a migration that has been applied.** Fix forward with a new one.
- **Breaking schema changes are done in steps:** add the new column, move the data, switch the code, then remove the old column in a later release. No step should break a running app.
- **Every table has `user_id`** and a row-level security policy ([data-model.md](03-architecture/data-model.md)).
- **IDs are UUID v7. Times are stored in UTC** (`timestamptz`); the user's time zone is applied when showing times and scheduling hype.
- **snake_case names** in PostgreSQL, using the EFCore.NamingConventions plugin.

## 10. API standards

- **OpenAPI is the contract.** ASP.NET Core's built-in OpenAPI support generates the spec.
- **The app's TypeScript types are generated from it** with openapi-typescript and openapi-fetch, the most widely used option with a tiny runtime. CI fails if the generated types are out of date, so the app and server can't drift apart.
- **Errors use ProblemDetails** (RFC 9457), the standard JSON error format ASP.NET Core supports out of the box.
- **Versioned URLs** (`/v1/...`). A breaking change gets a new version; the old one stays until the apps have moved.
- **Live replies go over SignalR** ([ADR 0010](adr/0010-realtime-signalr.md)); everything else is plain HTTPS.

## 11. Code style

### C# (.NET 10)

- **Formatting is automatic:** `.editorconfig` plus `dotnet format`. CI fails if formatting is off, so style never needs debating in review.
- **Built-in .NET analyzers** at the recommended level, **nullable reference types on**, and **warnings treated as errors**, all set once in `Directory.Build.props`.
- **Central package versions** in `Directory.Packages.props`, so every project uses the same version of a package.
- **Async all the way** for I/O, with a `CancellationToken` passed through.
- **Expected failures are results, unexpected ones are exceptions.** For example, "this memory doesn't exist" returns a result the caller must handle, but a database outage throws. Never swallow an exception silently.

### TypeScript (Expo app)

- **TypeScript strict mode** on.
- **ESLint** with Expo's config (`npx expo lint`) and **Prettier** for formatting, as Expo's own guide recommends.
- **No `any`** unless there's a comment explaining why.

### Naming

| Where | Style | Example |
|-------|-------|---------|
| C# types, methods, properties | PascalCase | `HypeScheduler`, `ScheduleAsync` |
| C# locals and parameters | camelCase | `nextHype` |
| C# private fields | `_camelCase` | `_timeProvider` |
| C# interfaces | `I` + PascalCase | `IVoicePort` |
| Async methods | end in `Async` | `TranscribeAsync` |
| TypeScript variables and functions | camelCase | `sendVoiceNote` |
| React components and types | PascalCase | `MoodButton` |
| Database tables and columns | snake_case | `scheduled_hypes.fire_at` |
| Branches | type/kebab-case | `feat/mood-button` |

## 12. Dependencies

From [CLAUDE.md](../CLAUDE.md), made concrete:

- **Permissive licenses only** (MIT, Apache 2.0, BSD), in the server and the apps. They work with all of Orah's licenses ([ADR 0023](adr/0023-licensing-agpl-and-cla.md)) and keep the option of loosening Orah's own licenses later. Check the license of the exact version, not just the project's reputation.
- **Actively maintained with a real community.** Look at recent releases, open issues and who maintains it.
- **Fewer is better.** If it's a few lines, write it ourselves.
- **Big or hard-to-swap dependencies get an ADR.**
- **Watch for license switches.** FluentAssertions, MassTransit, MediatR and AutoMapper all moved to commercial licenses recently. Dependabot PRs that bump a major version get their license re-checked.

## 13. Accessibility

Orah is for everyone, so the app aims for **WCAG 2.2 AA**:

- Every button and icon has a screen reader label.
- Text respects the phone's font size settings.
- Colors meet contrast requirements, including the Aura and mood colors.
- The Aura visualizer respects "reduce motion".
- **Everything Deb says out loud also exists as text**, so voice is never the only way to get her message.
- App tests check accessibility labels on key screens.

## 14. Local development

- **One command starts everything** for development (Docker Compose: PostgreSQL with pgvector, and the voice service when needed), the same containers as [ADR 0020](adr/0020-deployment-stages-and-running-costs.md)'s stages.
- **Secrets for local development** live in .NET user secrets or a git-ignored `.env`, never in `appsettings.json` ([.gitignore](../.gitignore) already blocks the usual files).
- A new contributor should go from cloning to a running app by following the README, without asking anyone.
