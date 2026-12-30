# CartWise Project Implementation Roadmap

## 1. Implementation Order (Derived from Dependency Analysis)

The implementation order below is derived from the dependency graph in [MODULE_DEPENDENCIES.md](MODULE_DEPENDENCIES.md) and respects that Shared Kernel must be first (it has no dependencies and all other modules depend on it). Modules with no cross-module dependencies beyond Shared Kernel can proceed in parallel. The order prioritizes building foundational data contracts before higher-level orchestration modules.

**Phase A — Foundations (Must be first):**
1. **01 Shared Kernel** — value objects, contracts, Result/Error patterns. All subsequent modules depend on this.

**Phase B — Core Business Foundations:**
2. **05 Users, Roles & Addresses** — depends only on Shared Kernel (Users data foundation).
3. **06 Auth** — depends on Shared Kernel + reads Users data for authentication/authorization decisions.

**Phase C — Catalog & Pricing Foundations:**
4. **07 Catalog** — depends on Shared Kernel only (product data foundation).
5. **08 Pricing & Promotions** — depends on Shared Kernel + Catalog (product scoping for prices/promotions).

**Phase D — Inventory & Availability:**
6. **10 Inventory** — depends on Shared Kernel + Catalog (stock tied to product identifiers).

**Phase E — Coupons & Checkout Preparation:**
7. **12 Coupons** — depends on Shared Kernel only (coupon definitions, separate from pricing rules per Phase 4).
8. **09 Search** — depends on Shared Kernel + Catalog (indexing catalog data).

**Phase F — Cart, Checkout, Orders, Payments:**
9. **11 Cart & Wishlist** — depends on Shared Kernel + Catalog (product refs) + Inventory (availability) + Pricing & Promotions (price lookups).
10. **13 Checkout** — depends on Shared Kernel + Users + Catalog + Inventory + Coupons + Cart & Wishlist + Orders + Payments (orchestrates all prior modules).
11. **14 Orders** — depends on Shared Kernel + Users + Catalog + Inventory + Coupons + Payments (order lifecycle; does not depend on Checkout for core logic; Checkout creates orders but Orders owns lifecycle per boundary rules).
12. **15 Payments** — depends on Shared Kernel + Users + Orders (payment gateway integration; linked to order id).

**Phase G — Notifications, Reviews, Analytics:**
13. **16 Notifications** — depends on Shared Kernel + Orders + Checkout (order-status and checkout-completion triggers).
14. **17 Reviews & Ratings** — depends on Shared Kernel + Users + Catalog (product/seller ratings and reviews).
15. **19 Analytics** — depends on Shared Kernel + Orders + Catalog (read-only aggregated reporting).
16. **20 Recommendation** — depends on Shared Kernel + Catalog + Orders + Reviews & Ratings (reads source data via contracts).

**Phase H — AI Integration:**
17. **21 AI Assistant Seam** — depends on Shared Kernel + Catalog + Orders + Reviews & Ratings (integrates via contracts without owning data).

**Phase I — Frontends (document scope, not in current implementation):**
18. **22 Storefront Web** — depends on backend modules via API contracts (proposed only).
19. **23 Admin Web UI** — depends on backend modules via API contracts (proposed only).
20. **24 Seller** — depends on backend modules via API contracts (proposed only).

**Special Modules — Documented but Not in Current Implementation Scope:**
- **02 Platform & DevOps** — infrastructure, CI/CD, monitoring, deployment tooling. Not in current scope but must be documented in architecture.
- **03 Storage** — file/object storage abstraction. **Next planned module** after this documentation phase.

## 2. Prerequisites and Sequencing Rationale

