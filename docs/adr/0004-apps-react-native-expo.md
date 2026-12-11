# ADR 0004: Apps in React Native with Expo

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah must be its own app (not a bot inside Telegram or WhatsApp), and **anyone** must be able to use it: iPhone, iPad, Android and web from day one, with Mac and Windows later. The apps need:

- Voice: recording, playback, and later live two-way audio
- Deep phone features: notifications, Siri and Google Assistant shortcuts, widgets, background audio
- A real web app for the future hosted version
- A large pool of possible open source contributors

## Decision

The apps are built with **React Native and Expo**: one codebase for iOS, Android and web. When Deb needs a deep native feature (wake word, Siri, widgets), we write just that piece in Swift or Kotlin as a native module.

This was judged the best fit for Orah on its merits, not only because Deborah already knows React Native. The app side still brings new learning: React Native's new architecture, native modules, and real-time audio.

## Consequences

- Good: one codebase reaches every major platform.
- Good: real native UI components, and native code when needed.
- Good: the web version is real web, which matters for the hosted product.
- Good: voice and real-time audio services have strong JavaScript SDKs.
- Good: JavaScript and TypeScript have the largest developer pool, so more potential contributors.
- Cost: some advanced native features need custom Swift or Kotlin modules.
- Because the apps talk to the brain only through a documented API, the app framework could be replaced later without touching the backend.

## Alternatives considered

- **SwiftUI:** best Apple integration, but Apple only. Rejected: Orah must not leave Android users out.
- **Flutter:** a very close second. Best for highly custom animation and strong on desktop, but weaker on web, has a smaller contributor pool, and Dart transfers less to other jobs. Saved for a future project.
- **Kotlin Multiplatform:** powerful but still young on iOS. Too risky for a solo developer.
- **.NET MAUI:** one language everywhere, but the ecosystem is too thin for a polished, voice-heavy consumer app.
