# ADR 0016: Voice services (hearing you and Deb's voice)

- **Status:** Proposed. Speech to text decided; Deb's voice pending a listening test.
- **Date:** 2026-12-10

## Context

Voice is two separate jobs behind two adapters ([ADR 0007](0007-ports-and-adapters.md)):

1. **Speech to text (STT):** turning your voice notes into text. Must be fast, accurate across accents, and cheap. Audio is deleted after transcription ([threat model](../02-threat-model.md#privacy-defaults)).
2. **Text to speech (TTS):** Deb's actual voice. This *is* Deb's identity. It must sound warm, shift between hype and gentle, stream quickly for chat (3-second target), and produce audio we can turn into short notification sounds (under 30 seconds, converted to a format iOS accepts, [ADR 0011](0011-deb-voice-in-notifications.md)).

## Decision

### Speech to text: Deepgram Nova-3
- Fast, accurate, and about **$0.0043 per minute** for pre-recorded audio (checked December 2026).
- Rough personal cost: about **$1 a month** at 30 voice notes a day.
- Later options: **Whisper** self-hosted in the voice service (the "no third parties" mode), or on-device recognition so audio never leaves the phone.

### Deb's voice: chosen by a listening test
Candidates (prices checked December 2026, per 1,000 characters):

| Service | Strength | Price | Rough personal cost* |
|---------|----------|-------|----------------------|
| **ElevenLabs** (v3/v4, or Turbo/Flash) | Most expressive | $0.08 (Turbo/Flash $0.04) | $12 to $25 / month |
| **Cartesia Sonic** | Lowest latency (about 170 to 190 ms measured) | about 3¢ per minute of speech | about $10 / month |
| **Amazon Polly Generative** | AWS-native, cheapest, emotion from text | $0.03 (100k free chars/month for 12 months) | $6 to $10 / month |

\*About 50 replies and a few hype clips a day, roughly 300,000 characters a month.

**Open-source, self-hosted candidates** (added after discussion):

| Model | Strength | License | Cost |
|-------|----------|---------|------|
| **Kokoro** (82M) | Small, runs faster than realtime on a plain CPU (no GPU needed) | Apache 2.0 | Server compute only |
| **Chatterbox** (Resemble AI) | Strong quality | MIT | Server compute only |

These run as a small **voice service** container next to the brain (they're Python), called by a .NET adapter. Open-source speech to text (**Whisper**) can run in the same service. Together they enable a **"no third parties" mode**: your voice and Deb's voice never leave your own server.

Training a voice model from scratch was considered and rejected: it needs hours of consented recordings, GPUs and ML research, and would sound worse than these options for a long time.

**The test:** Deborah generates the same four lines in each service's free tier and picks the voice that sounds like Deb:
1. "Gym in 30! Let's get built." (hype)
2. "Hey... I'm here. Do you want to talk about it?" (gentle)
3. "Wait, the Classic Flap?! Was it pricey?" (gossip)
4. "Long day, huh. Get some rest, we'll talk tomorrow." (tired)

All five candidates (ElevenLabs, Cartesia, Polly, Kokoro, Chatterbox) are in the test.

- **If an open-source model sounds like Deb, it wins**: no per-character fees, full privacy, and a stronger open source story.
- If a commercial voice clearly wins, it becomes the default, and an open-source model becomes the private, self-hosted mode.

Others can be added later as adapters, or offered as voice choices ("Your Deb, your way").

### Not chosen
- **OpenAI gpt-4o-mini-tts:** scheduled to retire on January 6, 2027.

## Consequences

- Good: total voice cost for personal use is small (about $7 to $26 a month), so quality can lead the choice.
- Good: both jobs are adapters, so switching providers later is one project.
- Cost: chat voice needs **streaming** TTS to hit the 3-second target; hype clips don't (they're made ahead of time).
- Follow-up: Deb's voice must be **designed, not cloned from a real person** without consent. All candidates prohibit unauthorized cloning.
- Follow-up: the voice prototype ([ADR 0011](0011-deb-voice-in-notifications.md), [ADR 0015](0015-ai-models.md)) measures real end-to-end latency with the chosen voice.
