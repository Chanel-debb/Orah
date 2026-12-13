# ADR 0021: Privacy architecture (whose computer Deb thinks on)

- **Status:** Accepted. Review by 2027-06-12, or sooner if a review trigger below happens. Zero retention for Claude on Amazon Bedrock is to be confirmed with a test call.
- **Date:** 2026-12-12

## Context

Deb is a personal friend, so conversations are the most sensitive data Orah holds. If one leaks, people will blame Orah, not the AI companies behind it. Canadian privacy law agrees: under PIPEDA, Orah stays responsible for personal information it hands to a provider for processing.

An AI has to read your words to answer you. So the real question is **whose computer Deb thinks on**, and whether anyone can prove what happens there.

The earlier plan sent conversation content to three outside companies (Anthropic for the brain, Deepgram for hearing, ElevenLabs for the voice), plus short search queries to Brave. Most of that relied on promises, and two of those companies train on customer data by default unless you opt out.

The full research is in [docs/research/2026-12-private-conversations.md](../research/2026-12-private-conversations.md).

## Decision

### Rule: privacy we can prove

Orah never promises privacy it can't back up. Every part of Deb that touches conversations gets a trust level:

| Level | Meaning |
|-------|---------|
| **1. Promise** | A privacy policy or a settings toggle. Nobody can check it. |
| **2. Contract** | Signed terms, audits and legal liability. Checked through audits and the law. |
| **3. Proof** | Hardware and cryptography stop anyone from looking, and outsiders can verify it. |

The app has a **"Who hears what"** screen listing each part of Deb, where it runs, who could see the data, and its trust level.

### Standard mode (the default)

| Part of Deb | Where it runs | Who could see the data | Level |
|-------------|---------------|------------------------|-------|
| **Brain** (models from [ADR 0015](0015-ai-models.md)) | Claude on **Amazon Bedrock** in zero data retention mode (`none`) | AWS's systems only. Anthropic can't access Bedrock's model accounts. | 2 |
| **Hearing** | **On the phone** first (iOS SpeechAnalyzer). Fallback: Whisper in Orah's own voice service | Nobody outside, or only Orah's own server | Device or Orah |
| **Voice** | Still open. ElevenLabs v4 Turbo with training off is the leading candidate ([ADR 0016](0016-voice-services.md)) | The voice provider sees Deb's replies | 1 to 2 |
| **Web search** | Brave, with minimal queries ([ADR 0019](0019-web-search.md)) | Short queries with no personal context | 1 to 2 |
| **Memory and chat history** | Orah's database, encrypted with per-user keys | Orah's server only | Orah |
| **Push notifications** | Apple and Google deliver encrypted contents, and the phone decrypts them | Apple and Google see that a notification arrived, not what it says | Device |

Why Bedrock: Orah already runs on AWS ([ADR 0006](0006-hosting-aws.md)), so we trust AWS anyway. Bedrock doesn't store or log prompts and replies, doesn't train on them, and keeps model providers out. One less company sees Deb's conversations, and Deb keeps the same brain.

### Private mode (the user's choice)

- Brain, hearing and voice run through **verifiable private inference**: open-weight models inside attested confidential computing enclaves. The caller checks the attestation before sending anything. Level 3.
- First adapter: a Tinfoil-style private inference API (open chat models, Whisper, and voices such as Qwen3-TTS, Voxtral TTS and Kokoro). Privatemode is the second option. Running our own enclaves comes later, at scale.
- The app states the trade-off plainly: more private, a little less smart, and a simpler voice for now.
- Honest limit: in standard and Private mode, Orah's own server still handles the conversation to store memories and schedule hype. Making Orah's own server provable is a later step (see Follow-ups).

### Self-hosting and Deb at home

- Self-hosters can point every adapter at their own machine (local models, Whisper, an open voice), so nothing leaves their home. This is also the path toward a future Deb hardware device.
- Home installs ship locked down: no open ports, access only over a private network, an encrypted disk, and automatic signed updates.

### Rules for every outside service

