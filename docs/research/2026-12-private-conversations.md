# Research: keeping Deb's conversations private

- **Date:** 2026-12-12
- **Status:** Research behind [ADR 0021](../adr/0021-privacy-architecture.md), where the decision is recorded.
- **Prepared by:** Claude, for Deborah. Deborah owns the decision.

## The question

Deb is a personal friend. People will tell her things they tell nobody else. If a conversation ever leaks, people will blame Orah, not the AI companies behind it. Canadian privacy law agrees: under PIPEDA, a company stays responsible for personal information it hands to a provider for processing.

So before building, we need to know:
1. Who can see a conversation?
2. How sure can we be about what they do with it?
3. Are there better options than "trust the provider"?

## Short answer

- An AI has to read your words to answer you. The real question is **whose computer Deb thinks on**, and whether anyone can prove what happens there.
- **Verifiable private AI exists today**, but only for open-source models. Not for Claude yet.
- **Big discovery:** Claude runs on Amazon Bedrock with zero data retention, and Anthropic has no access to it there. Orah already lives on AWS, so this removes a whole company from the picture without losing Deb's brain.
- **Hearing can move onto the phone.** iPhones can transcribe voice notes on the device.
- **The hardest piece is Deb's voice.** The best voices are cloud services that read Deb's replies.
- **Deb at home** works today for tech-savvy people. As a product for everyone it's a hardware business, and a later phase.

## Three levels of trust

| Level | What it means | Example | Can anyone check it? |
|-------|---------------|---------|----------------------|
| 1. Promise | A privacy policy or a settings toggle | "Turn off training" toggles | No |
| 2. Contract | Signed terms, audits, legal liability | Zero data retention agreements, SOC 2 audits | Only through audits and the law |
| 3. Proof | Hardware and cryptography stop anyone from looking, and outsiders can verify it | Apple Private Cloud Compute, confidential computing | Yes |

Proposed rule for Orah: **never promise privacy we can't back up**, and show users which level each part of Deb is at.

## Who sees what in the current plan

| Part of Deb | Provider | What they see | Training on it? | How long they keep it |
|-------------|----------|---------------|-----------------|------------------------|
| Brain | Anthropic API | The conversation and the memories we send | No, by commercial terms | Deleted within 30 days |
| Hearing | Deepgram | Your voice notes | Yes by default; opt-out flag on every request, which costs more | Kept to improve models unless opted out |
| Voice | ElevenLabs | Deb's replies | Yes by default; opt-out toggle | Zero retention is enterprise only |
| Web search | Brave | Short search queries, no personal context (ADR 0019) | n/a | Per Brave's terms |
| Push | Apple and Google | Notification contents, unless we encrypt them | n/a | n/a |

## Option 4: verifiable private cloud

**What it is.** The model runs inside "confidential computing" hardware. The chip keeps memory encrypted and walls it off from the cloud company, and from us. Before the app sends anything, it checks a signed report (an "attestation") proving exactly which code is running.

Apple's Private Cloud Compute is the best-known example. Apple says personal data sent to it isn't accessible to anyone but the user, not even Apple. Apple publishes every software image in a tamper-proof log so security researchers can check it.

**What's real today (December 2026):**
- **Tinfoil** and **Privatemode** sell private inference APIs on confidential hardware. The client checks the attestation before sending any data. Both offer **open-weight models only**.
- Tinfoil covers all three of Deb's jobs:
  - Brain: chat models such as Kimi K3.1 Pro, GLM-5.3 and DeepSeek V4.1 Flash
  - Hearing: Whisper Large V3 Turbo
  - Voice: Kokoro, Qwen3-TTS and Voxtral TTS
- It's cheaper per token than Opus. For example, GLM-5.3 costs $1.80 in and $5.75 out per million tokens, and DeepSeek V4.1 Flash costs $0.60 and $1.45. Opus 5.5 is $4 and $20 ([ADR 0015](../adr/0015-ai-models.md)).
- NVIDIA's newest GPUs support confidential inference. Open-source research systems (OpenPcc) run on hardware that's already on sale.
- **Anthropic** has published research on confidential inference for Claude and bought Opaque Systems, a confidential computing company, in October 2026. It has **not** announced a product yet, so Claude can't run at level 3 today.

**The quality gap.** In 2026, open models have trailed the best closed models by about four months on average (an Epoch AI estimate). For a friend who chats, reacts and remembers, that may be good enough. It needs testing against Deb's personality, not benchmarks. The voices are the bigger gap: Kokoro didn't pass your listening test, and Qwen3-TTS and Voxtral TTS haven't been tested yet.

**Running it ourselves instead of using Tinfoil.** It's possible on confidential GPUs, but one dedicated data-center GPU costs well over $1,000 a month. That only makes sense at scale. The smaller pieces (Whisper, Kokoro) can run on AWS confidential CPUs (AMD SEV-SNP), which adds 10% to the normal instance price.

**Risks.** These are young companies (Tinfoil launched in 2025), so they must sit behind an adapter in case one disappears. Confidential computing raises the bar a lot, but it isn't magic: hardware attacks exist.

