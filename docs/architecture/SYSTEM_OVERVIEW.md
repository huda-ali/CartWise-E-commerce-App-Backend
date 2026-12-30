# CartWise System Overview

## 1. Project Purpose and Business Domain

CartWise is a cross-module e-commerce system. The repository currently contains only the **Cartwise.SharedKernel** project (plus its xUnit test project); no business module is implemented yet. This HLD is the architectural foundation for all 24 modules.

The business domain implied by the module list:

- A marketplace where customers browse catalog products, manage carts and wishlists, check out, and pay for orders.
- Users with roles, home addresses, and authentication.
- Sellers listing products, plus an admin back office for moderation.
- Search over catalog content, inventory tracking of stock, pricing and promotional rules, coupons, reviews and ratings.
- Platform-level concerns (platform & DevOps), storage abstraction (file/object storage), event capture, notifications, analytics, and an AI assistant seam.

## 2. Main System Capabilities

- Unified identity and authorization across all modules via the Shared Kernel policy contract.
- Deterministic, testable time via `IClock`.
- Currency-safe monetary arithmetic via `Currency` and `Money`.
- Typed identifiers (`Id<T>`), validated idempotency keys, expected-failure results (`Result`/`Error`), pagination, and a transactional outbox pattern for reliable event delivery.
- Domain event publication contract (`IDomainEvent` / `IEventPublisher`).
- Module isolation with explicit dependency rules (see [MODULE_DEPENDENCIES.md](MODULE_DEPENDENCIES.md)).

## 3. System Boundaries

- **Inside the system**: the 24 listed modules and their direct dependencies.
- **Outside the system**: the underlying storage/database infrastructure (not yet chosen), file/object storage providers (module "Storage"), external payment gateways and notification channels (to be integrated by Payments and Notifications), and the frontend hosts (Storefront Web, Admin Web UI, Seller — thin clients over backend APIs).

Modules communicate through defined contracts (Shared Kernel abstractions and proposed REST/async interfaces). No module is permitted to bypass Shared Kernel contracts for shared concerns.

## 4. Main Actors and External Systems

Actors:

- **Customer / buyer** (front-end: Storefront Web)
- **Seller** (front-end: Seller, backend: Catalog/Listings)
- **Administrator** (front-end: Admin Web UI, backend: Admin Back Office)
- **System** (modules, Platform & DevOps, event capture)

External systems:

- Database / persistence layer (storage; provider not yet chosen)
- Object/file storage provider (Storage module)
- Payment gateway (Payments module)
- Notification gateway / channels (Notifications module)
- Search infrastructure (Search module may index via its own components)

## 5. Overall Architecture Diagram

```mermaid
flowchart TB
    subgraph Clients
        WebStore["Storefront Web (22)"]
        WebAdmin["Admin Web UI (23)"]
        SellerUI["Seller (24)"]
    end
    subgraph BackendModules
        SharedKernel["Shared Kernel (01)"]
        Platform["Platform & DevOps (02)"]
        Storage["Storage (03)"]
        EventCapture["Event Capture (04)"]
        Users["Users, Roles & Addresses (05)"]
        Auth["Auth (06)"]
        Catalog["Catalog (07)"]
        Pricing["Pricing & Promotions (08)"]
        Search["Search (09)"]
        Inventory["Inventory (10)"]
        CartWL["Cart & Wishlist (11)"]
        Coupons["Coupons (12)"]
        Checkout["Checkout (13)"]
        Orders["Orders (14)"]
        Payments["Payments (15)"]
        Notifications["Notifications (16)"]
        Reviews["Reviews & Ratings (17)"]
        AdminBO["Admin Back Office (18)"]
        Analytics["Analytics (19)"]
        Recommendation["Recommendation (20)"]
        AISeam["AI Assistant Seam (21)"]
    end
    subgraph External
        DB[("Persistence (Storage provider)")]
        ObjectStore[("Object/File storage")]
        PaymentGW["Payment gateway"]
        NotifGW["Notification gateway"]
    end
    SharedKernel -.-> Platform
    EventCapture -.-> BackendModules
    Users <-.-> Auth
    Auth -.-> Policy
    Catalog --> Pricing
    Catalog --> Inventory
    CartWL --> Checkout
    Checkout --> Orders
    Orders --> Payments
    Orders --> Coupons
    Analytics -.-> Orders
    Recommendation -.-> Orders
    Reviews -.-> Catalog
```

Note: `Policy` is the Shared Kernel `IPolicyService` implementation host (authorization decisions), injected into module authorization checks. The diagram above is indicative; exact edges are defined in [SYSTEM_ARCHITECTURE.md](SYSTEM_ARCHITECTURE.md) and [MODULE_DEPENDENCIES.md](MODULE_DEPENDENCIES.md).

## 6. Technology Overview (based on actual project evidence)

- **Language/runtime**: C# / .NET 10 (`net10.0`), `LangVersion latest`, nullable and implicit usings enabled (from `Directory.Build.props` and project files).
- **Shared Kernel style**: record structs, checked arithmetic, immutable value objects, result pattern for expected failures.
- **Testing**: c# `xunit` 2.9.3, `FsCheck.Xunit` 3.3.2 (property-based), `Microsoft.NET.Test.Sdk` 17.14.1, `coverlet.collector` 6.0.4 (from test project file).
- **No external NuGet dependencies for the Shared Kernel** — it is framework-free.
- **Build**: Visual Studio solution `Cartwise.sln` with projects: `Cartwise.SharedKernel` and `Cartwise.SharedKernel.Tests`.

## 7. Conventions Observed in Shared Kernel (evidence-based)

- All Shared Kernel types live in namespace `Cartwise.SharedKernel`.
- Value objects are `readonly record struct` (or sealed record).
- Expected failures are modeled with `Result`/`Result<T>` and `Error`/`ErrorType`, not exceptions.
- Money arithmetic is integer-based (minor units) with currency-mismatch guards and `checked` overflow.
- Identifiers are `Id<T>` (GUID-based; v7-style generator available via `Id<T>.New()`).
- Pagination uses `PageRequest` / `PageResult<T>`.
- Time is abstracted via `IClock` with a `SystemClock` implementation.
- Event publishing goes through `IEventPublisher` and domain events implement `IDomainEvent`.
- Authorization asks policy questions via `IPolicyService.Can(user, action, resource)`.
- Outbox persistence is behind `IOutbox` with `OutboxMessage`.

## 8. Open Questions

- The persistence provider (SQL/NoSQL/ORM) is not yet chosen; Storage module design is pending.
- The exact set of domain events per module is not yet specified.
- API style (REST vs. gRPC vs. message-based) is undecided beyond the presence of the async event/outbox contracts.
- Module project layout in the solution is not yet defined (single solution vs. per-module projects).