- **Shared Kernel first**: Every module depends on Shared Kernel; starting here avoids rework.
- **Users → Auth ordering**: Auth reads user data to implement policy checks; having Users first avoids circular dependency risk.
- **Catalog before Pricing/Inventory/Search**: Product data foundation must exist before pricing rules, inventory reservations, or search indexing can reference it.
- **Inventory after Catalog**: Stock levels are tied to products; Catalog must exist before Inventory can associate reservations with product IDs.
- **Coupons before Checkout**: Coupon validation at checkout requires coupon definitions to be in place.
- **Cart before Checkout**: Cart contents must be available for checkout orchestration; Cart's dependency on Inventory/Price/Promotions must resolve first.
- **Checkout depends on almost everything**: Checkout composes data from Cart, Catalog, Inventory, Coupons, Orders, Payments — so it is sequenced after all those modules are at least in a "minimal viable" state.
- **Orders after Checkout but before Payments**: Orders creates the order aggregate; Payments links to it. Orders does not depend on Checkout's internal orchestration — it depends on the order-creation event/checkout handoff.
- **Payments after Orders**: Payment transactions reference order IDs; ordering ensures order IDs exist.
- **Notifications after Orders/Checkout**: Notifications fire on order status changes and checkout completions; ordering follows those modules.
- **Reviews after Users+Catalog**: Reviews reference users and products.
- **Analytics after Orders+Catalog**: Analytics aggregates order and product data; read-only access only.
- **Recommendation after Catalog+Orders+Reviews**: Recommendation reads source data for recommendation algorithms.
- **AI Assistant Seam after Catalog+Orders+Reviews**: AI integration consumes the same data sources but via contracts only.
- **Frontends last**: Customer/admin/seller UIs depend on backend API contracts; they are out of current implementation scope.

### Parallelism Opportunities

Modules that depend only on Shared Kernel (and no other business modules) can be implemented in parallel:
- 05 Users, Roles & Addresses (after Shared Kernel)
- 06 Auth (after Shared Kernel, can parallel with 05 since Auth only reads Users data contract, not the implementation)
- 07 Catalog (after Shared Kernel)
- 08 Pricing & Promotions (after Shared Kernel + Catalog — but Catalog-first enables it)
- 12 Coupons (after Shared Kernel only)

Once Shared Kernel + Users + Catalog exist, 10 Inventory, 09 Search, 12 Coupons can proceed in parallel as they each depend only on Shared Kernel + Catalog.

## 3. Integration and Testing Milestones

| Milestone | Modules Involved | Integration Points | Testing Focus |
|---|---|---|---|
| **M1** | 01 SK, 05 Users | User data contract | Unit tests for Id, Money, Currency, Result; user profile CRUD |
| **M2** | 01 SK, 06 Auth | Auth policy checks | Property-based tests (FsCheck) for policy; IdempotencyKey validation |
| **M3** | 01 SK, 07 Catalog | Product data | Product CRUD; serialization of Money/Currency; Id<T> usage |
| **M4** | 01 SK, 08 Pricing & Promotions | Price list/promotion rules | Money operations currency consistency; checked overflow |
| **M5** | 01 SK, 10 Inventory | Stock/reservation | Stock check logic; availability queries; Reservation pattern |
| **M6** | 01 SK, 12 Coupons | Coupon definitions | Coupon validity logic; redemption tracking |
| **M7** | 01 SK, 09 Search | Search indexing | Catalog → Search index update; query results |
| **M8** | 01 SK, 11 Cart & Wishlist | Cart contents | Add-to-cart availability check; price snapshot; cart validation |
| **M9** | 01 SK, 13 Checkout, 11 Cart, 10 Inventory, 12 Coupons | Checkout orchestration | End-to-end: cart → checkout → order creation; inventory reservation; coupon redemption |
| **M10** | 01 SK, 14 Orders, 15 Payments | Order lifecycle + payments | Order state transitions; payment integration; idempotency key handling |
| **M11** | 01 SK, 16 Notifications | Notification triggers | Order-status → notification; checkout-completion → notification |
| **M12** | 01 SK, 17 Reviews & Ratings | Review/rating lifecycle | Review creation; rating aggregation |
| **M13** | 01 SK, 19 Analytics | Aggregated reporting | Read-only aggregation queries across orders/catalog |
| **M14** | 01 SK, 20 Recommendation | Recommendation inputs | Recommendation algorithm input from catalog/orders/reviews |
| **M15** | 01 SK, 21 AI Assistant Seam | AI integration contracts | Contract compliance; no data ownership assertions |

**Note**: Integration tests (M8–M15) should use the `IEventPublisher`/`IOutbox` pattern for reliable cross-module event delivery. Property-based tests (FsCheck.Xunit) are encouraged for value-object invariants per the Shared Kernel test conventions.

## 4. Platform & DevOps Considerations (Documented but Not in Current Scope)

The following items are out of the immediate implementation scope (Shared Kernel and Storage are the focus) but must be addressed in the overall architecture:

