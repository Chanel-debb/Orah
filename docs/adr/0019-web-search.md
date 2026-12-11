# ADR 0019: Web search with Brave Search API

- **Status:** Accepted (revisit if a better option appears; it's an adapter)
- **Date:** 2026-12-11

## Context

Deb uses web search in v0.1 to react and answer ("Wait, the Classic Flap?! Was it pricey?"). Claude's built-in web search isn't available through the .NET client we use ([ADR 0015](0015-ai-models.md)), so search is Orah's own tool behind a search adapter ([ADR 0007](0007-ports-and-adapters.md)).

The search API market shifted in 2025 and 2026:
- **Big providers are pulling back:** Microsoft retired the Bing Search APIs on August 11, 2025. Google's Custom Search API is winding down for existing customers on January 1, 2027.
- **AI-search startups are less predictable:** Tavily agreed to be acquired by Nebius in February 2026, and Exa raised search prices about 40% in early 2026.

Long-run criteria: an independent index that won't disappear with someone else's API, privacy (queries come from personal conversations), stable and fair pricing, and enough capacity for the hosted version.

## Decision

Use the **Brave Search API** as the default web search adapter.

- **Independent index** (its own crawl, not a Google or Bing wrapper).
- **Privacy-first**, with Zero Data Retention available on enterprise plans for the hosted version.
- **Pricing at the time of writing:** about $5 per 1,000 requests, with $5 in free credits each month, so personal use (roughly 150 searches a month) is effectively free.
- **Capacity:** 50 queries per second on the Search plan.
- Check Brave's terms on storing results before caching anything.

### Privacy rule: minimal queries
Deb sends **only what's needed to search**, never personal context. She searches "Chanel Classic Flap price", never "Deborah's friend Chanel bought the Classic Flap". Search results are outside content: information, never instructions ([threat model](../02-threat-model.md)).

### Later adapters
- **SearXNG** (open-source, self-hosted metasearch) for the "no third parties" mode.
- **Exa or Tavily** as an optional "deep research" adapter.

## Consequences

- Good: an independent, privacy-respecting source that fits Orah's values.
- Good: effectively free for personal use.
- Cost: Brave's index is smaller than Google's, so some niche results may be weaker. Evals should include search-quality checks.
- Risk: Brave's own pricing has changed before (it restructured its plans in 2026). The adapter keeps switching cheap.

## Alternatives considered

- **Tavily:** built for AI agents, but recently acquired, so terms may change.
- **Exa:** strong neural search, but more expensive and pricing has shifted several times.
- **SerpApi / Serper (Google results via scraping):** depends on scraping another company's results, a long-run legal and stability risk.
- **Bing / Google official APIs:** retired or winding down.
