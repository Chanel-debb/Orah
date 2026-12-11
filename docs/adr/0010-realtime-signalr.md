# ADR 0010: Live replies with SignalR

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Deb should feel fast. Instead of waiting for her whole reply, the app should receive it as it's generated, so her voice note can start playing quickly. That needs a live connection between the app and the brain.

## Decision

Use **ASP.NET Core SignalR** for live, streaming communication between the brain and the apps. Normal requests and voice note uploads stay on plain HTTPS.

## Consequences

- Good: built into ASP.NET Core, with an official JavaScript client that works in React Native and on the web.
- Good: handles reconnection and falls back automatically when WebSockets aren't available.
- Good: the same connection can later carry live voice and "Deb is typing" signals.
- Cost: long-lived connections need care when scaling to many users (a backplane, for example Redis or a managed SignalR service). Not needed for v0.1.

## Alternatives considered

- **Raw WebSockets:** more control, but we'd rebuild reconnection and fallback ourselves.
- **Server-Sent Events:** simpler, but one-way only, which won't suit live voice later.
