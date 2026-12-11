# ADR 0011: Deb's voice in notifications

- **Status:** Accepted, pending a prototype
- **Date:** 2026-12-10

## Context

Hype moments should feel like a friend talking to you: when the notification arrives, even on a locked phone, you *hear* Deb say it. You shouldn't have to open the app to hear her.

## Decision

1. **iPhone:** a native **Notification Service Extension** (Swift) runs when the push arrives, downloads the short clip of Deb's voice, saves it to the `Library/Sounds` folder of the app's shared group container, and sets it as the notification's sound. (Apple doesn't allow an extension to play audio directly; setting the notification sound is the supported route.)
2. **Android:** a high-priority push lets the app play the clip as the notification arrives (native Kotlin piece if needed), within Android's background rules.
3. **Hype notifications are marked time sensitive,** so Apple's Announce Notifications can also read them out when AirPods are in.
4. Clips are **under 30 seconds** (Apple's limit for notification sounds).
5. **Build a small prototype first,** on a real locked iPhone and a real Android phone, before building the full feature. Some developers report custom sounds misbehaving on locked iPhones.

## Consequences

- Good: Deb actually speaks to you, which is the magic of the hype feature.
- Good: AirPods users get announcements almost for free.
- Cost: native code (Swift and Kotlin) inside the Expo app, through a config plugin or custom native target.
- Limit: silent mode and Focus modes mute notification sounds. That's Apple's and Google's rule, and it respects the user ("your life, your call").
- Risk: platform behavior may change between OS versions. If the prototype fails, the fallback is a standard notification plus Announce Notifications, and the voice clip plays when the notification is tapped.

## Alternatives considered

- **Voice note in the chat only:** simpler, but you'd have to open the app. Rejected as the main experience.
- **"Deb is calling" (a real call UI):** great for check-ins with live voice later (v0.3), but Apple requires call notifications to be real calls, so it's not right for one-way hype lines.
