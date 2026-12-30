# CartWise System Architecture

## 1. Architectural Style

CartWise follows a **modular monolith** style implemented as a .NET solution. Each of the 24 modules is a bounded context with:

- Explicit responsibilities and boundaries.
- Dependency isolation enforced through project references (modules only depend on modules they declare).
- Communication through Shared Kernel contracts and explicitly defined integration points.

The domain boundaries reflect e-commerce concerns, but where the repository gives no business rules, the design marks those as **proposed decisions**, not requirements.

## 2. Architectural Layers

Within each backend module (05–21), the internal organization is:

| Layer | Responsibility | Shared Kernel usage |
|---|---|---|
| Contracts | DTOs, requests/responses, API surface shared with other modules/clients | `Id<T>`, `Money`, `Currency`, `PageRequest`/`PageResult<T>`, `Error`/`Result` |
| Domain | Aggregate roots, value objects, domain events, invariants | `IDomainEvent`, `Error`, `Result<T>` |
| Application | Use-case services, command/query handlers, authorization checks | `IClock`, `IEventPublisher`, `IPolicyService`, `IOutbox` |
| Infrastructure | Persistence, outbox storage, external clients (storage providers, payment gateways) | `OutboxMessage` |

Modules may collapse layers where small, but must not leak persistence or external concerns into domain logic.

## 3. Module Organization

Modules are numbered 01–24. The Shared Kernel (01) is the common dependency — every module may reference it, but no other module may be referenced by Shared Kernel.

Modules 02 (Platform & DevOps), 03 (Storage), and 04 (Event Capture) are cross-cutting infrastructure-style modules. Modules 05–21 are business modules. Modules 22–24 are frontend clients.

## 4. Separation of Concerns

- **Shared Kernel (01)**: Cross-cutting building blocks only. No business-specific logic, entities, endpoints, or workflows.
- **Platform & DevOps (02)**: Infrastructure, deployment, CI/CD, monitoring, operational concerns. Not in current implementation scope but still part of HLD.
- **Storage (03)**: File/object storage abstraction, upload/download workflows, metadata, provider integration.
- **Event Capture (04)**: User/system activity tracking, distinct from domain-event publishing.
- **Users, Roles & Addresses (05)**: User profile and address ownership. Distinct from Auth.
- **Auth (06)**: Authentication and authorization boundaries.
- **Catalog (07)**: Product information ownership, separate from Pricing and Inventory.
- **Pricing & Promotions (08)**: Pricing and promotional rules, distinct from Coupons.
- **Search (09)**: Indexing and querying respecting source module ownership.
- **Inventory (10)**: Stock ownership and reservation responsibilities.
- **Cart & Wishlist (11)**: Must not duplicate Checkout or Orders responsibilities.
- **Checkout (13)**: Orchestration only; does not own Order or Payment lifecycles.
- **Orders (14)**: Order lifecycle and state transitions.
- **Payments (15)**: Payment processing and gateway integration.
- **Notifications (16)**: Delivery responsibilities separated from business event ownership.
- **Reviews & Ratings (17)**: Customer feedback on products/sellers.
- **Admin Back Office (18)**: Operational tooling for administrators.
- **Analytics (19)**: Must not own operational business data; reads only.
- **Recommendation (20)**: Respects data ownership across modules.
- **AI Assistant Seam (21)**: AI capabilities integrate through clear contracts without owning business data.
- **Storefront Web (22)**, **Admin Web UI (23)**, **Seller (24)**: Frontend clients with clear backend integration boundaries.

## 5. Communication Patterns

- **Synchronous (module-to-module)**: Direct contract calls within a process boundary in-process (modules as libraries) or via HTTP/API boundaries when deployed separately. Style undecided — an open question.
- **Asynchronous**: Domain events published via `IEventPublisher` and reliably delivered through the transactional outbox (`IOutbox` / `OutboxMessage`).
- **Frontend-to-backend**: Undecided API style; backends expose contracts via Shared Kernel DTOs.

## 6. Cross-Cutting Concerns

