# CartWise Integration Architecture

## 1. Purpose

This document defines how CartWise modules integrate with each other and with external systems: communication styles, contracts, events, and integration boundaries.

## 2. Module-to-Module Integration

| From | To | Style | Contract used |
|---|---|---|---|
| 06 Auth | 05 Users | Sync in-process | User lookup contract (proposed) |
| 08 Pricing & Promotions | 07 Catalog | Sync in-process | Product reference contract (proposed) |
| 09 Search | 07 Catalog | Async via events + sync read | Catalog indexing contract (proposed) |
| 10 Inventory | 07 Catalog | Sync in-process | Product reference contract (proposed) |
| 11 Cart & Wishlist | 05/07/08/10 | Sync in-process | User/product/price/availability contracts (proposed) |
| 12 Coupons | 08 Pricing & Promotions | Sync in-process | Promotion linkage contract (proposed) |
| 13 Checkout | 05/07/10/11/12/14/15 | Sync in-process | Checkout orchestration contracts (proposed) |
| 14 Orders | 05/07/10/12/15 | Sync + events | Order lifecycle contracts (proposed) |
| 15 Payments | 14 Orders, external gateway | Sync + gateway callbacks | Payment contracts (proposed) |
| 16 Notifications | 13/14/17 (events) | Async via events | Notification event subscriptions (proposed) |
| 17 Reviews & Ratings | 05/07 | Sync in-process | Reference contracts (proposed) |
| 18 Admin Back Office | 05/07/14/15 | Sync in-process | Administration contracts (proposed) |
| 19 Analytics | 07/14 | Async via events + read-only queries | Aggregation contracts (proposed) |
| 20 Recommendation | 07/14/17 | Async/read-only | Recommendation input contracts (proposed) |
| 21 AI Assistant Seam | 07/14/17 | Sync contracts | AI capability contracts (proposed) |
| 22/23/24 frontends | backend modules | HTTP API | Public API contracts (proposed) |
| any module | 03 Storage | Sync in-process | Storage abstraction contract (proposed) |
| any module | 04 Event Capture | Async | Activity tracking contract (proposed) |

**Note on "proposed"**: All integration contracts listed above are design decisions, not implemented code. Only the Shared Kernel contracts (`IEventPublisher`, `IOutbox`, `IPolicyService`, `IClock`, value objects) are implemented and verified.

## 3. Synchronous Communication

- In-process, contract-based method calls between modules (modular monolith style).
- All sync calls return `Result<T>`/`Result` with `Error` — expected failures do not throw across module boundaries.
- Shared Kernel value objects are the lingua franca of all sync contracts.

## 4. Asynchronous Communication and Events

- Domain events implement `IDomainEvent` (`OccurredAt`).
- Events are published via `IEventPublisher.PublishAsync` or through the transactional outbox (`OutboxMessage`, `IOutbox.AddAsync`) when delivery must be reliable and transactional with the state change.
- Outbox record: `OutboxMessage(Id, AggregateType, AggregateId, EventType, Payload, CreatedAt)`; a dispatcher (proposed, part of Platform & DevOps concerns) reads and delivers pending messages.
- **Event Capture (04) is distinct**: it records user/system activity (e.g. page views, clicks, searches) as behavioral data — separate from domain events, which record business facts.

## 5. API Contracts

- External API style (REST vs. other) is an **open question** — not yet decided in the repo.
- All external-facing endpoints are proposed to:
  - Accept `IdempotencyKey` (Shared Kernel, max 128 chars) for mutating operations where replay protection matters (checkout, payments).
  - Return paged results via `PageRequest`/`PageResult<T>` for list endpoints.
  - Return errors as structured `Error(code, message, ErrorType)` mapped to HTTP status by the API layer.
  - Use typed `Id<T>` in payloads, serialized as GUID strings.

## 6. External System Integrations

| External system | Integrating module | Style |
|---|---|---|
| Payment gateway | 15 Payments | Gateway adapter behind a contract (proposed) |
| Email/SMS/push providers | 16 Notifications | Channel adapters behind contracts (proposed) |
| Object storage provider (blob storage) | 03 Storage | Provider abstraction behind a contract (proposed) |
| Search engine (if external) | 09 Search | Engine abstraction behind a contract (proposed) |
| AI provider(s) | 21 AI Assistant Seam | Provider abstraction behind a contract (proposed) |
| Commerce analytics / BI | 19 Analytics | Read-side exports (proposed) |

Boundary rule: external providers are always isolated behind an adapter contract owned by the integrating module. Gateway/provider types never leak into other modules.

## 7. Integration Error Handling

- Expected failures use the `Result` pattern with typed `Error`s (`Validation`, `NotFound`, `Conflict`, `Unauthorized`, `Unexpected`).
- Outbox delivery failures: retried by the dispatcher (proposed) with a retry/dead-letter policy to be defined by Platform & DevOps (02).
- Idempotency: mutating cross-module operations that can be retried use `IdempotencyKey` so replays are safe.
- External provider outages: adapter contract returns `Result` failures; callers decide compensation (e.g. Checkout failing on payment returns user to cart with items preserved).

## 8. Integration Boundaries Summary

- Modules never access another module's database directly.
- Modules never call another module's internal (non-contract) classes.
- Frontends integrate only through the public API.
- External systems integrate only through module-owned adapter contracts.
- All cross-module data crosses boundaries as Shared Kernel-typed DTOs.

## 9. Mermaid Integration Overview

```mermaid
flowchart LR
    subgraph Clients
        SF["Storefront Web"]
        AD["Admin Web UI"]
        SE["Seller"]
    end
    subgraph Backend["Modular Monolith (proposed)"]
        API["Public API layer"]
        BIZ["Business modules 05–21"]
        SK["Shared Kernel 01"]
        ST["Storage 03"]
        EC["Event Capture 04"]
    end
    subgraph External["External systems (proposed)"]
        GW["Payment gateway"]
        MAIL["Email/SMS/push providers"]
        BLOB["Object storage provider"]
        AIP["AI provider"]
    end
    SF --> API
    AD --> API
    SE --> API
    API --> BIZ
    BIZ --> SK
    BIZ --> ST
    BIZ --> EC
    BIZ --> GW
    BIZ --> MAIL
    ST --> BLOB
    BIZ --> AIP
```

## 10. Open Questions

- API style (REST, minimal APIs, controllers, versioning strategy).
- Whether the outbox dispatcher lives in Platform & DevOps (02) or a dedicated process.
- Exact retry/dead-letter policy for outbox and notification delivery.
- Whether an external search engine or a database-backed search is used (affects module 09 design).
- Message broker technology (if any) — currently undetermined.
