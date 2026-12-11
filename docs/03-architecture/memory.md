# 03. How Deb's Memory Works

> Status: Draft v0.1 · Last updated: 2026-12-10 · Owner: Deborah
>
> Memory is what makes Deb feel like a friend instead of a goldfish. It is also the most sensitive thing Orah stores, so it is designed to be **transparent**: nothing is remembered behind your back ([ADR 0013](../adr/0013-transparent-memory.md)).

## What Deb remembers

| Kind | Example | Where it lives |
|------|---------|----------------|
| **About you** | "Goes to the gym 3 times a week", "loves Afro playlists" | `MEMORIES` (kind: about_you) |
| **Your people** | "Chanel, friend" and things about her | `PEOPLE` + `MEMORIES` (kind: person) |
| **Moments** | "Chanel bought a Classic Flap (Dec 10)", "party on Friday" | `MEMORIES` (kind: moment, with `happened_at`) |
| **Hype preferences** | "Hype me for gym, skip work meetings", "breakfast at 9" | `HYPE_RULES` and `ROUTINES` |
| **Chat summaries** | "Dec 10: talked about Chanel's new bag and leg day" | `CHAT_SUMMARIES` |

## How Deb decides what to save

After each exchange, the **Worker** runs a memory step in the background (so it never slows down Deb's reply). It looks at what you just said, plus related memories, and decides one of three things:

- **Add** a new memory
- **Update** an existing one ("Chanel moved to Toronto"). The old version is kept in history and marked as replaced, so nothing silently disappears.
- **Nothing**, for throwaway chat

### The rules
1. **Only what you said.** Deb never saves guesses or assumptions about you.
2. **Only from your own messages.** Memories are never created from web pages, emails, calendar invites or any other outside content. This blocks hidden instructions from sneaking into Deb's memory (threat model #1).
3. **Sensitive things only when asked.** Health, money, relationship drama and similar topics are saved only when you say "remember this", or when Deb asks "Want me to remember that?" and you say yes. Some things are told in the moment, not to be brought up later.
4. **Memory chips.** Every time Deb saves or updates something, a small note appears in the chat: "📝 Deb noted: Chanel bought a Classic Flap", with an **undo** button. Undo is one tap, because it reverses something Deb did seconds ago, and the memory still goes to the trash for 15 days.

## How Deb uses memory when she replies

For every message, the Agent builds Deb's context from:

1. **Core facts about you** (always included, kept short): your name, time zone, and a few key things
2. **Anyone you mention by name**, with what Deb knows about them
3. **The memories closest in meaning** to what you're talking about, found with pgvector, with a boost for recent ones
4. **Recent messages** from the chat, plus **chat summaries** when you ask about the past

There's a cap on how much memory goes in, so replies stay fast and focused.

**Sensitive memories are never brought up unprompted.** Deb uses them only when you raise the topic yourself.

## Chat summaries

Each night, the Worker writes a short summary of the day's chat and saves it with an embedding. That's how "What did we talk about last week?" works without rereading thousands of messages. Weekly and monthly roll-ups can come later.

## Forgetting

- "Deb, forget that" works like any delete: two confirmations, then the memory goes to the trash for 15 days.
- Undoing a memory chip is one tap (see rule 4).

## "What Deb knows about me"

**Hidden inside Settings, and it asks for Face ID, fingerprint or your passcode again every time you open it,** even if the app is already unlocked. Someone holding your unlocked phone still can't read what Deb knows about you.

Inside, it's grouped into **About you**, **Your people**, **Moments** and **Hype preferences**. You can view, edit or delete anything. Sensitive memories are marked so you can see which ones they are.

## Later

- **Follow-ups on moments** (v0.2 or later): "How was the party?" the day after. Light touch, never nagging.
- **Learning hype preferences from your reactions** (v0.2).
- Weekly and monthly summary roll-ups.