- **Training off** everywhere, using the provider's settings or opt-out flags.
- **Send the minimum:** no account IDs, emails or names in request metadata, and only the content that job needs.
- **Zero retention** wherever it's offered.
- **No new outside service** without updating this ADR's table and the "Who hears what" screen.

### The gate

Nobody other than Deborah uses hosted Orah until:
1. Every outside provider in standard mode, including the voice, has zero retention in place, either by signed terms or a zero retention mode.
2. Private mode works.
3. The "Who hears what" screen and the privacy docs are live.

### Review triggers

Review this ADR by **2027-06-12**, or sooner if:
- Anthropic or AWS offers confidential inference for Claude. Then the brain can reach level 3 with no quality loss.
- An open or private voice matches the chosen voice in a listening test. Then Deb's voice can go private.
- The chosen voice provider offers zero retention outside enterprise plans.
- Open models pass Deb's evals well enough. Then Private mode could become the default.
- Any provider changes its data terms. Re-check right away.

## Consequences

- Good: in standard mode, the companies that see conversation content go from three (Anthropic, Deepgram, ElevenLabs) to two (AWS, which already hosts Orah, and the voice provider).
- Good: anyone who wants proof can turn on Private mode.
- Good: every piece is an adapter ([ADR 0007](0007-ports-and-adapters.md)), so better technology can be swapped in one piece at a time.
- Cost: more to build: a native iOS module for on-device hearing, a Whisper fallback in the voice service, a Private mode adapter, and two modes to test.
- Cost: Bedrock's pricing, prompt caching and latency for Claude need checking against Anthropic's own API. [ADR 0020](0020-deployment-stages-and-running-costs.md)'s cost estimate gets updated after the prototype.
- Risk: zero retention for Opus 5.5 on Bedrock isn't confirmed yet. Plan B: Anthropic's API under a zero data retention agreement.
- Risk: on-device hearing quality across accents, and on Android. The fallback is Whisper on Orah's own server.
- Risk: private inference companies are young. Mitigated by adapters and a second provider.
- Changes [ADR 0016](0016-voice-services.md): Deepgram is no longer the default for hearing. ADR 0016 was still Proposed and is updated to match.
- Doesn't change [ADR 0015](0015-ai-models.md)'s model choices, only where Claude is reached.

## Follow-ups

- Prototype tests:
  - Opus 5.5, Sonnet 5.5 and Haiku 5.5 on Bedrock in `none` mode
  - Our .NET client against Bedrock's Messages API
  - iPhone on-device transcription of real voice notes, across accents
  - Deb's personality on open models through private inference, compared with Opus
- Voice listening test, round 2: private voices against ElevenLabs v4 Turbo ([ADR 0016](0016-voice-services.md)).
- Later: run Orah's own server in a confidential VM with published, reproducible builds, so even Orah's server can be verified (the way Apple's Private Cloud Compute works). Orah being open source makes this realistic.
- Later: explore keys that only the user's devices hold, for data the server doesn't need to read.

## Alternatives considered

- **Anthropic's API directly, with training off:** Anthropic doesn't train on API data and deletes it within 30 days, but that's another company holding conversations for up to 30 days. Kept as plan B.
- **Private only (open models everywhere):** proof-level privacy, but today that means a less capable Deb and a weaker voice. Offered as Private mode instead.
- **A privacy filter on the phone that swaps out names:** it lowers the risk, but context can still identify people, generic placeholders hurt answer quality, and Android support is patchy. Could be added later as an extra layer.
- **Deb at home only:** the strongest ownership, but today it needs $1,500 or more in hardware plus tech skills, and a product version is a hardware business. Kept as the self-hosting path and the future hardware direction.

## Updates

- **2026-12-12:** Standard mode voice decided in [ADR 0016](0016-voice-services.md): ElevenLabs (v4 Turbo for chat, v4 for hype clips). The open voice for Private mode and self-hosting comes from round 2 (Qwen3-TTS, Voxtral TTS, Fish Audio S2).
