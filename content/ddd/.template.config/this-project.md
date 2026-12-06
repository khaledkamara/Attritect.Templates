## This project

Created from the Attritect DDD template: a pure domain model that the engine drives through domain adapters.

| | |
|---|---|
| Domain project (aggregates, domain events, `DomainException`) | `src/AttritectApp.Domain`: references **nothing**, not even Attritect |
| Application project (page models, domain adapters, event handlers, resources) | `src/AttritectApp.Application`: strict mode, `Attritect.Abstractions` only |
| Infrastructure project (DbContext, configurations, migrations) | `src/AttritectApp.Infrastructure` |
| Web/API project (composition root) | `src/AttritectApp.Web` |
| Tests | `tests/AttritectApp.Tests` (API, on SQLite) and `tests/AttritectApp.ArchitectureTests` (layer rules) |
| Tenant key | none: a single-tenant app (no `UseMultiTenancy`), so ignore the `Tenancy` rules until you add tenants |
| Translations | `src/AttritectApp.Application/Localization/SharedResource.ar.resx` (English is the fallback) |
| Schema changes | EF Core migrations in the Infrastructure project (README); until the first one, development creates the tables from the model |
| Custom data access | none yet; custom code must check permissions itself (see below) |
| Who the host is | no host role configured |
| Sign-in | `src/AttritectApp.Web/Security/DevelopmentSignIn.cs`, development only: replace with real authentication |
| Build and test | `dotnet build` while working; `dotnet test` once at the end |

**DDD rules for this project (they win over the generic skills):**

- Entities have private setters and change only through their methods. Never add public setters to make the engine
  work: give the page a domain adapter (`ICrudDomainAdapter<TModel, TEntity>`, see `ProductAdapter`) instead.
- Business rules live in the domain (methods that throw `DomainException`, answered as 422), not in page events.
  Page events are for application concerns only.
- Raise domain events with `Raise(...)` in the aggregate; handle them with `ICrudEventHandler<TEvent>` in Application.
- Keep Application strict: no `Attritect.Core`. Every new aggregate gets an adapter.

