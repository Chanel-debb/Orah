# 03. Architecture Overview

> Status: Draft v0.1 · Last updated: 2026-12-10 · Owner: Deborah
>
> See also: [data-model.md](data-model.md), [memory.md](memory.md), [code-structure.md](code-structure.md), and the Aura home screen in [ADR 0014](../adr/0014-aura-home-screen.md).

## The big picture

```mermaid
flowchart LR
  App["Orah app<br/>iOS, Android, web<br/>React Native + Expo"]
  subgraph Brain["Orah brain (C# / .NET)"]
    API["API<br/>chat, voice, live replies"]
    Worker["Worker<br/>hype, routines, memory"]
    Gate["Permission gate<br/>+ activity log"]
  end
  DB[("PostgreSQL<br/>+ pgvector")]
  AI["AI model"]
  Voice["Speech services"]
  Cal["Google Calendar"]
  Search["Web search"]
  Push["Push<br/>APNs / FCM"]

  App <--> API
  API --> Gate
  Worker --> Gate
  Gate --> AI
  Gate --> Voice
  Gate --> Cal
  Gate --> Search
  Gate --> Push
  API --> DB
  Worker --> DB
```

Everything outside the brain is a **swappable adapter** ([ADR 0007](../adr/0007-ports-and-adapters.md)). Every action Deb takes goes through the **permission gate** and is written to the **activity log**.

## Modules inside the brain

| Module | Job |
|--------|-----|
| **Identity** | Sign-in and users (behind an auth adapter, see [ADR 0002](../adr/0002-self-hosted-now-hosted-later.md)) |
| **Conversation** | Chat threads and messages, text and voice notes |
| **Agent** | Deb's personality and thinking: builds context, talks to the AI model, uses tools |
| **Memory** | What Deb knows about you and your people; searchable by meaning (pgvector); visible and editable by you |
| **Voice** | Speech to text and text to speech, through adapters |
| **Connectors** | Google Calendar now; Spotify and email later; plus the encrypted per-user token vault |
| **Scheduler** | Hype notifications and routines now; check-ins later |
| **Permission gate** | Checks every tool call against the user's permission levels, and logs it |

## How the app talks to the brain

- **HTTPS** for normal requests and uploading voice notes
- **SignalR** for live replies that stream in as Deb "speaks" ([ADR 0010](../adr/0010-realtime-signalr.md))
- **Push notifications** (Apple's APNs and Google's FCM) for hype moments, with Deb's voice in the notification itself ([ADR 0011](../adr/0011-deb-voice-in-notifications.md))

## Journey 1: you send a voice note, Deb sends one back

1. **You talk (App).** "Chanel bought the Classic Flap today, it's so cute!" The app uploads the recording to the API.
2. **Orah checks it's you (Identity).** No valid sign-in, no entry.
3. **Speech becomes text (Voice + speech service).** Then the audio is deleted.
4. **Message saved (Conversation + PostgreSQL).**
5. **Deb gets ready (Agent + Memory).** Personality mode, recent chat, and relevant memories: "Chanel is your friend."
6. **Deb thinks (AI model).** The model decides to look up the bag and asks for web search.
7. **Permission check (Permission gate).** Web search is Read level: allowed automatically and logged. Results are marked as information, never instructions.
8. **Deb answers (AI model + speech service).** "Wait, the Classic Flap?! That's an icon. Was it pricey?" Turned into Deb's voice.
9. **Voice note arrives (API + App).** Streamed over SignalR, with the words underneath.
10. **Deb remembers (Worker + Memory, in the background).** "Chanel bought a Classic Flap (Dec 10)." This happens after your reply, so it never slows Deb down.

## Journey 2: Deb hypes you up before the gym

1. **Worker** checks your Google Calendar every few minutes (Read level, automatic).
2. It spots "Gym, 5:30". Gym is something you've told Deb you want hype for, so it schedules a hype moment for 5:00.
3. At 5:00, the **Agent** writes a hype line in your mode, using what she knows about you.
4. The **Voice** module turns it into a short clip in Deb's voice (under 30 seconds).
5. **Push** sends the notification, marked time sensitive. On iPhone, a Notification Service Extension saves the clip and sets it as the notification sound, so Deb *speaks* it even with the phone locked. On Android, the app plays the clip as the push arrives. With AirPods in, Apple's Announce Notifications reads it out too.
6. The hype line is also added to your chat with Deb, so you can reply ("ugh, I'm tired") and she keeps the conversation going.

Routines ("hype me for breakfast at 9") work the same way, starting from step 3 at the routine's time.

## Which events get hype

Deb hypes events that need energy (gym, interviews, exams, parties), and **you teach her the rest**: "Hype me for gym, skip work meetings." In v0.2 she also learns from your reactions. What she's learned is always visible in "What Deb knows about me".

## Decisions made in this step

| Decision | Where |
|----------|-------|
| One repository for backend, app and docs | [ADR 0008](../adr/0008-monorepo.md) |
| API and Worker: one codebase, two separately running hosts | [ADR 0009](../adr/0009-api-and-worker-hosts.md) |
| Live replies with SignalR | [ADR 0010](../adr/0010-realtime-signalr.md) |
| Deb's voice in notifications (prototype first) | [ADR 0011](../adr/0011-deb-voice-in-notifications.md) |
| Voice recordings deleted after transcription; memory visible and editable | [Threat model, privacy defaults](../02-threat-model.md#privacy-defaults) |
| Web search in v0.1, at the Read permission level | [Scope](../01-users-and-scope.md) |

## Performance goals

- **Voice reply:** Deb's voice note starts within about **3 seconds** for a normal message, a few seconds more when she searches the web.
- **Hype notifications:** arrive within **1 minute** of their scheduled time.

These are targets we test against, and we'll adjust them once we measure real numbers.
