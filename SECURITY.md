# Security policy

Orah holds some of the most personal data a person has: their conversations, memories and voice. Security reports are taken seriously, and thank you for helping keep people safe.

## How to report a vulnerability

**Please don't open a public issue.** Report it privately instead:

1. Go to this repository's **Security** tab.
2. Click **Report a vulnerability**.
3. Describe the problem, how to reproduce it, and what an attacker could do with it.

Your report is only visible to the maintainers.

## What to expect

- **An acknowledgement within 7 days.** Orah is maintained by a small team, so please be patient.
- **Updates as we investigate,** and a fix timeline based on how serious it is.
- **Credit** in the security advisory, unless you'd rather stay anonymous.
- There's no paid bug bounty yet.

## What's in scope

- Code in this repository: the server, the apps and the voice service.
- Anything that breaks the promises in the [threat model](docs/02-threat-model.md) or the [privacy architecture](docs/adr/0021-privacy-architecture.md). For example, reading another user's data, getting Deb to follow instructions hidden in outside content, permanently deleting data, or touching money.

Vulnerabilities in outside services Orah uses (such as AWS, ElevenLabs or Brave) should go to those companies. Tell us too if it affects Orah.

## Supported versions

Orah hasn't had a release yet. Until v0.1, only the latest code on `main` is supported.

## Good faith research

If you research in good faith, we won't pursue legal action. That means:
- you only test against your own Orah install or your own account,
- you never access, change or keep other people's data,
- you don't disrupt anyone's service, and
- you give us reasonable time to fix the problem before sharing it publicly.
