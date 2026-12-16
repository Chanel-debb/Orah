# ADR 0025: Native app projects are generated, not committed

- **Status:** Accepted
- **Date:** 2026-12-15

## Context

The Orah app is built with Expo ([ADR 0004](0004-apps-react-native-expo.md)). To run on a phone, it needs native iPhone and Android projects: an Xcode project in `ios/` and a Gradle project in `android/`. Orah needs custom native code from early on, starting with Deb's voice in notifications ([ADR 0011](0011-deb-voice-in-notifications.md)), and later the wake word and widgets.

There are two ways to handle those native folders:
1. **Commit them** to the repo and edit them by hand.
2. **Generate them** from the app's config whenever they're needed, with `npx expo prebuild`. Expo calls this Continuous Native Generation. Custom native code then lives somewhere else and gets added during generation.

Expo releases a new SDK about three times a year, and every upgrade changes the native projects. With committed folders, each upgrade means merging Expo's changes into ours by hand, which is the most painful part of keeping a React Native app current.

This decides how every future native piece gets written and built, so it gets an ADR. The research is in [specs/001-project-skeleton/research.md](../../specs/001-project-skeleton/research.md#r4-native-app-projects-generated-not-committed-adr-needed) (R4).

## Decision

**`apps/mobile/ios/` and `apps/mobile/android/` are generated, not committed. They're in `.gitignore`.**

- They're generated from `app.json` (or `app.config.ts`) by `npx expo prebuild`. `npx expo run:ios` and `npx expo run:android` do this automatically.
- **Custom native code** (Swift and Kotlin) lives in `apps/mobile/modules/` as local Expo modules, as [code-structure.md](../03-architecture/code-structure.md) already planned.
- **Changes to the native projects** (permissions, capabilities, notification extensions, build settings) are made with **config plugins**, in `app.json` or `apps/mobile/plugins/`. Nobody edits files inside `ios/` or `android/` by hand, because the next generation would wipe them.
- Development builds are made on the contributor's own computer, and iPhone builds need a Mac (spec 001, Q1). CI generates and builds both apps when the native setup changes (spec 001, FR-020a).

## Consequences

- Good: **SDK upgrades get much easier.** Regenerate instead of hand-merging native projects.
- Good: **every native change is visible and reviewable** in `modules/`, `plugins/` and `app.json`, instead of buried in thousands of generated lines.
- Good: **smaller pull requests,** with no generated native files in reviews.
- Good: **the same setup on every machine.** Nobody's native folder drifts from everyone else's.
- Cost: **some native changes take more work.** A one-line edit in Xcode becomes a small config plugin. For Deb's voice in notifications (an iPhone Notification Service Extension), this is a bit more setup up front.
- Cost: **contributors must learn not to edit `ios/` and `android/`.** The setup guide says so, and those folders aren't in the repo anyway.

## Alternatives considered

- **Commit the native folders:** full, direct control, but every Expo SDK upgrade becomes a large manual merge, and generated files end up in every review.
- **Expo's cloud build service:** generates and builds in the cloud, from any computer. Not chosen: it adds an outside service and an account, which would mean updating [ADR 0021](0021-privacy-architecture.md) (spec 001, Q1). It can come later as an optional path.