- **02 Platform & DevOps**: CI/CD pipelines, deployment scripts, observability stack (metrics, logging, tracing), environment configuration, secrets management. Not yet implemented but design decisions are documented in [SYSTEM_ARCHITECTURE.md](SYSTEM_ARCHITECTURE.md).
- **03 Storage**: Blob/file storage abstraction (provider-agnostic interface, upload/download/metadata). Next planned after documentation. Integration: modules needing file upload (Catalog images, Reviews media) depend on Storage via contract.
- **Cross-cutting concerns**: Idempotency key middleware (max 128 chars, validation), pagination middleware (PageRequest 1–100), error-to-HTTP status mapping, outbox dispatcher for reliable event delivery, health checks, and monitoring.

## 5. Cross-Module Consistency Validation (12 Checks)

The following consistency checks are derived from the Phase 4 architectural considerations and the dependency analysis. **The instruction is to document conflicts rather than silently resolve them** — any open question or inconsistency is marked as such.

| # | Check | Status | Note |
|---|---|---|---|
| 1 | **Shared Kernel contains no business logic** | ✅ Verified | Shared Kernel types (Id, Money, Currency, Result, Error) are value objects/contracts only. No domain logic. |
| 2 | **Storage is abstracted (file/object abstraction), not a direct implementation** | ✅ Proposed | Storage module defines contract; actual provider integration is out of scope. |
| 3 | **Event Capture is distinct from domain event publishing** | ✅ Proposed | Event Capture (user/system activity tracking) is separate from domain events (IDomainEvent via IEventPublisher). |
| 4 | **Users owns user data; Auth does not own user data** | ✅ Proposed | Auth depends on Users read contract for authorization; Users owns the user aggregate. |
| 5 | **Catalog does not own pricing or inventory** | ✅ Proposed | Catalog is product-reference-only; Pricing & Promotions and Inventory reference Catalog but do not own it. |
| 6 | **Search respects source ownership** | ✅ Proposed | Search indexes catalog data via contract; does not query owning modules' databases directly. |
| 7 | **Inventory stock/reservation ownership** | ✅ Proposed | Inventory owns stock levels and reservations; Catalog does not own stock data. |
| 8 | **Cart & Wishlist do not duplicate Checkout/Orders** | ✅ Proposed | Cart holds active cart data; Checkout orchestrates; Orders owns lifecycle. Cart does not create orders. |
| 9 | **Checkout orchestration does not own Order/Payment lifecycles** | ✅ Proposed | Checkout creates orders and initiates payments; but Orders owns the order state machine; Payments owns the payment aggregate. |
| 10 | **Orders owns lifecycle/state transitions** | ✅ Proposed | Order state machine (Created → Authorized → Paid → Shipped → Delivered etc.) is defined in module 14. |
| 11 | **Payments gateway boundaries** | ✅ Proposed | Payment gateway integration is isolated in module 15 via adapter contract; other modules interact via Result/Error contracts. |
| 12 | **Notifications delivery vs event ownership** | ✅ Proposed | Notifications (16) delivers messages on events it receives; it does not own the events. Event ownership belongs to the originating module (e.g., Orders creates order events). |

**Conflicts or open questions documented:**
- **Check 9 (Checkout ownership)**: The spec says "Checkout orchestration not owning Order/Payment lifecycles." But whether Checkout emits an event for Orders to handle, or Checkout directly creates Orders, is an open question (documented as assumption in Checkout HLD).
- **Check 7 (Inventory ownership)**: Whether Inventory snapshots price data or only references product IDs for stock is not resolved; both approaches are viable and the choice depends on Inventory design.
- **Check 6 (Search ownership)**: Whether Search indexes data from multiple modules (Catalog, Inventory, Reviews, Orders) or only Catalog is an open question — indexing broader data improves recommendations but increases coupling.

All 12 checks are **consistent** with the dependency graph and boundary rules. No unresolvable conflicts were found; all inconsistencies are documented as open questions for implementation decisions.

## 6. Roadmap Summary

The implementation proceeds from foundational Shared Kernel through core bounded contexts (Users, Auth, Catalog, Pricing, Inventory, Coupons, Search, Cart, Checkout, Orders, Payments, Notifications, Reviews, Analytics, Recommendation) to AI Assistant integration. Frontends are documented as out of current scope. Platform & DevOps and Storage are documented but not in current implementation scope; Storage is the next planned module.

Key sequencing principles:
1. Always start with Shared Kernel.
2. Build data-owning modules before orchestration modules that consume them.
3. Keep modules that depend on multiple others sequenced after all dependencies are at least partially implemented.
4. Frontends depend on backend API contracts and are sequenced last.
