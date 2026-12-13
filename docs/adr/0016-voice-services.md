# ADR 0016: Voice services (hearing you and Deb's voice)

- **Status:** Proposed. Hearing moved to [ADR 0021](0021-privacy-architecture.md). Deb's voice: ElevenLabs v4 Turbo leads after round 1 of the listening test; the final choice waits for round 2 (private voices), per ADR 0021.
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

**Leading candidate: ElevenLabs Eleven v4 Turbo.** It reads the same audio tags as Eleven v4, ElevenLabs reports about 150 ms to first speech, and it costs $0.04 per 1,000 characters. Its tags let one voice change tone without switching models. Next time, try `[warmly]` or `[gently]` instead of `[softly]`.

### Round 2 (per ADR 0021)

Because ElevenLabs would be the last outside company seeing conversation content in standard mode, round 2 tests private voices against ElevenLabs v4 Turbo: Qwen3-TTS and Voxtral TTS (both available through private inference), and Fish Speech S2 (license to check). **If a private voice is close, it wins**, as before.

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
- Cost: chat voice needs **streaming** TTS to hit the 3-second target. Hype clips don't, because they're made ahead of time, so they can use the more expressive non-Turbo model.
- Follow-up: Deb's voice must be **designed, not cloned from a real person** without consent. ElevenLabs Voice Design builds a voice from a written description.
- Follow-up: the voice prototype ([ADR 0011](0011-deb-voice-in-notifications.md), [ADR 0015](0015-ai-models.md)) measures real end-to-end latency with the chosen voice.
