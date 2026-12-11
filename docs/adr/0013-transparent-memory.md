# ADR 0013: Transparent memory

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Deb's memory is what makes her feel like a friend. It's also the most personal data Orah holds. An assistant that quietly builds a profile of you, or that brings up something you only mentioned in passing, breaks trust fast. Memory is also a target for prompt injection: if outside content could create memories, hidden instructions could persist.

## Decision

1. **Memory chips:** whenever Deb saves or updates a memory, a visible note appears in the chat with a one-tap undo.
2. **Sensitive topics only on request:** health, money, relationship drama and similar topics are saved only when the user says "remember this" or agrees when Deb asks.
3. **Only from the user's own messages:** never from web pages, emails, invites or other outside content.
4. **Only what was said:** no inferred or guessed memories.
5. **History on update:** updated memories keep their previous version.
6. **Sensitive memories are never raised unprompted.**
7. **Fully visible and editable** in "What Deb knows about me", which is hidden inside Settings and requires Face ID, fingerprint or passcode again every time it's opened.

## Consequences

- Good: users always know what Deb remembers, which matches the "trust first" principle.
- Good: closes a prompt injection path into long-term memory.
- Cost: chips add a little visual noise to the chat. They should be small and subtle.
- Cost: classifying "sensitive" topics needs care and testing (part of the agent evals).

## Alternatives considered

- **Silent memory** (like many assistants): smoother, but users can't see or trust what's stored.
- **Ask before saving anything:** maximally safe, but Deb would constantly interrupt the conversation.
