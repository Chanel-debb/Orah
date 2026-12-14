# Orah

**Orah** (pronounced like *aura*) is an open source AI companion that's in your corner. **Deb** hypes you up, keeps your day on track, and looks out for you, by voice, wherever you are.

> **Deb + Orah = Deborah.** The project is Orah. Your assistant is Deb by default, and you can rename yours.

## Status

🧭 **Phase 0: planning.** No code yet, on purpose. We're designing the foundations (vision, scope, security, architecture and decisions) before writing a single line, so Orah is built to last.

## Planned for v0.1

- The Orah app on iPhone, Android and web
- **The Aura:** Deb's living presence on the home screen. It moves with her voice and takes on your mood's color
- A mood button, so Deb knows how you feel before you say a word
- Chat with Deb like WhatsApp: text or voice notes, and she replies with voice notes in her own voice
- Deb flows with the conversation, remembers you and your people, and can look things up
- Hype notifications Deb *speaks*, even on a locked phone: "Gym in 30, let's get built 💪"

See the full release plan in [docs/01-users-and-scope.md](docs/01-users-and-scope.md).

## Stack (planned)

| Part | Choice | Why |
|------|--------|-----|
| Apps | React Native + Expo (iOS, Android, web) | [ADR 0004](docs/adr/0004-apps-react-native-expo.md) |
| Brain | C# / .NET + Microsoft Agent Framework | [ADR 0003](docs/adr/0003-backend-dotnet-agent-framework.md) |
| Data and memory | PostgreSQL + pgvector | [ADR 0005](docs/adr/0005-data-postgres-pgvector.md) |
| Hosting | AWS, in stages (self-hosters: anywhere that runs containers) | [ADR 0006](docs/adr/0006-hosting-aws.md), [ADR 0020](docs/adr/0020-deployment-stages-and-running-costs.md) |
| Architecture | Ports and adapters, modular monolith | [ADR 0007](docs/adr/0007-ports-and-adapters.md) |
| Deb's voice | ElevenLabs for the hosted app; an open voice for Private mode and self-hosting | [ADR 0016](docs/adr/0016-voice-services.md) |
| Licenses | AGPL for all code, CC BY 4.0 for docs, a CLA for contributions | [ADR 0023](docs/adr/0023-licensing-agpl-and-cla.md) |
| Privacy | Claude on Amazon Bedrock with zero retention, hearing on the phone, optional Private mode | [ADR 0021](docs/adr/0021-privacy-architecture.md) |

## Docs

| Doc | What's in it |
|-----|--------------|
| [00. Vision and principles](docs/00-vision.md) | What Orah is, the 6 principles, what it will never do |
| [01. Users and scope](docs/01-users-and-scope.md) | Who it's for, platforms, v0.1 to v0.3 and beyond |
| [02. Threat model](docs/02-threat-model.md) | What could go wrong, permission levels, deletion and money rules |
| [03. Architecture](docs/03-architecture/overview.md) | The big picture, the modules, and how a voice note and a hype notification travel through Orah |
| [03. Data model](docs/03-architecture/data-model.md) | What Orah stores, the one continuous chat, and the 15-day trash |
| [03. Memory](docs/03-architecture/memory.md) | What Deb remembers, how she decides, memory chips, and sensitive topics |
| [03. Code structure](docs/03-architecture/code-structure.md) | How the repo, the .NET projects and the tests are laid out |
| [04. Engineering standards](docs/04-engineering-standards.md) | Git workflow, code review, testing, CI, security and privacy in code |
| [05. Roadmap](docs/05-roadmap.md) | Milestones in order (not dates), what each one shows, and where Orah goes after v0.1 |
| [06. Deb's personality guide](docs/06-personality-guide.md) | Who Deb is, how she talks, how she follows your mood, and what she never does |
| [Architecture decisions](docs/adr/) | Every big decision and the reasoning behind it |
| [Research](docs/research/) | The deep-dives behind big decisions, like keeping conversations private |

## How Orah is built

Designed and built by Deborah, with Claude as a pair programmer and reviewer.

## Contributing

Ideas, bug reports and docs fixes are welcome. Start with [CONTRIBUTING.md](CONTRIBUTING.md), and please follow the [code of conduct](CODE_OF_CONDUCT.md). Found a security problem? See [SECURITY.md](SECURITY.md).

## License

Orah is open source ([ADR 0023](docs/adr/0023-licensing-agpl-and-cla.md)):

- **Code** (server and apps): [AGPL-3.0-only](LICENSES/AGPL-3.0-only.txt)
- **Docs:** [CC BY 4.0](LICENSES/CC-BY-4.0.txt)
- **Contributions:** contributors sign the [CLA](CLA.md) once

See [LICENSING.md](LICENSING.md) for what that means in plain English, and [TRADEMARKS.md](TRADEMARKS.md) for using the names "Orah" and "Deb".
