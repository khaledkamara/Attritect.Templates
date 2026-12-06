## This project

<!--#if (empty) -->
Created from the Attritect Clean Architecture template, without the sample pages (`--empty`).
<!--#else -->
Created from the Attritect Clean Architecture template.
<!--#endif -->

| | |
|---|---|
| Domain project (entities) | `src/AttritectApp.Domain` |
| Application project (page models, events, resources) | `src/AttritectApp.Application` |
| Infrastructure project (DbContext, configurations, migrations) | `src/AttritectApp.Infrastructure` |
| Web/API project (composition root) | `src/AttritectApp.Web` |
| Tests | `tests/AttritectApp.Tests` (API, on SQLite) and `tests/AttritectApp.ArchitectureTests` (layer rules) |
<!--#if (tenancy) -->
| Tenant key | `int`, property `TenantId` (`UseMultiTenancy<int>()` in Program.cs); `Tenant` entity in `src/AttritectApp.Domain/Tenancy` |
<!--#if (empty) -->
| Tenant data | every entity with `TenantId`: the engine filters, stamps and checks it. New tenant-owned entities get `public int TenantId { get; set; }`, a foreign key to `Tenant` and per-tenant unique indexes (`new { x.TenantId, x.Name }`) |
| Tenant isolation test | `tests/AttritectApp.Tests/TenancyTests.cs`: for every new tenant-owned page add `[Fact] public Task Xs_are_isolated() => AssertIsolatedAsync("xs", new { ... });` and a test that a lookup to another tenant's row is a 400 |
<!--#else -->
| Tenant data | every entity with `TenantId` (Category, Product): the engine filters, stamps and checks it. New tenant-owned entities get `public int TenantId { get; set; }`, a foreign key to `Tenant` and per-tenant unique indexes (`new { x.TenantId, x.Name }`) |
| Tenant isolation test | `tests/AttritectApp.Tests/TenancyTests.cs`: extend it for every new tenant-owned page |
<!--#endif -->
<!--#else -->
| Tenant key | none: a single-tenant app (no `UseMultiTenancy`), so ignore the `Tenancy` rules until you add tenants |
<!--#endif -->
| Translations | `src/AttritectApp.Application/Localization/SharedResource.ar.resx` (English is the fallback) |
| Schema changes | EF Core migrations in the Infrastructure project (README); until the first one, development creates the tables from the model |
| Custom data access | none yet; custom code must check permissions itself (see below) |
<!--#if (tenancy) -->
| Who the host is | role `admin` (`AddHttpApi(o => o.HostRole = "admin")`): manages the Tenants page, sees every tenant |
<!--#else -->
| Who the host is | no host role configured |
<!--#endif -->
<!--#if (tenancy) -->
| Sign-in | `src/AttritectApp.Web/Security/DevelopmentSignIn.cs`, development only: header `X-Tenant: 1` = a user of tenant 1, no header = the host. Replace with real authentication that issues `tenant_id` and `permission` claims |
<!--#else -->
| Sign-in | `src/AttritectApp.Web/Security/DevelopmentSignIn.cs`, development only: replace with real authentication |
<!--#endif -->
| Build and test | `dotnet build` while working; `dotnet test` once at the end |

