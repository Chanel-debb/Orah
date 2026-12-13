# ADR 0016: Voice services (hearing you and Deb's voice)

- **Status:** Accepted for standard mode: Deb's voice is ElevenLabs (v4 Turbo for chat, v4 for hype clips). Hearing moved to [ADR 0021](0021-privacy-architecture.md). The open voice for Private mode and self-hosting is chosen later by round 2 and recorded in a follow-up ADR.
- **Date:** 2026-12-10 (updated 2026-12-12)

## Context

Voice is two separate jobs behind two adapters ([ADR 0007](0007-ports-and-adapters.md)):

1. **Speech to text (STT):** turning your voice notes into text. Must be fast, accurate across accents, and cheap. Audio is deleted after transcription ([threat model](../02-threat-model.md#privacy-defaults)).
2. **Text to speech (TTS):** Deb's actual voice. This *is* Deb's identity. It must sound warm, shift between hype and gentle, stream quickly for chat (3-second target), and produce audio we can turn into short notification sounds (under 30 seconds, converted to a format iOS accepts, [ADR 0011](0011-deb-voice-in-notifications.md)).

## Decision

### Speech to text: moved to ADR 0021

This ADR first proposed **Deepgram Nova-3** (about $0.0043 per minute). The privacy research showed that Deepgram keeps audio to improve its models unless every request opts out. [ADR 0021](0021-privacy-architecture.md) now decides hearing:
- **On the phone first** (iOS SpeechAnalyzer), so your voice never leaves your phone.
- **Fallback: Whisper** in Orah's own voice service.
- Deepgram stays possible as an adapter, with the opt-out flag on every request, only if both of those fail testing.

### Deb's voice: chosen by listening tests

Candidates (prices checked December 2026, per 1,000 characters):

| Service | Strength | Price | Rough personal cost* |
|---------|----------|-------|----------------------|
| **ElevenLabs** (v4, or v4 Turbo / Flash for real time) | Most expressive, audio tags for tone | $0.08 (v4 Turbo and Flash $0.04) | $12 to $25 / month |
| **Cartesia Sonic** | Very low latency | about 1 credit per character on plans | about $18 / month |
| **Amazon Polly Generative** | AWS-native, cheapest | $0.03 (100k free chars/month for 12 months) | $6 to $10 / month |

\*About 50 replies and a few hype clips a day, roughly 300,000 characters a month.

**Open-source, self-hosted candidates:**

| Model | Strength | License | Cost |
|-------|----------|---------|------|
| **Kokoro** (82M) | Small, runs faster than real time on a plain CPU | Apache 2.0 | Server compute only |
| **Chatterbox** (Resemble AI) | Emotion exaggeration control | MIT | Server compute only |

These run as a small **voice service** container next to the brain (they're Python), called by a .NET adapter. Whisper can run in the same service.

Training a voice model from scratch was considered and rejected: it needs hours of consented recordings, GPUs and ML research, and would sound worse than these options for a long time.

**The test lines:**
1. "Gym in 30! Let's get built." (hype)
2. "Hey... I'm here. Do you want to talk about it?" (gentle)
3. "Wait, the Classic Flap?! Was it pricey?" (gossip)
4. "Long day, huh. Get some rest, we'll talk tomorrow." (tired)

### Listening test, round 1 (2026-12-11 and 2026-12-12)

Run by Deborah, winner stays on:

| Round | Result |
|-------|--------|
| ElevenLabs vs Amazon Polly | **ElevenLabs by a wide margin.** Polly is out. |
| Kokoro vs Chatterbox | Same league, Kokoro slightly better. Neither impressed, and both were clearly below ElevenLabs and Cartesia. (The free Hugging Face demos hit guest limits; the $9 "Pro" upsell is for Hugging Face's demo hosting, not the models.) |
| ElevenLabs vs Cartesia | **Both very good.** ElevenLabs won the gossip line ("perfection") and the tired line. Cartesia did better on the gentle line, where ElevenLabs' `[softly]` came out too soft. Both were fine on hype, ElevenLabs a little much. |

### Decision for standard mode: ElevenLabs

- **Chat replies: Eleven v4 Turbo.** It reads the same audio tags as Eleven v4, ElevenLabs reports about 150 ms to first speech, and it costs $0.04 per 1,000 characters.
- **Hype clips: Eleven v4**, the more expressive model, since clips are made ahead of time and nobody waits on them.
- **Deb's voice is designed with ElevenLabs Voice Design** from a written description, never cloned from a real person.
- Audio tags set the tone (see below). For gentle lines, try `[warmly]` or `[gently]` instead of `[softly]`.
- **Training off** in ElevenLabs' data settings from day one.
- **Before anyone else uses hosted Orah:** a paid plan for the commercial license, and zero retention in place ([ADR 0021](0021-privacy-architecture.md)'s gate).

### Round 2: the open voice for Private mode and self-hosting

Private mode can't use ElevenLabs, and self-hosters should get a free, open voice by default so Orah works out of the box. Round 2 picks that voice. There's no rush: it's needed when Private mode is built. Same four lines, winner stays on, then the winner against ElevenLabs v4 Turbo.

| Candidate | License | What it means for Orah | Where to try it |
|-----------|---------|------------------------|-----------------|
| **Qwen3-TTS** (0.6B and 1.7B, with Voice Design) | Apache 2.0 | Free to self-host and use commercially. Probably needs a GPU for real time, or private inference. | huggingface.co/spaces/Qwen/Qwen3-TTS (free account, daily GPU limit) or the ModelScope demo |
| **Voxtral TTS** (Mistral) | Weights under CC BY-NC (non-commercial) | Can't be self-hosted in hosted Orah. Usable only through a provider: private inference, or Mistral's API (which would be another outside company). | The "Try in playground" button on Mistral's Voxtral TTS docs page |
| **Fish Audio S2** | Fish Audio Research License | Free for research and non-commercial use. Commercial use needs a paid license from Fish Audio. | fish.audio/s2 (no sign-up) |
| **Kokoro** (round 1 baseline) | Apache 2.0 | Free, small, runs on a plain CPU. Didn't impress in round 1. | huggingface.co/spaces/hexgrad/Kokoro-TTS |

**If an open voice comes close to ElevenLabs, it can replace ElevenLabs in standard mode too**, through [ADR 0021](0021-privacy-architecture.md)'s review.

### Tone has to match the moment

Found during round 1: different models handled different moods better, and a voice that stays excited on "Long day, huh" feels wrong. So:
- With every reply, Deb's brain picks a **tone** (for example hype, gentle, gossip, calm, tired).
- The voice adapter turns that tone into whatever the provider understands: audio tags on ElevenLabs, emotion settings on Cartesia, and so on. The core never knows the provider's syntax.
- **Hard rule:** if your mood is Upset, Sad or Stressed, Deb never uses the hype tone.
- One voice per user, and only models from the same family (for example v4 for hype clips and v4 Turbo for chat), so Deb always sounds like the same person.

### Not chosen
- **OpenAI gpt-4o-mini-tts:** scheduled to retire on January 6, 2027.
- **Amazon Polly:** clearly lost round 1.

## Consequences

- Good: voice cost for personal use is small (about $12 to $25 a month for ElevenLabs), so quality and privacy can lead the choice.
- Good: both jobs are adapters, so switching providers later is one project.
- Cost: self-hosters don't get Deb's designed voice, because it lives in Deborah's ElevenLabs account. They use the open default voice, or connect their own ElevenLabs account.
- Cost: chat voice needs **streaming** TTS to hit the 3-second target. Hype clips don't, because they're made ahead of time, so they can use the more expressive non-Turbo model.
- Follow-up: Deb's voice must be **designed, not cloned from a real person** without consent. ElevenLabs Voice Design builds a voice from a written description.
- Follow-up: the voice prototype ([ADR 0011](0011-deb-voice-in-notifications.md), [ADR 0015](0015-ai-models.md)) measures real end-to-end latency with the chosen voice.
