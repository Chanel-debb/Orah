# 03. Data Model (v0.1)

> Status: Draft v0.1 · Last updated: 2026-12-10 · Owner: Deborah
>
> Covers what Orah stores for v0.1 and the rules every table follows. How Deb's memory works in detail is designed next, in `memory.md`.

## The diagram

```mermaid
erDiagram
  USERS ||--|| DEB_SETTINGS : has
  USERS ||--o{ DEVICES : uses
  USERS ||--o{ MESSAGES : chats
  USERS ||--o{ CHAT_SUMMARIES : remembers
  USERS ||--o{ PEOPLE : knows
  USERS ||--o{ MEMORIES : owns
  PEOPLE |o--o{ MEMORIES : about
  USERS ||--o{ CONNECTED_ACCOUNTS : links
  USERS ||--o{ HYPE_RULES : teaches
  USERS ||--o{ ROUTINES : sets
  ROUTINES |o--o{ SCHEDULED_HYPES : triggers
  USERS ||--o{ SCHEDULED_HYPES : gets
  USERS ||--o{ ACTIVITY_LOG : records
```

## The tables

| Table | What it holds | Key fields |
|-------|---------------|------------|
| **USERS** | One row per person. Everything else hangs off this. | `id`, `email`, `time_zone`, `created_at` |
| **DEB_SETTINGS** | Your Deb, your way | `user_id`, `assistant_name` (default "Deb"), `voice`, `mode` |
| **DEVICES** | Phones and browsers that get notifications | `id`, `user_id`, `platform`, `push_token` |
| **MESSAGES** | The one continuous chat with Deb | `id`, `user_id`, `sender` (you or Deb), `kind` (text or voice), `content`, `deb_audio_ref`, `created_at`, `deleted_at` |
| **CHAT_SUMMARIES** | Short summaries of older stretches of chat, so Deb stays fast | `id`, `user_id`, `period_start`, `period_end`, `summary`, `embedding` |
| **PEOPLE** | Your people ("Chanel, friend") | `id`, `user_id`, `name`, `relationship` |
| **MEMORIES** | What Deb knows about you and your people ([memory.md](memory.md)) | `id`, `user_id`, `person_id`, `kind` (about_you, person, moment), `content`, `embedding`, `happened_at`, `sensitive`, `replaced_by`, `deleted_at` |
| **CONNECTED_ACCOUNTS** | Google Calendar now; Spotify and email later | `id`, `user_id`, `provider`, `tokens_encrypted` |
| **HYPE_RULES** | What you want hype for, or don't ("gym: yes", "work meetings: skip") | `id`, `user_id`, `match`, `action`, `source` (taught or learned) |
| **ROUTINES** | Habits you set by telling Deb ("breakfast at 9") | `id`, `user_id`, `title`, `schedule` |
| **SCHEDULED_HYPES** | Hype moments waiting to fire | `id`, `user_id`, `routine_id` or `calendar_event_id`, `fire_at`, `status` |
| **ACTIVITY_LOG** | Every action Deb takes, and whether it was allowed, asked or denied | `id`, `user_id`, `action`, `permission_level`, `decision`, `created_at` |

## The rules every table follows

1. **Every row belongs to a user.** Every table has `user_id` ([ADR 0002](../adr/0002-self-hosted-now-hosted-later.md)).
2. **Walled off twice.** PostgreSQL **row-level security** stops one user's data being read for another, even if our code has a bug. It's on in self-hosted mode too.
3. **IDs are UUID version 7.** Not 1, 2, 3, so nobody can guess another record's ID, and they still sort by time.
4. **Times are stored in UTC, with your time zone saved on your user.** Hype at "your 5:00" works wherever you are.
5. **The activity log is append-only.** The app's database role can insert into it but never update or delete it.
6. **Tokens are encrypted by the app before they're saved,** with keys held in AWS's key service, not in the database.
7. **Your voice recordings are never stored.** They're deleted once they're turned into text. Only Deb's reply clips are kept (`deb_audio_ref`).
8. **Database changes go through Entity Framework Core migrations,** written as C# classes and versioned in the repo.

## One continuous chat

There is **one chat between you and Deb, forever**, like a WhatsApp chat with a friend. No separate threads ([ADR 0012](../adr/0012-one-continuous-chat.md)). That's why there's no conversations table.

How it stays fast and organized:
- Deb doesn't reread the whole history each time. She uses your **recent messages**, her **memories**, and **chat summaries** of older stretches.
- **Day dividers** ("Today", "Yesterday") and **search**, like WhatsApp. (v0.1)
- **App lock** with Face ID or fingerprint, because one chat holds your whole life. (v0.1)
- **Starred messages** and **Focus mode** for task help, in the same chat. (v0.2)
- Later: things Deb makes for you (a study plan, a list) arrive **in the chat as cards**, like a shared document.

## Deleting and the trash

- Deleting anything (a message, a memory, a person) takes **two confirmations** and moves it to the **trash** (`deleted_at` is set).
- The trash keeps things for **15 days**. After that, the Worker removes them for good.
- You can **empty the trash sooner** from settings.
- **Deb never permanently deletes anything herself.** The only true deletes are the 15-day trash timer and you choosing to empty it.
- **Deleting your whole account** is done by you in settings, with the same two confirmations. (Exact handling will be checked against privacy law before the hosted version.)

## Memory

How Deb decides what to remember, updates memories and uses them is in [memory.md](memory.md).
