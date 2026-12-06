# AttritectApp

A Clean Architecture solution on [Attritect](https://github.com/khaledkamara/Attritect): describe a model with attributes and get the full CRUD API.

| Project | Holds | May use |
|---|---|---|
| `src/AttritectApp.Domain` | Entities | `Attritect.Contracts` only |
| `src/AttritectApp.Application` | Page models (`[CrudPage]`), page events, translations | Domain, `Attritect.Abstractions` |
| `src/AttritectApp.Infrastructure` | DbContext, EF configurations, migrations | Application, EF Core |
| `src/AttritectApp.Web` | The HTTP API: wiring, sign-in | everything |

`tests/AttritectApp.ArchitectureTests` fail the build when a layer uses something it must not.

## Run it

```powershell
dotnet run --project src/AttritectApp.Web
```

<!--#if (empty) -->
Then open http://localhost:5280/api/crud/pages (the pages; none yet, add the first one below) and
`/openapi/v1.json`.
<!--#else -->
Then open http://localhost:5280/api/crud/pages (the pages), `/api/crud/products?sort=name:asc` and
`/openapi/v1.json`.
<!--#endif --> In Development the database is created on first run and every request is signed in as a
developer with every permission (`Security/DevelopmentSignIn.cs`): **replace that with real authentication before
going live.**

<!--#if (tenancy) -->
### Multi-tenancy

<!--#if (empty) -->
This is a multi-tenant app: every entity with a `TenantId` belongs to a tenant, and the engine filters, stamps and
checks the tenant on every read and write.
<!--#else -->
This is a multi-tenant app: Categories and Products belong to a tenant (they have `TenantId`), and the engine
filters, stamps and checks the tenant on every read and write.
<!--#endif --> Development creates two demo tenants (ids 1 and 2).
The development sign-in picks the caller from the `X-Tenant` header:

```powershell
<!--#if (!empty) -->
# A user of tenant 1 adds a category; a user of tenant 2 doesn't see it
Invoke-RestMethod -Method Post http://localhost:5280/api/crud/categories -Headers @{ "X-Tenant" = "1" } -ContentType application/json -Body '{"name":"Tools"}'
Invoke-RestMethod http://localhost:5280/api/crud/categories -Headers @{ "X-Tenant" = "2" }
<!--#endif -->

# No header: the host (role "admin"), who manages tenants
Invoke-RestMethod -Method Post http://localhost:5280/api/crud/tenants -ContentType application/json -Body '{"name":"Acme"}'
```

<!--#if (empty) -->
`tests/AttritectApp.Tests/TenancyTests.cs` checks the Tenants page and has `AssertIsolatedAsync`, the leak test
for one page. For every new tenant-owned entity: add `public int TenantId { get; set; }`, a foreign key to `Tenant`,
unique indexes that start with `TenantId`, and a test that calls `AssertIsolatedAsync` for its page.
<!--#else -->
`tests/AttritectApp.Tests/TenancyTests.cs` proves the isolation (lists, search, get, update, delete, links,
unique names, the Tenants page). For every new tenant-owned entity: add `public int TenantId { get; set; }`, a
foreign key to `Tenant`, unique indexes that start with `TenantId`, and the same checks in that test.
<!--#endif -->

In production, your sign-in issues a `tenant_id` claim per tenant the user belongs to (several: the `X-Tenant`
header picks the active one; one the user doesn't belong to is a 403) and the `admin` role to the host's staff.

<!--#endif -->
```powershell
dotnet test
```

The tests run the real app on a throwaway SQLite file, whatever database you chose.

## Migrations

Until you add one, development creates the tables from the model. To start using migrations:

```powershell
dotnet tool restore
dotnet ef migrations add Initial --project src/AttritectApp.Infrastructure --startup-project src/AttritectApp.Web
```

Delete the development database once (it was created without migrations); from then on startup applies migrations
in development. Production applies them in the deploy step (`dotnet ef database update` or a migration bundle).

## Add a page

```powershell
<!--#if (empty) -->
dotnet new attritect-page -n Supplier -o src/AttritectApp.Application/Purchasing --entity-namespace AttritectApp.Domain.Purchasing
<!--#else -->
dotnet new attritect-page -n Supplier -o src/AttritectApp.Application/Catalog --entity-namespace AttritectApp.Domain.Catalog
<!--#endif -->
```

Or ask your AI assistant: this solution includes the Attritect AI kit (`AGENTS.md` and `.claude/skills/`), whose
`attritect-add-feature` skill adds a complete feature (entity, configuration, page, rules, translations, tests).

## Learn more

[Attritect documentation](https://github.com/khaledkamara/Attritect/tree/main/docs)
