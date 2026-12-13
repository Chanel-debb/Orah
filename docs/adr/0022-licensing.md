# ADR 0022: Licensing (AGPL server, Apache app, DCO, trademark policy)

- **Status:** Superseded by [ADR 0023](0023-licensing-agpl-and-cla.md) (2026-12-12)
- **Date:** 2026-12-12

## Context

Orah goes public at the end of Phase 0 ([ADR 0002](0002-self-hosted-now-hosted-later.md): self-hosted now, hosted later). Before it does, it needs a license. The goals:

1. **Anyone can use and self-host Orah**, for free.
2. **Protect the future hosted version.** If someone runs a modified Orah as a service for other people, their users should be able to see that code, and the project should get the changes back.
3. **"Privacy we can prove"** ([ADR 0021](0021-privacy-architecture.md)): people using *any* Orah host should be able to check what it does with their data.
4. **The app must ship on the App Store and Play Store** without license trouble.
5. **Real open source**, by the Open Source Initiative's definition, not "source-available."
6. **Keep options open.** A license can be loosened later but never tightened: anything released under a permissive license stays usable under it forever.

## Decision

### Licenses

| Part of the repo | License | Why |
|------------------|---------|-----|
| **Server and everything else by default** (`src/`, `tests/`, the voice service, build and CI files) | **AGPL-3.0-only** | Anyone who runs a modified Orah as a network service must offer its source to that service's users. Protects goals 2 and 3. |
| **Apps** (`apps/`, including the mobile and web app) | **Apache-2.0** | No App Store conflicts, and people can build on the app freely. Includes a patent grant. |
| **Documentation** (`docs/` and the Markdown files at the root) | **CC BY 4.0** | Anyone can reuse the docs with credit. |
| **Code of conduct** | **CC BY-SA 4.0** | Adapted from the Contributor Covenant, which uses this license. |

- **"-only," not "-or-later":** Orah stays on AGPL version 3 unless the project deliberately decides otherwise, instead of automatically accepting future versions nobody has read yet.
- **Copyright line:** "The Orah Authors". Each contributor keeps the copyright to what they write. The README credits Deborah as the creator.

### How files are marked

The repo follows the [REUSE](https://reuse.software) standard:
- Full license texts live in `LICENSES/`, and the root `LICENSE` is the AGPL, so GitHub shows the main license.
- `REUSE.toml` says which license covers which folders, so not every file needs a header.
- `LICENSING.md` explains it all in plain English.
- CI runs `reuse lint` once there's code, so no file ends up without a license.

### Contributions: DCO, no CLA

- Contributors **sign off each commit** (`git commit -s`) under the [Developer Certificate of Origin](https://developercertificate.org/): a one-line statement that they wrote the code or have the right to submit it.
- **Inbound equals outbound:** a contribution is licensed under the license of the files it changes.
- **No CLA.** Contributors don't hand their rights to the project. That keeps trust high and contributing simple.

### Names: trademark policy

The code is open, but the names **"Orah"** and **"Deb"** identify this project ([TRADEMARKS.md](../../TRADEMARKS.md)). Forks and hosted services built on Orah's code must use their own name and must not suggest they're the official Orah. Saying "based on Orah" is fine.

### Dependencies

Dependencies stay **permissive** (MIT, Apache 2.0, BSD) in both the server and the app ([04-engineering-standards.md](../04-engineering-standards.md#12-dependencies)). These work with all of Orah's licenses, and they keep the option of loosening Orah's own licenses later.

## Consequences

- Good: anyone can use and self-host Orah for free, and Orah is real open source.
- Good: a company that hosts a modified Orah has to share its server code, which protects the future hosted version and lets users check what's done with their data.
- Good: the app has no App Store conflicts, because it's Apache 2.0 and doesn't need one owner holding all the copyright.
- Good: starting with AGPL on the server keeps options open. Loosening later is possible; tightening never is.
- Cost: some companies, Google among them, don't allow AGPL code, so fewer corporate contributors may help with the server. Orah is a personal companion, so self-hosters and individuals matter more here.
- Cost: with no CLA, relicensing the server later (for example to Apache 2.0, or to sell a closed version) needs every contributor's agreement for their parts. If that's ever wanted, the decision must be made before many people contribute.
- Follow-up: **the app's About screen links to Orah's source code**, as the AGPL expects for network services. Orah's own hosted version publishes any changes it runs.
- Follow-up: a CI check that every commit is signed off, added together with the first CI workflow.
- Follow-up: before the hosted launch, have someone with open source licensing expertise review this setup, and check the "Orah" name for trademark conflicts before registering it (orah.ai already exists).

## Alternatives considered

- **Apache 2.0 everywhere:** the friendliest for companies, but anyone could host a modified Orah without sharing anything, and permissions given under it can never be taken back.
- **AGPL everywhere, app included:** the App Store's terms conflict with the AGPL, so the app would need one owner holding all the copyright (a CLA, as Signal does) or a custom App Store exception.
- **FSL ("fair source"):** blocks competing use for two years and then becomes Apache 2.0, but it isn't open source by the official definition, which goes against goal 5.
- **A CLA instead of the DCO:** keeps the option of selling a closed version, but asks contributors to hand over rights, which hurts trust and makes contributing harder. Not needed for the current plan, where the hosted version runs the open code.
