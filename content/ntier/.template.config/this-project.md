## This project

Created from the Attritect N-tier template: each tier uses only the tier below it (Web → Business → Data).

| | |
|---|---|
| Data tier (entities, DbContext, configurations, migrations) | `src/AttritectApp.Data` |
| Business tier (page models, page events = business rules, resources) | `src/AttritectApp.Business` |
| Presentation tier (HTTP API, composition root) | `src/AttritectApp.Web` |
| Tests | `tests/AttritectApp.Tests` (API, on SQLite) and `tests/AttritectApp.LayerTests` (tier rules) |
| Tenant key | none: a single-tenant app (no `UseMultiTenancy`), so ignore the `Tenancy` rules until you add tenants |
| Translations | `src/AttritectApp.Business/Localization/SharedResource.ar.resx` (English is the fallback) |
| Schema changes | EF Core migrations in the Data project (README); until the first one, development creates the tables from the model |
| Custom data access | none yet; custom code must check permissions itself (see below) |
| Who the host is | no host role configured |
| Sign-in | `src/AttritectApp.Web/Security/DevelopmentSignIn.cs`, development only: replace with real authentication |
| Build and test | `dotnet build` while working; `dotnet test` once at the end |

Where the generic skills say Domain / Application / Infrastructure, read: entities → Data, page models and rules →
Business, DbContext and migrations → Data, wiring → Web.

