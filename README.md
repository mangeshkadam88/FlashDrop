# FlashDrop

Demo microservices app: a limited-inventory flash-sale platform (sneaker/electronics
"drop" events). Built to demonstrate Clean Architecture, SOLID, and an Azure
microservices architecture (API Management gateway, Container Apps, Service Bus,
Azure Functions, Azure DevOps CI/CD) under a realistic traffic-spike scenario.

## Why this shape

- **Client traffic (sync, north-south)**: shopper -> API Management (throttling,
  routing) -> CatalogService / OrderService (HTTP).
- **Service-to-service (async, east-west)**: OrderService publishes
  `OrderPlacedIntegrationEvent` to Service Bus. It never calls InventoryService
  directly - this is what keeps the checkout endpoint responsive during a spike.
- **Burst absorption**: `FlashDrop.ReservationWorker` (Azure Function, Service Bus
  trigger) drains the queue and calls the *same* `ReserveStockHandler` that
  InventoryService.Api uses for its sync endpoint - no duplicated business logic.
- **Oversell prevention**: `StockItem.TryReserve` plus EF Core `rowversion`
  optimistic concurrency - the actual mechanism that stops two shoppers from both
  getting the last unit.
- **Expired holds**: a timer-triggered Function releases reservations that were
  never confirmed, so sold-out stock comes back automatically.

## Structure

```
src/
  BuildingBlocks/              # shared CONTRACTS only - never business logic
    EventBus.Abstractions/     # IEventBus, IntegrationEvent base type
    IntegrationEvents.Contracts/  # event DTOs shared across services
  Services/
    CatalogService/            # Domain / Application / Infrastructure / Api
    InventoryService/          # same layering - the reservation logic lives here
    OrderService/               # same layering - publishes OrderPlaced async
  Functions/
    FlashDrop.ReservationWorker/  # queue trigger + timer trigger
infra/
  main.bicep                   # composes the modules below
  modules/
    monitoring.bicep           # Log Analytics + Application Insights
    servicebus.bicep           # topic + subscription for integration events
    containerapps.bicep        # ACR, SQL, Container Apps environment + 3 apps
    functionapp.bicep          # Consumption-plan Function App
    apim.bicep                 # gateway + the rate-limit policy for the demo
azure-pipelines/
  service-pipeline-template.yml  # reusable build/test/containerize/deploy stages
  catalog-service-pipeline.yml   # per-service pipelines just parameterize it
  inventory-service-pipeline.yml
  order-service-pipeline.yml
  infra-pipeline.yml
```

## Getting it running (once you have the .NET 8 SDK locally)

```bash
dotnet restore FlashDrop.sln
dotnet build FlashDrop.sln

# infra (first time - creates the resource group yourself beforehand)
az deployment group create -g flashdrop-dev-rg -f infra/main.bicep -p infra/main.parameters.json

# each service, locally, against local SQL/Service Bus emulator or dev Azure resources
dotnet run --project src/Services/CatalogService/CatalogService.Api
dotnet run --project src/Services/InventoryService/InventoryService.Api
dotnet run --project src/Services/OrderService/OrderService.Api
func start --script-root src/Functions/FlashDrop.ReservationWorker   # requires Azure Functions Core Tools
```

## Still to add before the demo

- EF Core migrations for each DbContext (`dotnet ef migrations add Initial`)
- A minimal frontend (React/Blazor) with SignalR for the live stock countdown
- Azure Load Testing config to simulate the spike
- Real DbUpdateConcurrencyException retry loop in `ReserveStockHandler` (currently
  the concurrency token is wired up in EF Core, but the handler doesn't yet retry
  on a lost race - add 2-3 retries with jitter before returning a hard failure)

See the full day-by-day build plan and architecture discussion earlier in this
conversation for the sequencing.

## CQRS (added on top of Clean Architecture)

Following Microsoft's eShopOnWeb / "Architect Modern Web Applications" guidance,
the Application layer in InventoryService and OrderService is now split into:

- `Commands/` - write operations (`ReserveStockCommand`, `PlaceOrderCommand`,
  `ReleaseExpiredReservationsCommand`), each with exactly one handler, going
  through the domain model's business rules (`StockItem.TryReserve`, etc).
- `Queries/` - read operations (`GetStockAvailabilityQuery`, `GetOrderByIdQuery`),
  each returning a purpose-built DTO and free to bypass the aggregate entirely
  (see `StockItemRepository.GetAvailabilityAsync` - a plain `AsNoTracking`
  projection, not a hydrated `StockItem`).
- `IDispatcher` (`FlashDrop.Cqrs.Abstractions`) - what the Api layer and the
  Azure Function both depend on. Neither knows the concrete handler type;
  they just `Send()` a command or query. This is a small, dependency-free
  stand-in for MediatR (which moved to a commercial license for larger teams
  in 2025) - same mechanics, no external package.

The payoff of pairing this with Clean Architecture: `InventoryService.Api`'s
sync `/reserve` endpoint and the `ReservationWorker` Function's queue trigger
both call `dispatcher.Send(new ReserveStockCommand(...))` - **the exact same
handler**, so there is zero duplicated business logic between the synchronous
demo path and the asynchronous burst-absorbing path.

## EF Core migrations

Each service has a hand-authored `InitialCreate` migration under
`*.Infrastructure/Persistence/Migrations/`, matching the entity configuration
in that service's `DbContext.OnModelCreating`. They were authored this way
because the sandbox this repo was scaffolded in has no network access to
nuget.org - so `dotnet ef migrations add` couldn't run there. The Domain and
Application layers (where the entity shapes and business logic actually live)
were compiled and verified locally; the Infrastructure/EF Core layer could not
be, since the SqlServer provider package isn't available offline.

**Before you rely on these for real**, run this once you have normal NuGet
access, to have EF's own tooling confirm (or regenerate) them against the
actual compiled model:

```bash
./scripts/apply-migrations.sh
```

Then apply them to a real database per service:

```bash
dotnet ef database update --project src/Services/CatalogService/CatalogService.Infrastructure --startup-project src/Services/CatalogService/CatalogService.Api --context CatalogDbContext
dotnet ef database update --project src/Services/InventoryService/InventoryService.Infrastructure --startup-project src/Services/InventoryService/InventoryService.Api --context InventoryDbContext
dotnet ef database update --project src/Services/OrderService/OrderService.Infrastructure --startup-project src/Services/OrderService/OrderService.Api --context OrderDbContext
```

Each migration creates:
- **CatalogDb**: `Drops` table, indexed on `StartsAtUtc` (backs the upcoming-drops query).
- **InventoryDb**: `StockItems` (with the `RowVersion` concurrency token that
  actually prevents overselling) and `Reservations`, indexed on
  `(Confirmed, ExpiresAtUtc)` for the timer-triggered expiry sweep.
- **OrderDb**: `Orders`, indexed on `CustomerId`.
