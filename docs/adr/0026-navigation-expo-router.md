# ADR 0026: Screens and navigation with Expo Router

- **Status:** Accepted
- **Date:** 2026-12-15

## Context

Every app needs a way to move between screens: the chat with Deb, "What Deb knows", settings, sign-in, the privacy screen. [code-structure.md](../03-architecture/code-structure.md) left "the exact React Native libraries (navigation, audio, the Aura's canvas)" to be decided later, but already puts screens in `apps/mobile/app/`.

Navigation shapes how every screen is written and linked for years, so it shouldn't be decided quietly inside the skeleton's code. The research is in [specs/001-project-skeleton/research.md](../../specs/001-project-skeleton/research.md#r3-screens-and-navigation-expo-router-adr-needed) (R3).

## Decision

**Orah's app uses Expo Router for screens and navigation.**

- **Each screen is a file** in `apps/mobile/app/`, and its file path is its route. For example, `app/index.tsx` is the home screen and `app/settings/privacy.tsx` is the privacy screen.
- **Shared layout** (headers, tabs, sign-in guards) lives in `_layout.tsx` files.
- **The web app gets real URLs,** so a page can be bookmarked, shared or opened directly.
- **Deep links** (opening a specific screen from a notification or a link) come from the same routes, with no separate setup.
- Expo Router is made by Expo (MIT) and released with each Expo SDK, so its versions always match.

This settles the navigation item in code-structure.md's "decided later" list. Audio and the Aura's canvas are still open.

## Consequences

- Good: **one way to add a screen,** easy to explain to contributors: add a file.
- Good: **real web URLs and deep links for free,** which matters for the hosted web app and for opening the right screen from Deb's notifications.
- Good: **upgrades come with Expo,** tested together with each SDK.
- Cost: **file names are part of the app's structure.** Renaming or moving a screen file changes its route, so it's done deliberately, like any other change to the app's links.
- Cost: **less hand-tuned control** than writing navigation directly, in the rare cases where Expo Router's conventions don't fit. React Navigation's features are still there underneath if needed.

## Alternatives considered

- **React Navigation directly:** very flexible and widely used, but more manual setup, no automatic web URLs or deep links, and Expo Router is built on top of it anyway.
- **No navigation in the skeleton:** possible for one placeholder screen, but then the `app/` folder means nothing, and milestone 1 would have to make this choice under pressure.
