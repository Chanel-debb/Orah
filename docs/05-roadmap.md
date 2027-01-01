# 05. Roadmap

> Status: Draft · Last updated: 2026-12-31 · Owner: Deborah

Where Orah is going, in order. **Orah moves by milestones, not dates.** When one milestone is done and Deborah is ready, the next one starts, whether that's in December or months later. There are no deadlines.

What's *in* each release is set in [01-users-and-scope.md](01-users-and-scope.md). This doc is about the order, the size of each step, and what "done" means.

## How we plan

- **Milestones, not dates.** Work happens when Deborah has the time and energy, usually around 24 hours a week (4 hours a day, 6 days a week), sometimes more, sometimes less. Rest when needed.
- **Each milestone has a rough size in weeks of work.** It's there to spot when something is much harder than expected, not to set a deadline.
- **v0.1 scope is frozen** (since 2026-12-10). New ideas go to v0.2 or later.
- **If a milestone takes much longer than its size,** re-plan. The later v0.1 items (web search, then routines) can move to v0.2, as the build order already allows.
- **Running costs** grow in stages ([ADR 0020](adr/0020-deployment-stages-and-running-costs.md)). Deb only needs to run 24/7 on AWS from milestone 5.

## The big picture

```mermaid
flowchart LR
    P0[Phase 0<br/>plans and decisions] --> F[Foundations<br/>and First Deb]
    F --> V1[v0.1<br/>Deb in your pocket]
    V1 --> V2[v0.2<br/>Deb gets your vibe]
    V2 --> V3[v0.3<br/>Deb has your back]
    V3 --> HB[Hosted beta<br/>once the privacy gate is met]
    HB --> L[Later<br/>desktop, wake word, watch,<br/>plugins, Deb at home]
```

## Phase 0: plans and decisions

| Step | Status |
|------|--------|
| 1 to 6: vision, scope, threat model, architecture, ADRs, engineering standards | ✅ |
| 7: this roadmap | ✅ |
| 8: open source readiness (license, CONTRIBUTING, SECURITY, code of conduct), then make the repo public | ✅ |

The repo is public, so the free GitHub protections from [04-engineering-standards.md](04-engineering-standards.md) are on: a ruleset on `main`, secret scanning with push protection, Dependabot alerts and private vulnerability reporting. CodeQL comes with the rest of the skeleton (step 9 below).

## Foundations and First Deb

**Reordered on 2026-12-31.** The goal is a Deb you can talk to as early as possible, so using her decides what comes next. Everything not needed for that waits.