**Achievable?** Yes, today, as a **Private mode**. Not yet with Claude-level brains or ElevenLabs-level voices.

## Discovery: Claude through Amazon Bedrock

This isn't level 3, but it's a big step up within level 2:
- Bedrock doesn't store or log prompts and replies, doesn't train on them, and doesn't share them with third parties.
- Bedrock runs each provider's models in deployment accounts that the provider **can't access**, so Anthropic never sees the prompts or replies.
- A `none` data retention mode guarantees zero retention. If a model needs retention, Bedrock blocks the call instead of quietly keeping data.
- Claude Opus 5.5 has been on Bedrock since September 22, 2026. Claude Opus 5 came with zero data retention by default there. Opus 5.5 isn't on AWS's list of models that require retention (only the Fable models are), so it should work in `none` mode. **We verify this with a test call before deciding.**
- AWS states that its Nitro system has no way for AWS staff to access EC2 instances or data sent to GPUs, and that this is part of its service terms.
- One exception: AWS may keep and review content that its automated check flags as child sexual abuse material, even in `none` mode.
- Bedrock offers Anthropic's Messages API, so switching could be mostly configuration for our .NET client. To be confirmed in the prototype.

**Why it matters.** Orah's server and database already run on AWS, so we have to trust AWS anyway. Moving Claude there means one less company sees Deb's conversations, with the same brain.

## Option 6: privacy filter on the phone

This splits into three ideas.

**6a. Hearing on the phone (strong).** Apple's SpeechAnalyzer (iOS 26) transcribes on the device, and early tests found it much faster than Whisper. Your voice never leaves your phone, and Deepgram drops out. Android needs testing.

**6b. Swapping names before anything leaves the phone (partial).** A small on-device model replaces names and places with fake ones, then swaps the real ones back into Deb's reply. What research shows:
- Generic placeholders like [PERSON] hurt answer quality badly. One test measured quality falling to 54 to 68%.
- Realistic, consistent fake names keep the conversation natural.
- Context can still give people away ("my sister who works at the only bakery in Langley"), so this lowers the risk but doesn't remove it.
- Apple's on-device model is free, works offline and keeps data private, but it's small (a 4K-token context) and may be limited in the background.
- Android's equivalent (the Gemini Nano Prompt API) launched as an alpha in October 2025 and works best on Pixel 10, so Android support is patchy.

**6c. The voice problem.** If the filter swaps names, a cloud voice can't say the real ones. Either the voice runs on the phone (weaker voices today) or the voice provider sees the real names anyway.

**Achievable?** 6a, yes, soon (worth a prototype). 6b is possible but complex, so it's a supporting layer at most. None of option 6 reaches level 3 on its own.

## Option 5: Deb at home

**Hardware today.** Boxes with 128GB of memory can run 100B-class open models at home:
- AMD Ryzen AI Max+ 395 mini PCs: about $1,500 to $3,600
- NVIDIA DGX Spark: about $4,700 to $7,000
- Mac Studio M5 Max with 128GB: about $5,100

Memory prices pushed these up sharply in 2026.

**Is it risky? Yes, in a different way.**

| Risk | Why it matters | How we'd handle it |
|------|----------------|--------------------|
| Hackers find the box | Many self-hosted AI servers go online with default settings and weak or no login (Cisco research) | No open ports, ever. Reachable only over a private network. Locked down by default |
| Theft | Someone walks off with it | Full disk encryption, with keys in the device's security chip |
| People in the house | Family or guests use it | App lock now, voice ID later (v0.3) |
| Power or internet cuts | Deb goes quiet and hype is missed | The phone keeps upcoming hype clips and schedules them itself |
| Forgotten updates | Owners don't patch | Automatic, signed updates |
| Smaller brain | Home models trail the cloud | Hard questions can go to a private cloud, with permission |

**The upside.** A home box holds one household's data. A cloud server holds everyone's, which makes it a far bigger target.

**Achievable?**
- **Tech-savvy self-hosters: yes, now.** Orah's Docker Compose setup ([ADR 0020](../adr/0020-deployment-stages-and-running-costs.md)) on a home box is basically this.
- **A product for everyone: later.** It needs hardware design, manufacturing, shipping, support and updates, which is a company-sized effort. It fits the future hardware vision in [00-vision](../00-vision.md).

## Side by side

| | Privacy level | Brain | Voice | Cost | Achievable |
|---|---|---|---|---|---|
| Current plan (cloud, training off) | 1 to 2 | Best | Best | About $70 a month | Now |
| Claude on Bedrock + hearing on the phone | 2, AWS only for the brain | Best | Best, but the voice is still a third party | Check Bedrock pricing | Now |
| 4. Verifiable private cloud | 3 | Good (open models) | Weaker today | Lower per token | Now, as Private mode |
| 6. Filter on the phone | Adds to the others | Slightly lower | Trouble with names | Free on the device | Partly |
| 5. Deb at home | Physical ownership | Good (open models) | Weaker today | $1,500 to $7,000 up front | Self-hosters now, product later |

## Recommendation (to decide in ADR 0021)

Layers instead of a single option:

1. **Brain: Claude on Amazon Bedrock with zero retention**, once a test call confirms it works. Anthropic drops out and only AWS remains.
2. **Hearing: on the phone where possible**, iPhone first, with Whisper on our own server as the fallback. Deepgram drops out.
3. **Private mode (level 3)** as a user choice: brain, hearing and voice through verifiable private inference, behind a Tinfoil-style adapter.
4. **Voice: still open.** In standard mode, ElevenLabs is the last outside company. Either accept it for now with training off, and get enterprise zero retention before the hosted launch, or run a second listening test of private voices (Qwen3-TTS, Voxtral TTS, Fish Speech S2, license to check) against ElevenLabs.
5. **Locked memory vault:** memories encrypted at rest with per-user keys.
6. **Encrypted push:** notification contents are encrypted, and the phone decrypts them. The notification service extension we already planned ([ADR 0011](../adr/0011-deb-voice-in-notifications.md)) makes this possible.
7. **"Who hears what" screen** in the app, showing each part of Deb and its trust level.
8. **Gate before anyone else uses hosted Orah:** standard mode has signed zero-retention terms with every provider, and Private mode exists.
9. **Deb at home** stays the long-term hardware path. Self-hosters can do it from day one.

## To test in the prototype

- Opus 5.5 on Bedrock in `none` mode: does it work, and what are the speed and price?
- Our .NET client against Bedrock's Messages API.
- iPhone on-device transcription of real voice notes, across accents.
- Deb's personality on open models through Tinfoil (Kimi K3.1 Pro, GLM-5.3) compared with Opus.
- Listening test round two: Qwen3-TTS, Voxtral TTS and Fish Speech S2 against ElevenLabs.

## Sources

- PIPEDA accountability: https://www.priv.gc.ca/en/privacy-topics/privacy-laws-in-canada/the-personal-information-protection-and-electronic-documents-act-pipeda/pipeda-help/pipeda-interpretation-bulletins/interpretations_02_acc/
- Anthropic API data retention: https://privacy.claude.com/en/articles/7996866-how-long-do-you-store-my-organizations-data
- ElevenLabs data use: https://elevenlabs.io/docs/help-center/legal/is-my-data-used-to-improve-eleven-labs-ai-models
- ElevenLabs Zero Retention Mode: https://elevenlabs.io/docs/eleven-api/resources/zero-retention-mode
- Deepgram Model Improvement Program: https://developers.deepgram.com/docs/the-deepgram-model-improvement-partnership-program
- Cartesia privacy policy: https://cartesia.ai/legal/privacy
- Apple Private Cloud Compute: https://security.apple.com/blog/private-cloud-compute/
- Anthropic confidential inference research: https://www.anthropic.com/research/confidential-inference-trusted-vms
- Anthropic and Opaque Systems: https://thenewstack.io/anthropic-opaque-confidential-computing/
- NVIDIA confidential inference: https://developer.nvidia.com/blog/enabling-private-high-performance-production-ai-inference-with-nvidia-confidential-computing/
- OpenPcc paper: https://arxiv.org/html/2606.11145v1
- Tinfoil inference and pricing: https://tinfoil.sh/inference, https://tinfoil.sh/pricing
- Tinfoil audio models: https://docs.tinfoil.sh/guides/processing-audio
- Privatemode: https://docs.privatemode.ai/
- Open versus closed model gap: https://whatllm.org/blog/open-source-vs-proprietary-llms-2026
- Amazon Bedrock data protection: https://docs.aws.amazon.com/bedrock/latest/userguide/data-protection.html
- Amazon Bedrock data retention: https://docs.aws.amazon.com/bedrock/latest/userguide/data-retention.html
- Amazon Bedrock abuse detection: https://docs.aws.amazon.com/bedrock/latest/userguide/abuse-detection.html
- Claude Opus 5.5 on AWS: https://aws.amazon.com/blogs/machine-learning/claude-opus-5-5-is-now-available-on-aws/
- Claude Opus 5 on AWS (zero retention by default): https://aws.amazon.com/about-aws/whats-new/2026/07/claude-opus-5-aws/
- AWS confidential computing: https://aws.amazon.com/confidential-computing/
- AWS AMD SEV-SNP: https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/sev-snp.html
- Apple Foundation Models framework: https://www.apple.com/uk/newsroom/2025/09/apples-foundation-models-framework-unlocks-new-intelligent-app-experiences/
- Apple on-device model limits: https://developer.apple.com/forums/thread/833642
- Apple SpeechAnalyzer: https://developer.apple.com/videos/play/wwdc2025/277/
- Android Gemini Nano Prompt API: https://android-developers.googleblog.com/2025/10/ml-kit-genai-prompt-api-alpha-release.html
- Placeholder masking and quality: https://dev.to/nopii_hq/we-ran-109-tests-to-measure-how-pii-protection-methods-affect-llm-output-quality-heres-what-we-1k2f
- Re-identification risk of pseudonymization: https://arxiv.org/pdf/2610.22800
- Local AI hardware prices: https://computingforgeeks.com/dgx-spark-vs-strix-halo-vs-mac-studio/
- Self-hosted AI security (Cisco findings): https://tailscale.com/blog/AI-endpoints-on-public-web
