# ADR 0017: Sign-in with passkeys and email codes

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

Orah holds very personal data, so sign-in must be strong, but it should also feel effortless. Login sits behind an auth adapter ([ADR 0002](0002-self-hosted-now-hosted-later.md)) so self-hosted and hosted modes can differ.

What we found (December 2026):
- **.NET 10** (the long-term support release) has passkey registration and sign-in built into ASP.NET Core Identity. If its web-focused flow doesn't fit a native app plus API, the open-source `fido2-net-lib` is the fallback.
- **React Native** supports passkeys in an Expo dev build (not Expo Go), with Associated Domains on iOS, an `assetlinks.json` file on Android, and a WebAuthn backend. This means **Orah needs its own domain.**
- **Apple guideline 4.8:** an app that offers a third-party login (like Google) must also offer an equivalent privacy-friendly login. Sign in with Apple meets every requirement, and in practice reviewers expect it.

## Decision

### v0.1
- **Passkeys are the main login** (Face ID, fingerprint or device PIN). **No passwords, ever.**
- **Email one-time code** as the backup for a new device or a lost passkey, sent through **Amazon SES**.
- After login, Orah issues **short-lived access tokens and refresh tokens**, stored in the phone's secure storage (Keychain on iOS, Keystore on Android).
- **App lock** with Face ID or fingerprint stays a separate, local layer ([ADR 0012](0012-one-continuous-chat.md)).

### Hosted version (later)
- Add **Sign in with Apple and Sign in with Google** for one-tap signup. Apple is added whenever Google is.

### Self-hosters (later)
- Passkeys are tied to a domain that's built into the app, so the official app can't use passkeys for someone else's server domain. Self-hosters use **email codes**, or a later **"bring your own login provider" option (OIDC)**.

## Consequences

- Good: phishing-proof, passwordless sign-in from day one.
- Good: no password database to leak.
- Good: hands-on AWS practice with SES.
- Cost: needs a domain, HTTPS and the Apple/Android association files before passkeys work. **Action: buy Orah's domain.**
- Cost: passkeys don't work in Expo Go, so development uses dev builds on real devices.

## Alternatives considered

- **Email and password:** familiar, but weaker and means storing password hashes.
- **Google/Apple login only:** fast, but ties identity to big tech accounts, which doesn't suit a privacy-first, self-hostable project. Kept for the hosted version.
- **A hosted identity service (Auth0, Clerk, Cognito):** less work, but adds a third party and cost. Can be revisited for the hosted version.
