# 01. Users and Scope

> Status: Draft v0.1 · Last updated: 2026-12-12 · Owner: Deborah

## Who runs Orah

**Self-hosted now, plus a hosted version later** (an open core model). See [ADR 0002](adr/0002-self-hosted-now-hosted-later.md).

We don't build the hosted version yet, but we design so it's possible without a rewrite:

- Every piece of data belongs to a user, even while there's only one.
- Login goes through an adapter: simple local auth for self-hosted, proper accounts for hosted later.
- Each user's connected accounts (Google, Spotify) are encrypted separately.
- One codebase, two deployment modes.

## Personas

### 1. Deborah (the first user)
Developer in Vancouver. Wants a hype friend in her pocket and on her laptop: gets her moving for the gym, plays the right playlist, remembers what matters, keeps her day on track, and checks on her. Will use Orah every day, so she'll feel every rough edge first.

### 2. The self-hoster
A developer who runs their own Orah on a VPS or home server. Cares about privacy and control. Might build an adapter (a new music service, a new chat channel) and send it back as a contribution.

### 3. The everyday user (hosted, later)
Not technical. Downloads Orah from the App Store or Play Store, signs up, and Deb is just there. Expects it to work, be fun and be safe.

## Platforms

**iPhone, iPad, Android and web from day one.** No one gets left out. (Lesson learned from Bonjourney, which is iPhone only.) Mac and Windows apps come later.

## Release plan

Order and rough timing are in the [roadmap](05-roadmap.md).

### v0.1: "Deb in your pocket" (🔒 frozen 2026-12-10: new ideas go to v0.2 or later)
- The Orah app on iPhone, Android and web, with sign-in
- **The Aura home screen** ([ADR 0014](adr/0014-aura-home-screen.md)): Deb is a living aura, not a menu. It breathes when idle, moves with her voice when she speaks (a voice visualizer), and takes on your mood's color. Hold it to talk; swipe up for the chat.
- **Mood button:** tell Deb how you feel before you say a word, and she adjusts (gentle when you're sad, lets you vent when you're upset, matches you when you're hyped). Moods for v0.1: Hyped, Good, Tired, Sad, Upset, Stressed. Your mood is a starting point: as you talk, Deb notices when you seem better or worse and asks before changing it ("You sound lighter. Feeling better?"). Her tone climbs slowly toward hype and drops back to gentle fast. Your mood resets the next day and no mood history is kept by default.
- **A chat like WhatsApp:** type, or hold the mic and send a voice note. Deb replies with a voice note in her own voice, with the words written underneath.
- **One continuous chat with Deb, forever** ([ADR 0012](adr/0012-one-continuous-chat.md)), with day dividers, search, and app lock (Face ID or fingerprint)
- **Deb flows with the conversation:** she's curious, asks follow-ups one at a time, and remembers your people ("Did Chanel bring the new bag to the party?")
- **Web search:** Deb can look things up to react and answer ("Wait, the Classic Flap?! Was it pricey?")
- Deb remembers you, and "What Deb knows about me" lets you view, edit or delete any memory
- **Hype notifications in Deb's voice:** Deb reads your Google Calendar and, before events that need energy, a notification pops up and she *speaks* it, even with the phone locked ("Gym in 30, let's get built 💪")
- **You teach her what to hype:** "Hype me for gym, skip work meetings." Plus **routines** you set by telling her ("Hype me for breakfast at 9 every day")

#### v0.1 build order
So Deb comes alive early, and if time gets tight the last items move to v0.2 instead of everything slipping:

1. **"Deb says hi":** sign-in, the chat, Deb replies in text
2. Voice notes both ways
3. Memory + memory chips
4. The Aura + mood button
5. Calendar + spoken hype notifications
6. Routines + teaching Deb what to hype
7. Web search
8. Polish: app lock, search, day dividers (app lock must ship before anyone else uses Orah)

### v0.2: "Deb gets your vibe"
- Spotify: Deb knows your playlists and plays from the one you want
- Safety check-ins
- Personality modes: Hype, Chill, Focus (Focus is how Deb helps with tasks, in the same chat)
- Starred messages
- Deb learns from your reactions what you need hype for, without being told
- **"How was your day?"** after work or school, with mood buttons right on the lock screen notification
- Optional, opt-in mood journal

### v0.3: "Deb has your back"
- Reading email (with all the protections in the threat model)
- Live two-way voice conversation, including a "Call Deb" button and "Deb is calling" for check-ins
- Voice ID: only enrolled voices can call your Deb, and you can add trusted people

### Later (2-year direction, not a fixed schedule)
- Mac and Windows apps
- "Hey Deb" wake word
- Apple Watch and Wear OS
- Skills and plugins ecosystem (for example, an optional job hunt skill)
- Optional extra channels such as WhatsApp
- The hosted version for everyday users
- One day: a physical device

## Explicitly out of scope for v0.1

Spotify, check-ins, personality modes, learning hype preferences on her own, email, live voice, voice ID, desktop apps, plugins, the hosted service, billing, and anything involving money.

## Open questions

- ~~Which voice service for Deb's voice?~~ Decided: [ADR 0016](adr/0016-voice-services.md) and [ADR 0021](adr/0021-privacy-architecture.md).
- ~~Which AI model provider(s) to support first?~~ Decided: [ADR 0015](adr/0015-ai-models.md) and [ADR 0021](adr/0021-privacy-architecture.md).
- Onboarding: Deb "interviews" you on first launch to learn about you. What does she ask?
- **Deb personality guide** ([first draft](06-personality-guide.md)): her energy, how she reacts and asks follow-ups, what she'd never say. Includes:
  - *Deb hypes the habit, never the body.* No comments on weight or what you eat.
  - *How she responds to each mood* (gentle when sad, lets you vent when upset but stays honest, short and low-key when tired).
  - *How she follows your mood during a chat:* the signs she looks for, when and how she checks in, the steps from gentle to hype, and how she celebrates when you feel better.
  - *Real care when it's serious:* if someone is in real crisis, Deb responds warmly and points them to real help.
- **Aura design** (to design with the app screens): the real shape, motion and mood colors. The concept is locked, the placeholder circle is not. Starting colors: Hyped warm gold, Good bright, Tired soft gray, Sad soft blue, Upset soft coral-pink, Stressed lavender.
- **Deb's modes vs your mood:** Deb's modes (Hype, Chill, Focus) are how *she* shows up; your mood is how *you* feel. Your mood picks a sensible default for her mode. To refine in the personality guide.
