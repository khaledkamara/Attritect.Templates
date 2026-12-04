## This project

Created from the Attritect Clean Architecture template.

| | |
|---|---|
| Domain project (entities) | `src/AttritectApp.Domain` |
| Application project (page models, events, resources) | `src/AttritectApp.Application` |
| Infrastructure project (DbContext, configurations, migrations) | `src/AttritectApp.Infrastructure` |
| Web/API project (composition root) | `src/AttritectApp.Web` |
| Tests | `tests/AttritectApp.Tests` (API, on SQLite) and `tests/AttritectApp.ArchitectureTests` (layer rules) |
| Tenant key | none: a single-tenant app (no `UseMultiTenancy`), so ignore the `Tenancy` rules until you add tenants |
| Translations | `src/AttritectApp.Application/Localization/SharedResource.ar.resx` (English is the fallback) |
| Schema changes | EF Core migrations in the Infrastructure project (README); until the first one, development creates the tables from the model |
| Custom data access | none yet; custom code must check permissions itself (see below) |
| Who the host is | no host role configured |
| Sign-in | `src/AttritectApp.Web/Security/DevelopmentSignIn.cs`, development only: replace with real authentication |
| Build and test | `dotnet build` then `dotnet test` |

