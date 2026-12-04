# AttritectApp

A domain-driven design solution on [Attritect](https://github.com/khaledkamara/Attritect). The domain model is plain C# that keeps its own rules; the engine drives it through domain adapters, so you still get the full CRUD API from attributes.

| Project | Holds | May use |
|---|---|---|
| `src/AttritectApp.Domain` | Aggregates (`Product`, `Category`), domain events, `DomainException` | nothing |
| `src/AttritectApp.Application` | Page models, domain adapters (`ProductAdapter`), event handlers, translations | Domain, `Attritect.Abstractions` only |
| `src/AttritectApp.Infrastructure` | DbContext, EF configurations, migrations | Application, EF Core |
| `src/AttritectApp.Web` | The HTTP API: wiring, sign-in, `DomainException` → 422 | everything |

How it fits together: a request is validated by the page model, then `ProductAdapter` calls `Product.Create`,
`ChangePrice`, `ChangeStatus`... which throw `DomainException` (422) when a rule is broken and raise domain events
(`ProductDiscontinued`) that the engine dispatches to handlers such as `ProductDiscontinuedHandler` after the save.

## Run it

```powershell
dotnet run --project src/AttritectApp.Web
```

Then open http://localhost:5280/api/crud/pages (the pages), `/api/crud/products?sort=name:asc` and
`/openapi/v1.json`. In Development the database is created on first run and every request is signed in as a
developer with every permission (`Security/DevelopmentSignIn.cs`): **replace that with real authentication before
going live.**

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
dotnet new attritect-page -n Supplier -o src/AttritectApp.Application/Catalog --entity-namespace AttritectApp.Domain.Catalog
```

Or ask your AI assistant: this solution includes the Attritect AI kit (`AGENTS.md` and `.claude/skills/`), whose
`attritect-add-feature` skill adds a complete feature (entity, configuration, page, rules, translations, tests).

## Learn more

[Attritect documentation](https://github.com/khaledkamara/Attritect/tree/main/docs)
