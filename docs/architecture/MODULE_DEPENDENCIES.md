# CartWise Module Dependencies

## 1. All 24 Modules

| # | Module | Type | Primary focus |
|---|---|---|---|
| 01 | Shared Kernel | Core | Common building blocks (contracts only) |
| 02 | Platform & DevOps | Platform | Infrastructure, deployment, CI/CD, monitoring |
| 03 | Storage | Platform | File/object storage abstraction, upload/download |
| 04 | Event Capture | Platform | User/system activity tracking |
| 05 | Users, Roles & Addresses | Business | User profiles, roles, addresses |
| 06 | Auth | Business | Authentication and authorization |
| 07 | Catalog | Business | Product information |
| 08 | Pricing & Promotions | Business | Pricing rules, promotions |
| 09 | Search | Business | Catalog/content indexing and querying |
| 10 | Inventory | Business | Stock ownership and reservation |
| 11 | Cart & Wishlist | Business | Shopping carts and wishlists |
| 12 | Coupons | Business | Coupon codes and redemption |
| 13 | Checkout | Business | Checkout orchestration |
| 14 | Orders | Business | Order lifecycle |
| 15 | Payments | Business | Payment processing and gateway integration |
| 16 | Notifications | Business | Delivery of notifications |
| 17 | Reviews & Ratings | Business | Customer feedback |
| 18 | Admin Back Office | Business | Administrator tooling |
| 19 | Analytics | Business | Read-only analytics |
| 20 | Recommendation | Business | Recommendations |
| 21 | AI Assistant Seam | Business | AI capability integration |
| 22 | Storefront Web | Frontend | Customer web UI |
| 23 | Admin Web UI | Frontend | Administrator web UI |
| 24 | Seller | Frontend | Seller web UI |

## 2. Responsibilities of Each Module

- **01 Shared Kernel**: Value objects (`Id<T>`, `Money`, `Currency`, `Error`, `Result<T>`), contracts (`IDomainEvent`, `IEventPublisher`, `IClock`, `IPolicyService`, `IOutbox`), pagination, idempotency keys. **No business logic.**
- **02 Platform & DevOps**: Deployment, CI/CD, observability, ops tooling. Not currently in implementation scope.
- **03 Storage**: Blob/file storage abstraction (upload/download/metadata), provider integration.
- **04 Event Capture**: Activity/event ingestion separate from domain event publishing.
- **05 Users, Roles & Addresses**: User profiles, role assignment, address management. Owns user data relative to Auth.
- **06 Auth**: Authentication, authorization policy implementation. Hosts `IPolicyService` implementations.
- **07 Catalog**: Products, categories, attributes. Owns product data, separate from Pricing and Inventory.
- **08 Pricing & Promotions**: Price lists, discount rules, promotions. Separate from Coupons.
- **09 Search**: Indexing and search queries over owned source data.
- **10 Inventory**: Stock levels, reservations, allocation.
- **11 Cart & Wishlist**: Active carts, wishlists. Does not duplicate Checkout/Orders.
- **12 Coupons**: Coupon codes, validity, redemption tracking. Separate from Pricing & Promotions.
- **13 Checkout**: Checkout orchestration, order creation handoff. Does not own Order/Payment lifecycles.
- **14 Orders**: Order state machine and lifecycle.
- **15 Payments**: Gateway integration, payment transactions.
- **16 Notifications**: Channel delivery (email/SMS/push), separate from event ownership.
- **17 Reviews & Ratings**: Product/seller ratings and reviews.
- **18 Admin Back Office**: Moderation, catalog/orders/user administration.
- **19 Analytics**: Aggregated read-only reporting, does not own operational data.
- **20 Recommendation**: Product/content recommendations, respects data ownership.
- **21 AI Assistant Seam**: AI assistant integration through contracts, no business-data ownership.
- **22 Storefront Web**: Customer-facing frontend.
- **23 Admin Web UI**: Admin-facing frontend.
- **24 Seller**: Seller-facing frontend.

## 3. Direct Dependencies

The Shared Kernel (01) is a dependency of every other module. Shared Kernel depends on nothing else.

Proposed module-to-module dependencies (each arrow = module depends on target):

