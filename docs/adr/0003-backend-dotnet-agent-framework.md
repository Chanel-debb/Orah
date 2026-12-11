# ADR 0003: Backend in C# and .NET with Microsoft Agent Framework

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah's brain (the agent, memory, scheduling, check-ins, permissions and the API the apps talk to) runs on a server. The goals for this choice:

- A stack Deborah doesn't already use, chosen to match the jobs she's targeting (Microsoft-style and enterprise roles where C# is common).
- A mature, typed, fast backend that will hold up for years.
- First-class support for building AI agents.

## Decision

The backend is written in **C# on .NET**, using **ASP.NET Core** for the API and **Microsoft Agent Framework** for the agent layer.

Microsoft Agent Framework reached version 1.0 (production ready, with long-term support) for .NET and Python in April 2026. It succeeds Semantic Kernel and AutoGen and supports MCP for tools.

## Consequences

- Good: C# is a strong, in-demand language and lines up with Deborah's career goals.
- Good: strong typing, great tooling, and good performance.
- Good: the agent framework is model-agnostic, which fits our swappable-adapter principle.
- Cost: most AI agent tutorials and examples are in Python or TypeScript, so there are fewer C# examples to learn from.
- Cost: learning curve, since C# is new to Deborah.
- Rule: the core domain must not depend directly on Agent Framework types where avoidable, so the framework could be replaced later (see ADR 0007).

## Alternatives considered

- **Python (Django or FastAPI):** biggest AI ecosystem, but Deborah already knows Python and Django, so it doesn't serve the learning goal.
- **Java and Spring Boot:** strong for Amazon-style roles, but the Microsoft and C# path was the priority.
- **TypeScript and Node:** already known, same reason as Python.
