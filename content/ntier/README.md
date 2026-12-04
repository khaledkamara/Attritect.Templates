# AttritectApp

An N-tier solution on [Attritect](https://github.com/khaledkamara/Attritect): describe a model with attributes and get the full CRUD API. Each tier uses only the tier below it.

| Tier | Project | Holds |
|---|---|---|
| Presentation | `src/AttritectApp.Web` | The HTTP API: wiring, sign-in |
| Business | `src/AttritectApp.Business` | Page models (`[CrudPage]`), page events (the business rules), translations |
| Data | `src/AttritectApp.Data` | Entities, DbContext, EF configurations, migrations |

`tests/AttritectApp.LayerTests` fail the build when a tier uses one above it.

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
dotnet ef migrations add Initial --project src/AttritectApp.Data --startup-project src/AttritectApp.Web
```

Delete the development database once (it was created without migrations); from then on startup applies migrations
in development. Production applies them in the deploy step (`dotnet ef database update` or a migration bundle).

## Add a page

```powershell
dotnet new attritect-page -n Supplier -o src/AttritectApp.Business/Catalog --entity-namespace AttritectApp.Data.Entities
```

Or ask your AI assistant: this solution includes the Attritect AI kit (`AGENTS.md` and `.claude/skills/`), whose
`attritect-add-feature` skill adds a complete feature (entity, configuration, page, rules, translations, tests).

## Learn more

[Attritect documentation](https://github.com/khaledkamara/Attritect/tree/main/docs)