- 05 Users → 01 Shared Kernel
- 06 Auth → 01 Shared Kernel, 05 Users (reads user/role data for auth decisions)
- 07 Catalog → 01 Shared Kernel
- 08 Pricing & Promotions → 01 Shared Kernel, 07 Catalog (product scoping)
- 09 Search → 01 Shared Kernel, 07 Catalog (reads catalog for indexing), 17 Reviews & Ratings (optional read)
- 10 Inventory → 01 Shared Kernel, 07 Catalog (stock tied to products)
- 11 Cart & Wishlist → 01 Shared Kernel, 05 Users (cart ownership), 07 Catalog (product refs), 10 Inventory (availability checks), 08 Pricing & Promotions (price lookups)
- 12 Coupons → 01 Shared Kernel, 08 Pricing & Promotions (promotion linkage), 13 Checkout (redemption at checkout)
- 13 Checkout → 01 Shared Kernel, 05 Users, 07 Catalog, 10 Inventory, 11 Cart & Wishlist, 12 Coupons, 14 Orders (creates orders), 15 Payments (initiates payment)
- 14 Orders → 01 Shared Kernel, 05 Users, 07 Catalog, 10 Inventory, 12 Coupons, 15 Payments (payment linkage)
- 15 Payments → 01 Shared Kernel, 05 Users, 14 Orders
- 16 Notifications → 01 Shared Kernel, 14 Orders (order-status triggers), 13 Checkout (order confirmations)
- 17 Reviews & Ratings → 01 Shared Kernel, 05 Users, 07 Catalog
- 18 Admin Back Office → 01 Shared Kernel, 05 Users, 07 Catalog, 14 Orders, 15 Payments
- 19 Analytics → 01 Shared Kernel, 14 Orders (read-only), 07 Catalog (read-only)
- 20 Recommendation → 01 Shared Kernel, 07 Catalog, 14 Orders, 17 Reviews & Ratings
- 21 AI Assistant Seam → 01 Shared Kernel, 07 Catalog, 14 Orders, 17 Reviews & Ratings
- 22 Storefront Web → backend modules via API contracts (05–21)
- 23 Admin Web UI → backend modules via API contracts (05–21)
- 24 Seller → backend modules via API contracts (05–21)
- 03 Storage → referenced by modules needing file uploads (e.g. 07 Catalog images, 17 Reviews & Ratings media)

## 4. Dependency Directions

- 01 ← all other modules (Shared Kernel is at the bottom; depends on nothing).
- Business modules depend downward on Shared Kernel and, where required, on other business modules (always "upstream" domain modules depending on data-owning modules).
- No module depends on a downstream module for core domain logic.

## 5. Allowed and Forbidden Dependencies

Allowed:
- Any module → 01 Shared Kernel.
- Business module → another business module only to reference shared data contracts (not to bypass ownership).
- Frontend (22–24) → backend modules via contracts/API only.
- Module → Platform/Storage/Event Capture where cross-cutting concerns apply.

Forbidden:
- Shared Kernel → any other module (by design, Shared Kernel is dependency-free).
- Cart & Wishlist → Orders for ownership (Cart only hands off to Checkout).
- Checkout → Orders lifecycle ownership (Checkout creates orders; Orders owns lifecycle).
- Pricing & Promotions → Catalog ownership (reads product references only).
- Search → owning module's database directly (must use contracts/indexing).
- Analytics → owning operational data (read-only aggregated views only).
- AI Assistant Seam → business-data ownership (integrates via contracts).
- Cross-module direct database access (forbidden).

## 6. Dependency Matrix

Rows depend on columns (● = direct dependency):

