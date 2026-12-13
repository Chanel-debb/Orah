# ADR 0023: Licensing, revised (AGPL for all code, plus a CLA)

- **Status:** Accepted. Supersedes [ADR 0022](0022-licensing.md).
- **Date:** 2026-12-12

## Context

[ADR 0022](0022-licensing.md) chose AGPL for the server, Apache 2.0 for the apps, and the DCO for contributions. On the same night, before the repo went public and before anyone else contributed, Deborah added goals that ADR 0022 didn't cover:

- **Orah might become a real business,** not just an open source project.
- **A company might want to buy Orah one day.** A buyer's lawyers first check whether the owner really holds the rights to all the code.
- **She wants to keep the option to stop publishing future versions as open source,** if the business needs it.

With the DCO, every contributor keeps full control of their part, so relicensing or closing future versions would need each contributor's permission. That makes the project harder to sell or change. The time to fix that is now, while Deborah is the only contributor.

## Decision

### Licenses

| Part of the repo | License |
|------------------|---------|
| **All code:** server, apps (mobile and web), voice service, tests, build and CI files | **AGPL-3.0-only** |
| **Documentation** (`docs/` and the Markdown files at the root) | **CC BY 4.0** |
| **Code of conduct** | **CC BY-SA 4.0** (adapted from the Contributor Covenant) |

- **AGPL for all code** means anyone who runs a modified Orah, server or app, as a service for others must share that code with its users.
- **"-only"** keeps Orah on AGPL version 3 unless the project deliberately decides otherwise.
- `REUSE.toml` and `LICENSING.md` record which license covers what.

### Contributions: a CLA

- Every outside contributor signs the **Orah Contributor License Agreement** ([CLA.md](../../CLA.md)) once, on their first pull request, by posting a comment.
- **Contributors keep their copyright.** The CLA gives the project owner a broad license to their contributions, **including the right to relicense them** (open source or closed), plus a patent license.
- **The project owner can transfer these rights** to a successor, such as a company formed to run Orah, or a buyer.
- **Signatures are recorded automatically** by CLA Assistant Lite (`contributor-assistant/github-action`, Apache 2.0), a GitHub Action that stores them in a JSON file on a separate, unprotected `cla-signatures` branch. No outside service gets access to the repo. The owner and Dependabot are on its allow list.
- The DCO sign-off from ADR 0022 is no longer required.

### Unchanged from ADR 0022

- The **trademark policy** ([TRADEMARKS.md](../../TRADEMARKS.md)): forks and hosted services must use their own names.
- **Dependencies stay permissive** (MIT, Apache 2.0, BSD), which keeps every future licensing option open.
- **The app's About screen links to Orah's source code.**

### What "closing later" would mean

If the owner ever stops publishing new versions as open source:
- **Every version already released stays available under AGPL, forever.** Anyone can keep building on the last open version.
- **Future versions could be closed,** because the owner holds the rights to her own code and, through the CLA, the right to relicense contributions.
- **It would cost community trust.** When Terraform and Redis did this, their communities forked them (OpenTofu and Valkey). That's a decision for the future, with eyes open.

## Consequences

- Good: **ready for a sale or a business.** The ownership chain is clean: Deborah's own code, plus contributions under a signed CLA.
- Good: **every option stays open.** Staying open source, selling commercial licenses, or closing future versions.
- Good: **the app is protected too,** not just the server.
- Good: **the App Store works for the official app.** The AGPL clashes with App Store terms, but the owner holds the rights needed to publish the official app there. The AGPL apps already in the store, like Signal, work the same way.
- Cost: **some developers won't contribute to a project with a CLA,** and some companies don't allow AGPL code. Orah is a personal companion, so individuals and self-hosters matter most here.
- Cost: **forks of the app can't easily ship on the App Store,** because their authors don't hold those rights. That's acceptable, and it also protects the official app.
- Follow-up: **before merging the first outside contribution, have a lawyer review [CLA.md](../../CLA.md).** It's a plain-English draft based on common CLAs. Until then, outside pull requests can be discussed but not merged.
- Follow-up: **when a company is formed** to run Orah, transfer the project and the CLA rights to it.
- Follow-up: **search for trademark conflicts and register "Orah"** before the hosted launch (orah.ai already exists).
- Follow-up: **keep recording AI help** in pull requests ([engineering standards](../04-engineering-standards.md)). A buyer's due diligence asks how the code was made.

## Alternatives considered

- **ADR 0022's setup** (AGPL server, Apache apps, DCO): friendlier to contributors, but relicensing or closing later would need every contributor's permission, and a buyer would face a messy ownership picture.
- **Apache 2.0 everywhere, plus a CLA:** keeps the owner's options open, but lets anyone build a competing service from Orah's code without sharing anything, and permissions under Apache can never be taken back.
- **FSL ("fair source"):** blocks competitors for two years, but isn't open source, which goes against the plan to start as real open source.
- **Copyright assignment** (contributors hand over ownership entirely): gives the owner even more control, but asks much more of contributors. A license grant with the right to relicense covers the same needs.
