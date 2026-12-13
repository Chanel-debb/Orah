# Contributing to Orah

Thanks for wanting to help build Deb. Orah is in its early stages and is built carefully, plan first, so here's how to help in a way that fits.

## Before you start

- **Read the plan.** The [vision](docs/00-vision.md), the [scope](docs/01-users-and-scope.md) and the [architecture decisions](docs/adr/) explain what Orah is, and what it will never do.
- **Follow the [code of conduct](CODE_OF_CONDUCT.md).**
- **Found a security problem?** Don't open an issue. Follow [SECURITY.md](SECURITY.md).

## Ways to help

- **Report a bug** with the bug report form. Never paste real conversations, voice notes, memories or other personal data into an issue.
- **Suggest an idea** with the feature request form. v0.1 is frozen, so new ideas are considered for v0.2 or later ([roadmap](docs/05-roadmap.md)).
- **Improve the docs.** Typos and unclear explanations count.
- **Write code.** Please **open an issue first** for anything bigger than a small fix, so we can agree on the approach before you spend time on it. Big or lasting choices need an ADR.

## How code gets in

The full rules are in the [engineering standards](docs/04-engineering-standards.md). The short version:

1. **Branch** from `main` with a name like `feat/mood-button` or `fix/hype-time-zone`.
2. **Write tests.** Core logic is test-first. Every bug fix starts with a test that reproduces the bug.
3. **Sign the CLA** on your first pull request (see below).
4. **Open a pull request** with a title in [Conventional Commits](https://www.conventionalcommits.org/) format, like `feat(memory): add one-tap undo`, and fill in the template.
5. **CI must pass,** and a maintainer reviews the PR. Review comments are either **must fix** (the PR waits) or **suggestion** (your call).
6. **Squash merge.** Your PR becomes one commit on `main`.

## Sign the CLA

Before your first contribution can be merged, you sign the [Orah Contributor License Agreement](CLA.md) (CLA). It's short and in plain English. In summary:

- **You keep the copyright** to your work.
- You give the project the rights it needs to use your contribution in the future, **including the right to relicense it**, for example if Orah becomes a business or is transferred to a company.
- You promise the work is yours to give.

You sign once, by posting this comment on your first pull request when the CLA bot asks:

```
I have read the CLA Document and I hereby sign the CLA
```

## Licensing of contributions

Code contributions are released under AGPL-3.0-only and docs under CC BY 4.0 ([LICENSING.md](LICENSING.md)), with the extra rights described in the [CLA](CLA.md).

Only add dependencies with permissive licenses (MIT, Apache 2.0, BSD), and check the license of the exact version.

## Using AI tools

Orah itself is built with Claude as a pair programmer and reviewer, so AI help is welcome. Two rules:
- **Say so in your PR description** if an AI tool wrote part of the change.
- **Understand every line you submit.** You're responsible for it, and you should be able to explain it in review.

## Privacy rules for contributors

- Never commit secrets, API keys or `.env` files.
- Never use real conversations, voice notes or memories in tests, fixtures, evals or screenshots. Make up test data.
- Never log message text, transcripts, memories or voice (see section 8 of the [engineering standards](docs/04-engineering-standards.md#8-privacy-in-code)).
