# CartWise Data Flow

## 1. Purpose

This document describes how data moves through the CartWise system for the main business workflows. It defines which module owns the data, which module validates it, and how modules coordinate. It is based on the dependency analysis in [MODULE_DEPENDENCIES.md](MODULE_DEPENDENCIES.md) and the boundary rules stated in the architecture documents.

## 2. Data Movement Principles

- Each module owns its data; other modules access it only through contracts (interfaces, DTOs, or published events).
- Cross-module data transfer happens via: synchronous in-process calls (contract-based), asynchronous messaging (events), or the transactional outbox.
- Shared Kernel types (`Id<T>`, `Money`, `Currency`, `Result<T>`, `Error`) are used for all cross-module data to guarantee consistency.

## 3. Main Business Workflows

### 3.1 User Registration and Login

Flow:

1. **Users** (05) creates the user profile (id, name, email, etc.) using Shared Kernel `Id<T>`, `Result<T>`, `Error`.
2. **Auth** (06) receives the user record and issues credentials/tokens. Authorization decisions are delegated to `IPolicyService` implementations from Auth.
3. Auth is invoked by frontends (22, 23) and other services over the API boundary.

Data movement: User data owned by Users; auth tokens stateless by Auth; policy checks via `IPolicyService.Can(user, action, resource)`.

### 3.2 Browsing and Searching Catalog

Flow:

1. A product is created/updated in **Catalog** (07).
2. Catalog publishes a domain event (e.g. product created) via `IEventPublisher` / outbox.
3. **Search** (09) indexes catalog data (via the Search↔Catalog integration contract) and answers queries over the indexed data.
4. Frontend (22) calls Search through API.

Data movement: Search reads catalog via contract; search results reference product identifiers only.

### 3.3 Add to Cart and Wishlist

Flow:

1. User (05 data: cart is owned by Cart & Wishlist module 11) creates a cart.
2. Products are looked up via Catalog contract; price via Pricing & Promotions contract; availability checked via Inventory contract.
3. Cart stores product references plus applied pricing/coupon information.
4. Wishlist stores product references by user.

Data movement: Cart reads Catalog (product existence), Pricing (unit price), Inventory (availability) at add-time; snapshot values may be stored in cart state.

### 3.4 Checkout

Flow:

1. Cart (11) is validated: contents, availability, pricing, applied coupons.
2. **Checkout** (13) orchestrates: validates cart, applies promotion rules (08), coupon redemptions (12), inventory reservation (10).
3. Checkout creates an order (14) for the purchase.
4. **Payments** (15) is invoked for the payment step.
5. On success, order status transitions through the Order state machine in module 14.
6. Notifications (16) are triggered by order events (16 depends on Orders).

Data movement: Checkout composes data from Cart, Catalog, Pricing, Inventory, Coupons, Orders, Payments via contracts; Orders owns the order aggregate; Payments owns the payment aggregate.

### 3.5 Order Lifecycle

Flow (state transitions owned by Orders, 14):

- Created → PaymentAuthorized → Paid → Shipped → Delivered / Canceled → Refunded etc., as defined by the Order state machine.
- Order records include product references, totals (Money from Shared Kernel), coupon ids, user id, status.

Data movement: Orders reads user/product/coupon references; Payments writes payment records linked to order id.

### 3.6 Notifications

Triggered by domain events: order status changes (14 → 16), checkout completion (13 → 16), review/rating creation (17 → 16 perhaps).

Data movement: Notifications receives events; does not own the events.

### 3.7 Reviews and Ratings

Reviews & Ratings (17) read catalog (07) and user (05) references; ratings computed and stored in module 17. Data movement: cross-module via contracts; search may index them.

### 3.8 Admin Operations

Admin Back Office (18) uses user, catalog, order, payment data via contracts. Moderation actions (product removal, order changes) reflected through domain events so other modules react (e.g. search index update, inventory adjustments).

### 3.9 Analytics

Analytics (19) aggregates from Orders (14) and Catalog (07) via contracts; read-only. Analytics never writes operational data.

### 3.10 Recommendation

Recommendation (20) reads catalog, orders, and reviews via contracts; produces recommendations without owning the source data.

### 3.11 AI Assistant Seam

The AI Assistant Seam (21) consumes catalog/order/review data via contracts and exposes AI capabilities to frontends via its contracts; it does not own business data.

## 4. Data Ownership Summary

| Data | Owner |
|---|---|
| Users, roles, addresses | 05 Users, Roles & Addresses |
| Auth credentials/tokens | 06 Auth |
| Product data | 07 Catalog |
| Pricing rules, promotions | 08 Pricing & Promotions |
| Search indexes | 09 Search (derived) |
| Stock, reservations | 10 Inventory |
| Carts, wishlists | 11 Cart & Wishlist |
| Coupon definitions, redemptions | 12 Coupons |
| Checkout orchestration | 13 Checkout |
| Orders | 14 Orders |
| Payments | 15 Payments |
| Notifications | 16 Notifications |
| Reviews and ratings | 17 Reviews & Ratings |
| Admin tooling | 18 Admin Back Office |
| Aggregated analytics | 19 Analytics |
| Recommendations | 20 Recommendation |
| AI integrations | 21 AI Assistant Seam |
| Files and objects | 03 Storage |
| User/system activity tracking | 04 Event Capture |
| Deploy/CI/CD/monitoring config | 02 Platform & DevOps |

## 5. Validation Responsibilities

- Shared Kernel value objects (`Money`, `Currency`, `Id<T>`, `PageRequest`, `IdempotencyKey`) validate at construction and at boundaries.
- Each business module validates its own domain invariants via `Result<T>`/`Error` rather than throwing.
- Cross-module data is validated when it crosses a contract boundary (contract types must be constructed from valid Shared Kernel types).
- Event payloads are serialized Shared Kernel-compatible data.

## 6. Lifecycle

- Domain events: recorded via `IDomainEvent.OccurredAt`; published via `IEventPublisher` or outbox (`IOutbox`) for reliable delivery.
- Event Capture: user/system activity recorded separately from domain events.
- Outbox: integration events are written to the outbox in the same transaction as the domain change, then delivered by a later processor.

## 7. Mermaid Data Flow Diagram

```mermaid
flowchart TB
    F22["Storefront Web"]
    F23["Admin Web UI"]
    F24["Seller"]
    U["Users"]
    A["Auth"]
    CA["Catalog"]
    PR["Pricing & Promotions"]
    S["Search"]
    I["Inventory"]
    C["Cart & Wishlist"]
    CP["Coupons"]
    CO["Checkout"]
    O["Orders"]
    P["Payments"]
    N["Notifications"]
    R["Reviews & Ratings"]
    AN["Analytics"]
    AI["AI Assistant Seam"]

    F22 --> CO
    F22 --> AN
    F23 --> O
    F24 --> O

    U --> A
    A --> U
    C --> I
    C --> PR
    CO --> C
    CO --> I
    CO --> CP
    CO --> O
    CO --> P
    O --> P
    O --> I
    O --> CP
    N --> O
    N --> CO
    AN --> O
    AN --> CA
    R --> CA
    R --> U
    AI --> CA
    AI --> O
    AI --> R
    S --> CA
    S --> R
```

## 8. Open Questions

- Whether cart contents are revalidated at checkout or snapshotted (affects validation responsibilities).
- Whether orders store resolved price/coupon snapshots or references only.
- The exact set of domain event types per workflow.
- How cross-module read queries are exposed (query APIs in each owning module vs. aggregated read facades).
