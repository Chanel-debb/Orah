# ADR 0014: The Aura home screen

- **Status:** Accepted (visual design to come)
- **Date:** 2026-12-10

## Context

Most AI apps open to a chat list and a settings menu. That makes them feel like software, and Orah would look like everything else. Orah is pronounced *aura*, and Deb is meant to feel like a presence, a friend, not a tool. Voice is the main way to talk to her.

## Decision

The first thing you see when you open Orah is **the Aura**: Deb's living presence.

- **Alive:** it breathes gently when idle.
- **A voice visualizer:** when Deb speaks, it moves with her voice. When it's moving, you know you're in a conversation with her.
- **Listening:** hold the aura to talk, let go, and Deb answers out loud.
- **Mood color:** it takes on your mood's color (and Deb's mode).
- **One line from Deb** underneath ("Gym in 30. Let's get built.").
- **Swipe up for the chat** (the one continuous chat, [ADR 0012](0012-one-continuous-chat.md)).

The app has three spaces: **Aura (home) → Chat → Settings** ("What Deb knows" is hidden in Settings behind Face ID).

The exact shape, motion and colors are a design task for the app screens. The placeholder circle used in early concepts is not final.

## Consequences

- Good: a visual identity nobody can copy, because it *is* the name.
- Good: voice first, which matches how Deb is meant to be used.
- Good: scales to the future: a glowing dot on a watch, a light on a physical device.
- Cost: real-time audio visualization and smooth animation in React Native need care (likely a GPU-drawn canvas such as Skia). To be decided in the app spec.
- Accessibility: the aura must have a text alternative, respect "reduce motion" settings, and never be the only way to reach the chat.

## Alternatives considered

- **Chat as the home screen** (like most assistants): familiar, but generic.
- **A character or avatar:** more expressive, but harder to make feel right, and it pushes Deb toward a fixed look rather than a presence.
