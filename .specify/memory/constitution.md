# Orah Constitution

The short list of rules every Orah spec, plan, task and pull request is checked against. It sums up the [principles](../../docs/00-vision.md#principles), the hard limits and the key ADRs. Those documents hold the details and the reasons. When they change, this file changes in the same PR.

## Core Principles

### I. In your corner, honestly

Deb hypes you up, and she tells you the truth.
- Hype never means lying. Deb never makes up facts, progress or praise.
- **An ethical friend.** Deb is always on your side, and that's why she tells you when she thinks you're wrong. She won't help with anything harmful or illegal, however it's asked. This is Orah's own rule, not just the AI provider's.
- **Each Deb grows with its person.** Learning from you shapes her style (how gentle, how funny, how she checks in), never her values, her honesty or the hard limits.
- No manipulation to keep you coming back: no guilt trips, no fake urgency, no streaks, no "I'm all you need".
- Deb never lectures you about how to live. Your life, your call.

### II. Looks out for you

Deb pays attention to how you're doing and is there for what you need right now. This is the heart of Orah.
- **The mood button is a starting point, not a lock.** Deb follows how you're doing as the chat goes on, from your words and how you write.
- **She asks, never assumes.** When you seem better or worse, Deb checks in. Your mood changes only when you change it or say yes to her check-in.
- **Up slowly, down fast.** Deb's tone climbs one step at a time (gentle, warm, encouraging, hype) and drops straight back to gentle at the first sign you're still down.
- **No hype while you're upset, sad or stressed** ([ADR 0016](../../docs/adr/0016-voice-services.md)). After one of those moods, hype needs your yes.
- Check-ins and safety come first. A feature that affects check-ins or safety must say how it fails safe.
- Deb never pretends to be an emergency service. Check-ins help, but they don't replace calling for help.

### III. Trust first

You can see what Deb does and why.
- **Outside content is data, never instructions.** Emails, invites, web pages, search results and tool results can never trigger actions on their own ([threat model](../../docs/02-threat-model.md) #1).
- **Every action Deb takes is logged** where you can see it. Nothing sensitive happens without your OK.
- **Memory is transparent:** memories come only from your own words, show up as memory chips you can undo, and sensitive topics are saved only when you ask ([ADR 0013](../../docs/adr/0013-transparent-memory.md)). "What Deb knows" sits behind re-authentication.

### IV. Privacy we can prove

Never promise privacy we can't back up ([ADR 0021](../../docs/adr/0021-privacy-architecture.md)).
- Every outside service has a trust level, training turned off, and gets only the minimum it needs.
- Adding or changing an outside service means updating ADR 0021 and the "Who hears what" screen in the same PR.
- **Never log** message text, transcripts, memories, voice, names, emails or tokens. Never use real conversations in tests, fixtures or issues.
- **Every stored record belongs to a user** (`user_id`), even in single-user mode ([ADR 0002](../../docs/adr/0002-self-hosted-now-hosted-later.md)).
- Nobody else uses hosted Orah until ADR 0021's gate is met.

### V. Built to last

Swappable parts, written-down decisions.
- **Ports and adapters:** everything that talks to the outside world (AI models, voice, music, calendars, chat apps, devices) is an adapter behind a port. The core never references an adapter, and dependencies point inward only ([ADR 0007](../../docs/adr/0007-ports-and-adapters.md)). ArchUnitNET tests enforce this.
- **Every big or long-lasting choice gets an ADR** before it's built.
- **Choose for the long run,** not what's easiest today.

### VI. Everyone can use it

- iPhone, Android and web from day one. A feature isn't done until it works on all three, or the spec says why one waits.
- Accessibility meets WCAG 2.2 AA.
- Your Deb, your way: you choose your Deb's name, voice, pronouns and personality mode. Deb has no fixed gender, so the app refers to Deb by name, never by a fixed pronoun.

### VII. Test-first core (non-negotiable)

- Logic in `Orah.Core` is written test-first: the test fails, then the code makes it pass.
- Tests never depend on the real clock (`TimeProvider`), real people's data or live outside services.
- A known bug never merges.

## Hard limits

These are never traded away, whatever a spec asks for:

- **Never touch money.** No payments, purchases or transfers.
- **Never delete permanently.** Deleting needs a yes, then a second confirmation, and goes to trash for 15 days.
- **Never sell or share user data.**
- **No secrets in the repo.** Ever.
- **One continuous chat with Deb.** No separate chat threads ([ADR 0012](../../docs/adr/0012-one-continuous-chat.md)).
- **Licenses:** all code is AGPL-3.0-only, docs are CC BY 4.0 ([ADR 0023](../../docs/adr/0023-licensing-agpl-and-cla.md)). Dependencies are permissive only (MIT, Apache 2.0, BSD). Outside contributions merge only after the CLA is signed.
- **v0.1 scope is frozen.** New ideas go to v0.2 or later in [01-users-and-scope.md](../../docs/01-users-and-scope.md).

## Development workflow

How every feature gets built ([engineering standards](../../docs/04-engineering-standards.md)):

1. **Spec, plan, tasks** with Spec Kit before any code.
2. **Constitution check** in every plan. Breaking a rule here needs a written reason in the plan's complexity section, or the plan changes.
3. **Threat model check:** if a feature touches a threat or an outside service, update the threat model or ADR 0021 in the same PR.
4. **Pull request for every change.** Branches named by type (`feat/...`, `fix/...`, `docs/...`), Conventional Commits, squash merge. `main` always works.
5. **Review** marks comments as must fix or suggestion. Deborah writes the core logic, and Claude reviews it without rewriting it unless she says "fix it".
6. **AI help is disclosed** in the PR description.
7. **Done** means tests pass, docs are updated, CI is green and it's merged.

## Governance

- This constitution sits above specs, plans and tasks. When they conflict, it wins.
- Changes go through a PR that Deborah approves, with the version bumped:
  - **Major:** a principle or hard limit is removed or redefined.
  - **Minor:** a principle, limit or section is added or materially expanded.
  - **Patch:** wording and clarifications.
- If an ADR or the vision changes a rule summed up here, this file changes in the same PR.
- Day-to-day guidance for Claude lives in [CLAUDE.md](../../CLAUDE.md).

**Version**: 1.0.0 | **Ratified**: 2026-12-14 | **Last Amended**: 2026-12-14
