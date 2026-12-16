# Data model: Project skeleton

**Feature**: [spec.md](spec.md) · **Plan**: [plan.md](plan.md)

The skeleton stores **no user data** and creates **no tables**. The `user_id` and row-level security rules ([data-model.md](../../docs/03-architecture/data-model.md)) start with milestone 1's first table. What's here is the shape of the health check and of the app's connection state.

## Database

| Item | What it is |
|------|------------|
| `Initial` migration | Enables the `vector` extension. Nothing else. |
| `__EFMigrationsHistory` | EF Core's own table recording which migrations ran. Holds no user data, so the `user_id` rule doesn't apply. |

Naming: snake_case through EFCore.NamingConventions, set up now so the first real table follows it.

## Core: `SystemHealth` (in `Orah.Core`)

The only domain logic in the skeleton. Written test-first by Deborah ([constitution VII](../../.specify/memory/constitution.md#vii-test-first-core-non-negotiable)).

**HealthState**: `Healthy` or `Unhealthy`.

**HealthPart**
| Field | Type | Rules |
|-------|------|-------|
| Name | `HealthPartName`: `Api` or `Database` | Fixed list. A new part means a new value and a contract change, never free text. |
| State | `HealthState` | |

**SystemHealth**
| Field | Type | Rules |
|-------|------|-------|
| Parts | list of `HealthPart` | At least one. Each name appears at most once. |
| Overall | `HealthState` (calculated) | `Healthy` only if every part is `Healthy`. Otherwise `Unhealthy`. |

**Rules to test first:**
1. Every part healthy → overall healthy.
2. Any part unhealthy → overall unhealthy.
3. No parts → refused (a health report with nothing checked says nothing).
4. The same part twice → refused.
5. It holds no messages, exceptions or details, so nothing can leak through it.

Core references nothing outside .NET itself (checked by the architecture tests).

## API: the health response

The JSON the app receives. Defined in [contracts/health-v1.openapi.yaml](contracts/health-v1.openapi.yaml).

```json
{ "status": "unhealthy",
  "parts": [ { "name": "api", "status": "healthy" },
             { "name": "database", "status": "unhealthy" } ] }
```

- HTTP `200` when `status` is `healthy`, `503` when `unhealthy`. The body has the same shape in both cases.
- `api` is always `healthy` when the API answers at all. It's listed so the app can show which part failed.
- No version, hostname, timing, exception or connection detail, ever.

## App: backend address

| Field | Rules |
|-------|-------|
| Value | An `http://` or `https://` base URL. |
| Source, in order | 1. `EXPO_PUBLIC_ORAH_API_URL`. 2. In development: the dev server's host plus port 5080. 3. On web: `http://localhost:5080`. |
| Shown to the user | Yes, in the "can't reach" state, so contributors can see what was tried. |
| Secret? | Never. `EXPO_PUBLIC_` values are built into the app and visible to anyone. |

## App: connection state on the placeholder screen

Three states (FR-015). "Can't reach" has two reasons so contributors know where to look.

```mermaid
stateDiagram-v2
    [*] --> Checking
    Checking --> Connected: 200, status healthy
    Checking --> CantReach_NoAnswer: network error or 5 s timeout
    Checking --> CantReach_BackendProblem: 503, a part unhealthy
    CantReach_NoAnswer --> Checking: try again
    CantReach_BackendProblem --> Checking: try again
    Connected --> Checking: try again
```

| State | What the screen says (plain words, not Deb's voice) |
|-------|------------------------------------------------------|
| Checking | "Checking the connection to Orah's backend…" |
| Connected | "Connected to Orah's backend." |
| Can't reach, no answer | "Can't reach Orah's backend at {address}." plus a "Try again" button |
| Can't reach, backend problem | "Orah's backend is running but can't reach its database." plus a "Try again" button |

Every element has an accessibility label, the state is announced to screen readers when it changes, and the text follows the phone's text size setting (FR-018).