```
            01  02  03  04  05  06  07  08  09  10  11  12  13  14  15  16  17  18  19  20  21  22  23  24
01 SK      -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
02 Platform -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
03 Storage -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
04 EventCap -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
05 Users   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
06 Auth    ●   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
07 Catalog ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
08 Pricing ●   -   -   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
09 Search  ●   -   -   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
10 Inventory●  -   -   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
11 CartWL  ●   -   -   -   ●   -   ●   ●   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -
12 Coupons ●   -   -   -   -   -   -   ●   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -
13 Checkout●   -   -   -   ●   -   ●   -   -   ●   ●   ●   ●   -   -   -   -   -   -   -   -   -   -   -
14 Orders  ●   -   -   -   ●   -   ●   -   -   ●   -   ●   -   -   ●   -   -   -   -   -   -   -   -   -
15 Payments●   -   -   -   ●   -   -   -   -   -   -   -   -   ●   -   -   -   -   -   -   -   -   -   -
16 Notif   ●   -   -   -   -   -   -   -   -   -   -   -   ●   ●   -   -   -   -   -   -   -   -   -   -
17 Reviews ●   -   -   -   ●   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
18 AdminBO ●   -   -   -   ●   -   ●   -   -   -   -   -   -   ●   ●   -   -   -   -   -   -   -   -   -
19 Analytics●  -   -   -   -   -   ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
20 Rec     ●   -   -   -   -   -   ●   -   -   -   -   -   -   ●   -   -   ●   -   -   -   -   -   -   -
21 AI      ●   -   -   -   -   -   ●   -   -   -   -   -   -   ●   -   -   ●   -   -   -   -   -   -   -
22 Storefront  ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
23 AdminWebUI  ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
24 Seller    ●   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -   -
```

Legend: ● = direct dependency; - = none.

## 7. Mermaid Dependency Diagram

```mermaid
flowchart TB
    SK["01 Shared Kernel"]
    Users["05 Users, Roles & Addresses"]
    Auth["06 Auth"]
    Catalog["07 Catalog"]
    Pricing["08 Pricing & Promotions"]
    Inventory["10 Inventory"]
    Cart["11 Cart & Wishlist"]
    Coupons["12 Coupons"]
    Checkout["13 Checkout"]
    Orders["14 Orders"]
    Payments["15 Payments"]
    Notif["16 Notifications"]
    Reviews["17 Reviews & Ratings"]
    AdminBO["18 Admin Back Office"]
    Analytics["19 Analytics"]
    Rec["20 Recommendation"]
    AI["21 AI Assistant Seam"]

    SK -.-> Users
    SK -.-> Auth
    SK -.-> Catalog
    SK -.-> Pricing
    SK -.-> Inventory
    SK -.-> Cart
    SK -.-> Coupons
    SK -.-> Checkout
    SK -.-> Orders
    SK -.-> Payments
    SK -.-> Notif
    SK -.-> Reviews
    SK -.-> AdminBO
    SK -.-> Analytics
    SK -.-> Rec
    SK -.-> AI

    Auth --> Users
    Pricing --> Catalog
    Inventory --> Catalog
    Cart --> Users
    Cart --> Catalog
    Cart --> Inventory
    Cart --> Pricing
    Coupons --> Pricing
    Checkout --> Users
    Checkout --> Catalog
    Checkout --> Inventory
    Checkout --> Cart
    Checkout --> Coupons
    Checkout --> Orders
    Checkout --> Payments
    Orders --> Users
    Orders --> Catalog
    Orders --> Inventory
    Orders --> Coupons
    Orders --> Payments
    Notif --> Orders
    Notif --> Checkout
    Reviews --> Users
    Reviews --> Catalog
    AdminBO --> Users
    AdminBO --> Catalog
    AdminBO --> Orders
    AdminBO --> Payments
    Analytics --> Orders
    Analytics --> Catalog
    Rec --> Catalog
    Rec --> Orders
    Rec --> Reviews
    AI --> Catalog
    AI --> Orders
    AI --> Reviews
```

## 8. Circular Dependency Analysis

Reviewing the proposed dependency graph:

- No module depends on a module that transitively depends back on it.
- The clearest potential cycle candidates were checked:
  - Checkout → Orders → Payments → Orders (Orders depends on Payments for linkage; Payments does not depend on Orders for ownership — it only links). No cycle.
  - Pricing & Promotions → Catalog; Catalog does not depend on Pricing. No cycle.
  - Cart → Inventory → Catalog; Catalog does not depend on Cart. No cycle.
- Therefore **no circular dependencies** exist in the proposed graph.

**Open question**: Whether Checkout should depend on Orders at all, or only emit an event for Orders to create itself — this is documented as an assumption to validate during implementation (see module HLDs).

## 9. Open Questions

- Exact project-per-module layout to enforce dependencies via MSBuild references.
- Whether module-to-module calls are in-process or cross-service.
- The precise set of data each module shares (DTOs) vs. keeps private.