| # | Step | Status |
|---|------|--------|
| 1 | Spec Kit, and [Deb's personality guide](06-personality-guide.md), first draft | ✅ |
| 2 | Skeleton PRs 1 and 2: the .NET solution, architecture rules, CI, the database | ✅ |
| 3 | Skeleton PR 3: the API and Worker, with the health check | Now |
| 4 | Skeleton PR 4: the app on iPhone, Android and web, connected to the API | |
| 5 | Secret scanning in CI (from skeleton PR 6), before any API key exists | |
| 6 | **First Deb:** you type, she answers in her personality | |
| 7 | **Prototype 1, voice reply speed:** on-device transcription, Claude on Bedrock and Deb's ElevenLabs voice, in about 3 seconds | |
| 8 | **Prototype 2, Deb speaking on a locked phone:** a push notification plays a short clip in her voice on iPhone and Android ([ADR 0011](adr/0011-deb-voice-in-notifications.md)) | |
| 9 | The rest of the skeleton: native builds in CI (PR 5), the other checks (PR 6), Dependabot, local checks and image builds (PR 7), fresh-machine tests (PR 8) | |

**First Deb** is the smallest real Deb: text only, for Deborah only, running on her own laptop. No sign-in, voice or long-term memory yet, and never open to the internet. Before any real conversation, a test call confirms zero retention for Claude on Amazon Bedrock ([ADR 0021](adr/0021-privacy-architecture.md)). It's the first slice of milestone 1, not throwaway code.

**Buy the domain** before sign-in gets built, because passkeys need it ([ADR 0017](adr/0017-sign-in.md)).

**Done when** Deborah has chatted with First Deb for a week, both prototypes have answers, and CI is green. If a prototype fails, the related ADR gets revisited. Then comes a look back: what did she miss most? That decides the order of the milestones below, and what moves to v0.2.

## v0.1 "Deb in your pocket"

The starting order comes from [01-users-and-scope.md](01-users-and-scope.md). The look back after First Deb can change it.

| # | Milestone | Rough size | What the demo shows |
|---|-----------|------------|---------------------|
| 1 | **"Deb says hi":** sign-in (email codes, then passkeys), the one continuous chat, Deb replies in text as she types, Claude on Bedrock, every message stored with row-level security | 5 to 7 weeks | Sign in on a phone, say hi, Deb answers |
| 2 | **Voice notes both ways:** hold to record, on-device transcription, Deb replies with a voice note in her designed voice with the words underneath, and her tone matches the moment. Deb's voice gets designed in this milestone. | 3 to 5 weeks | Send a voice note, hear Deb answer |
| 3 | **Memory and memory chips:** Deb remembers from your own words, chips with one-tap undo, "What Deb knows" behind re-authentication, the 15-day trash, the locked memory vault | 3 to 5 weeks | Tell Deb about a friend, see the chip, ask about them days later |
| 4 | **The Aura and the mood button:** the real Aura design, the voice visualizer, the six moods, and the hard rule (no hype when you're Upset, Sad or Stressed) | 2 to 4 weeks | Tap Sad, and Deb and the Aura both change |
| 5 | **Calendar and spoken hype:** Google Calendar, scheduling ([ADR 0018](adr/0018-scheduling-and-background-work.md)), choosing what to hype, encrypted push, Deb speaking on a locked phone. **Deb goes live 24/7 on AWS** (stage 1). Web gets regular browser notifications. | 4 to 6 weeks | Phone locked on the table, Deb says "Gym in 30!" |
| 6 | **Routines and teaching Deb:** "Hype me for gym, skip work meetings," "Hype me for breakfast at 9 every day" | 2 to 3 weeks | Set a routine by talking, and it fires |
| 7 | **Web search** with minimal queries ([ADR 0019](adr/0019-web-search.md)) | 1 to 2 weeks | Mention the Classic Flap, and Deb reacts with real info |
| 8 | **Polish:** app lock, chat search, day dividers, the "Who hears what" privacy screen, an accessibility pass, a self-hosting guide, TestFlight and Play Store internal testing | 3 to 4 weeks | The app as a whole, ready for daily use |

**v0.1 is done when:**
- all eight milestones are merged,
- **Deborah has used Deb every day for 2 weeks with no serious bug,**
- Deb's evals pass (tone, the mood rule, memory rules, safety, never touching money), and
- app lock and the privacy screen are live.

## Rules for every milestone

- **Starts with a spec** in Spec Kit, and its tasks become GitHub issues on a project board.
- **Ends with a short demo video and a dev log post**, so the portfolio grows as Orah does.
- **Ends with a quick look back:** what took longer than expected, and do the next sizes need adjusting?
- **The next milestone starts when Deborah is ready.** Not before, and with no deadline pushing it.

## After v0.1 (direction, not promises)

| Release | Main pieces |
|---------|-------------|
| **v0.2 "Deb gets your vibe"** | Spotify, safety check-ins, Hype, Chill and Focus modes, starred messages, Deb learning from your reactions, "How was your day?" with mood buttons on the lock screen, the opt-in mood journal |
| **v0.3 "Deb has your back"** | Reading email, live two-way voice with "Call Deb" and "Deb is calling," voice ID. Live voice is the hardest piece. |
| **Toward the hosted version** | Private mode and voice test round 2 ([ADR 0016](adr/0016-voice-services.md)), zero retention with every provider, Sign in with Apple and Google, onboarding where Deb gets to know you, stage 2 hosting, App Store and Play Store listings, and the **Privacy Policy and Terms of Use** (see below) |
| **Hosted beta** | A small invite list, **only once [ADR 0021](adr/0021-privacy-architecture.md)'s gate is met and the Privacy Policy and Terms of Use are published** |
| **Later** | Mac and Windows apps, the "Hey Deb" wake word, Apple Watch and Wear OS, plugins, extra channels such as WhatsApp, and one day Deb at home on her own device |

### How Deb gets better at reading your mood

Deb starts careful and earns more freedom as she proves she reads you right:

1. **v0.1, check-ins first.** Deb follows your words and asks before changing your mood or going to hype.
2. **Hosted beta, measure it.** A quick "that felt off" button, and, if you opt in, a count of how check-ins get answered (yes or no only, never what was said).
3. **Shifting without asking.** Once Deb's read is right most of the time (for example, 9 check-ins in 10 answered "yes"), she can lift her tone, tell a little joke or hype you without asking first. She still drops back to gentle fast. This needs a constitution amendment.
4. **Later, your voice tone.** With live voice (v0.3 or later), Deb could also hear how you sound. The plan is on your phone only, opt-in, never sent to an outside service.

**Each Deb grows with its person.** Your Deb learns your patterns in your own account, where you can see and undo them, so one person's Deb can end up gentler or funnier than another's. Nothing is trained on everyone's conversations. Learning shapes her style, never her values or the hard limits ([ADR 0013](adr/0013-transparent-memory.md), [ADR 0021](adr/0021-privacy-architecture.md)). The details get decided with "Deb learning from your reactions" in v0.2.

### Privacy Policy and Terms of Use

Written before the hosted beta, because they describe the hosted version. Apple and Google require a privacy policy for store listings, and Canada's privacy law (PIPEDA) expects one.

- **Privacy Policy:** what Deb collects and why, who hears what, how long things are kept (including the 15-day trash), and how you see, export or delete your data. It must match [ADR 0021](adr/0021-privacy-architecture.md) and the "Who hears what" screen exactly.
- **Terms of Use:** the rules for using hosted Orah, including that Deb is not an emergency service.
- **Format:** a standard policy structure (purpose, scope, definitions, policy statements, roles, procedures, review date), in plain English.
- **Lawyer review** before publishing, together with the [CLA](../CLA.md) review.

## Risks

| Risk | What we do about it |
|------|---------------------|
| The learning curve (C#, Agent Framework, native iOS and Android pieces) | The first milestone is expected to be the slowest. Sizes get updated after each milestone. |
| Deb can't speak on a locked iPhone the way we planned | Prototype 2 finds out early. Fallback: a regular notification with Deb's words, and her voice plays when you tap it |
| Zero retention for Claude on Bedrock doesn't work as expected | Prototype 1 checks it. Plan B is in [ADR 0021](adr/0021-privacy-architecture.md) |
| Busy school or work stretches | No deadlines, so the work simply pauses and picks up again. A long pause is a reason to re-plan, not to cram. |
| Scope creep | v0.1 is frozen. New ideas get written down for v0.2 or later. |
| Running costs | Stage 1 hosting only starts at milestone 5. The AWS credits cover the first months ([ADR 0020](adr/0020-deployment-stages-and-running-costs.md)). |
