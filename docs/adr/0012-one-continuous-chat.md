# ADR 0012: One continuous chat with Deb

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

AI apps usually let you start many separate chats. Orah's whole idea is that Deb is a friend in your corner, not a tool. With a friend, you have one ongoing chat where you talk about everything.

## Decision

**There is one continuous chat between each user and Deb. No separate threads, ever.** This is a product rule.

Different topics (gossip, the gym, an assignment) all live in the same chat. When you need help with a task, Deb switches into Focus mode in the same chat.

To keep it fast and usable:
- Deb's context comes from recent messages, her memories and summaries of older chat, not the full history.
- Day dividers and search (v0.1), starred messages (v0.2).
- Things Deb makes for you arrive in the chat as cards (later).
- App lock with Face ID or fingerprint (v0.1).

## Consequences

- Good: Deb feels like a person, not software. This is core to Orah's identity.
- Good: simpler data model (no conversations table) and simpler app navigation.
- Cost: we must build summaries and memory well, or a long chat would get slow or lose context.
- Cost: one chat holds a lot of personal information, so app lock and strong privacy matter even more.

## Alternatives considered

- **Multiple chats, like ChatGPT or Claude:** good for work tools, but makes Deb feel like software. Rejected.