| Concern | Mechanism | Owner |
|---|---|---|
| Time abstraction | `IClock` / `SystemClock` | Shared Kernel |
| Money & currency safety | `Money` / `Currency` | Shared Kernel |
| Expected failures | `Result` / `Error` / `ErrorType` | Shared Kernel |
| Typed identifiers | `Id<T>` | Shared Kernel |
| Domain events | `IDomainEvent` / `IEventPublisher` | Shared Kernel (contracts); each module owns its events |
| Outbox delivery | `IOutbox` / `OutboxMessage` | Shared Kernel |
| Authorization | `IPolicyService.Can(user, action, resource)` | Shared Kernel (contract); policy implementations live per-module |
| Pagination | `PageRequest` / `PageResult<T>` | Shared Kernel |
| Idempotency | `IdempotencyKey` | Shared Kernel |
| User activity tracking | Event Capture module | Event Capture |

## 7. Security Architecture

- Authorization decisions flow through `IPolicyService` — modules ask "Can(user, action, resource)?" but do not own policy implementation.
- `ErrorType.Unauthorized` / `Conflict` / `NotFound` / `Validation` categorize expected failures without leaking internal state.
- Idempotency keys prevent duplicate operations (e.g. checkout/payment retries).
- Frontend modules (22–24) access backends through authenticated API boundaries; exact auth scheme is an open question.

## 8. Scalability and Maintainability Considerations

- Modules can be split into separate projects/services later because they depend only on Shared Kernel contracts plus declared module dependencies.
- The outbox pattern enables eventual consistency without a message broker chosen yet.
- `Id<T>` generic typing prevents identifier mix-ups across modules.
- Result pattern keeps expected failures explicit in signatures rather than exceptions.

## 9. Mermaid Architecture Diagrams

### Layered architecture

```mermaid
flowchart TB
    subgraph Presentation["Presentation (frontends)"]
        S["Storefront Web (22)"]
        A["Admin Web UI (23)"]
        SE["Seller (24)"]
    end
    subgraph Application["Application layer (backend modules)"]
        AuthS["Auth (06)"]
        Users["Users (05)"]
        Catalog["Catalog (07)"]
        Pricing["Pricing & Promotions (08)"]
        Inventory["Inventory (10)"]
        Cart["Cart & Wishlist (11)"]
        Coupons["Coupons (12)"]
        Checkout["Checkout (13)"]
        Orders["Orders (14)"]
        Payments["Payments (15)"]
        Notif["Notifications (16)"]
        Reviews["Reviews & Ratings (17)"]
        AdminBO["Admin Back Office (18)"]
        Analytics["Analytics (19)"]
        Recommendation["Recommendation (20)"]
        AI["AI Assistant Seam (21)"]
    end
    subgraph CrossCutting["Cross-cutting (02, 03, 04)"]
        Platform["Platform & DevOps (02)"]
        Storage["Storage (03)"]
        EventCapture["Event Capture (04)"]
    end
    subgraph SharedKernel["Shared Kernel (01)"]
        SK["Building blocks"]
    end
    Presentation --> Application
    Application --> CrossCutting
    Application --> SharedKernel
    SharedKernel -.-> Platform
    Storage -.-> Application
```

### Dependency direction (module → Shared Kernel only for shared concerns)

```mermaid
flowchart LR
    SK["Shared Kernel (01)"]

    Users["Users (05)"]
    Auth["Auth (06)"]
    Catalog["Catalog (07)"]
    Cart["Cart & Wishlist (11)"]
    Checkout["Checkout (13)"]
    Orders["Orders (14)"]
    Payments["Payments (15)"]

    Users -.-> SK
    Auth -.-> SK
    Catalog -.-> SK
    Cart -.-> SK
    Checkout -.-> SK
    Orders -.-> SK
    Payments -.-> SK

## 10. Open Questions

- Module project layout: one shared project per module, or folders within one project?
- Communication style between modules: in-process contract calls vs. HTTP vs. message bus (beyond outbox).
- Persistence provider (relational, document, etc.) and ORM.
- Authentication scheme (JWT, session, etc.) and token lifecycle.
- Whether Platform & DevOps contributes runtime libraries or remains infra-only.
