# AGENTS.md: working on an Attritect project

This project is built on **Attritect**, an attribute-driven CRUD engine for .NET 10. Read this file before changing
code. Cursor, GitHub Copilot, Windsurf, Codex, Gemini and Claude Code all load it.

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

## How Attritect works (30 seconds)

A **page** is one class with `[CrudPage]`. Its attributes describe the list (`[Grid]`), the search (`[Search]`), the
form (`[Field]`) and the validation (DataAnnotations, `[SafeText]`, `[Unique]`). From that class the engine serves
the full API at `/api/crud/{page}`: list, get, create, update, delete, schema, lookups. With Attritect Pro it also
serves an admin screen at `/admin/{page}`. Tenant isolation and permissions are enforced on every engine operation,
within the limits below.

The entity stays a plain class. The page model maps to it **by property name**; `CategoryName` reads
`Category.Name` (flattened, done in SQL).

## Rules

**Do**

- Add CRUD screens as **page models** in the Application project. One `[CrudPage]` class per screen.
- Set `Tenancy` explicitly on every page: `Tenant` (each tenant's own rows), `Shared` (host-maintained list),
  `SharedWithTenantRows` (shared rows plus each tenant's own). Never rely on `Auto` for new pages.
- Mark every writable property with `[Field]`. Only `[Field]` properties are ever written.
- Use `[SafeText(n)]` on free text (max length and no HTML) and `[Required]` / `[Range]` / `[Unique]` as needed.
- Put business rules in a `CrudPageEvents<TModel>` subclass next to the page (validation, cancel a delete, set values).
- Add every new title, label and message to the translation resources, in every culture the project supports.
- For a new entity: entity (Domain) â†’ EF configuration and `DbSet` (Infrastructure) â†’ migration if the project has
  migrations ("Schema changes") â†’ page model.
- Build when you need the compiler's answer (`dotnet build`: the compile-time checks CRUD001â€“CRUD019 run here). Run
  `dotnet test` once, when the whole change is written, and again only to confirm a fix; not after every file or step.
  Run commands as they are, without pipes, redirects or log files: their output is short enough to read.
- In a project made from an Attritect template, run the tests with plain `dotnet test` (add `--no-build` right after a
  successful build, or `--filter "FullyQualifiedName~Name"` to re-run one failing test; exit code 8 then only means another test
  project had no match). Its test runner does not understand options such as
  `--nologo`, `--logger` and `--output`: they fail or run no tests, and each wasted run costs a turn. In another project,
  use the options its runner accepts.
- Write all the files of a feature in one message (several Write calls together), not one file per turn; every turn
  re-reads the whole conversation. Then build and test in one command (`dotnet build && dotnet test --no-build`).
- Prefer your edit tool for changing files. `sed -i`, scripts and heredocs are often refused, and then the edit is done
  twice; use them only for a bulk change the edit tool can't do.

**Don't**

- Don't write controllers, DTOs, repositories or services for CRUD; the engine provides them.
- Don't write admin list/edit pages by hand when Attritect Pro is installed; it renders them from the page model.
- Don't add tenant filtering or permission checks to page models and page events: engine operations do that.
  **Custom code is different**: see the next section.
- Never take the tenant id from a request body or form; it comes from the acting user's tenant.
- Don't put `[Field]` on keys, audit fields or the tenant column.
- Don't suppress a CRUD0xx diagnostic. Fix the page model instead: each one is a real mistake.
- Don't reference EF Core or ASP.NET Core from the Application project, or anything from Domain except
  `Attritect.Contracts`.

## Where the engine's guarantees end

| Code path | Tenant filtering | Permission checks |
|---|---|---|
| The HTTP API (`/api/crud/...`), and the Pro admin UI through it | yes | yes (`crud:{page}:{action}`) |
| `ICrudService<T>` / `ICrudReader<T>` / `ICrudLookups` called from your own code | yes | **no** (unless `o.EnforcePermissionsInService = true`): check first, or use the project's own command or operation mechanism |
| Your own EF queries, `ExecuteUpdate` / `ExecuteDelete`, raw SQL | **no**: the engine adds only a soft-delete filter to EF; filter by the tenant column yourself | **no** |
| Background jobs, Blazor circuits | only if the project supplies the user and tenant there (the default providers read the HTTP request) | same |

So in custom code: filter by tenant explicitly, check the permission explicitly (`ICrudPermissionProvider.IsAllowedAsync`),
and add a test that another tenant's row stays invisible. If "This project" names a mechanism for this, use it instead.

**Defaults, not guarantees.** These hold only with the engine's default providers. A project may replace them, so
check "This project" first:

- the active tenant comes from the user's `tenant_id` claims and the `X-Tenant` header;
- the host role may do everything across tenants (see the security skill for what that includes);
- several saves share one transaction only inside `CrudUnitOfWork` (or the app's own transaction); single operations
  are retried under `EnableRetryOnFailure`, units and the app's own transactions are not.

## Skills

Step-by-step recipes live in `.claude/skills/`. Every AI tool can read them as plain Markdown. Read only the one
for the task: for new features, `attritect-add-feature` alone covers the usual entity, page, lookup, rule,
translation and test work, and says when another skill is needed.

| Task | Skill |
|---|---|
| Add one or more complete CRUD features (entity â†’ page â†’ rules â†’ translations â†’ tests) | `.claude/skills/attritect-add-feature/SKILL.md` |
| Write or change a page model (columns, search, fields, validation) | `.claude/skills/attritect-crud-page/SKILL.md` |
| Lookups (foreign keys), master-detail pages, row actions, computed values | `.claude/skills/attritect-relations/SKILL.md` |
| Business rules: page events, handlers, behaviors, overriding one engine step | `.claude/skills/attritect-rules/SKILL.md` |
| Permissions, roles, multi-tenancy, restricted fields, row rules | `.claude/skills/attritect-security/SKILL.md` |
| Translations, Arabic/English, right to left | `.claude/skills/attritect-localization/SKILL.md` |
| Add Attritect to an existing project that doesn't use it yet | `.claude/skills/attritect-install/SKILL.md` |

## When the build reports CRUDxxx

| Code | Usual fix |
|---|---|
| CRUD001 | Add `Entity = typeof(...)` to `[CrudPage]` |
| CRUD002 | Give the model one key: a property named `Id`, or one `[Key]` |
| CRUD003 | The property doesn't exist on the entity: fix the name, or flatten it (`CategoryName`). On a `[Computed]` column: remove `Sortable`. With `[Unique(Within = ...)]`: name another page property mapped to an entity column |
| CRUD004 | `Contains` / `StartsWith` only work on text: use `Eq`, `Between` or `In` |
| CRUD006 | `DefaultSort` names a property that doesn't map |
| CRUD018 | `[ServerSet]` goes without `[Field]`, not on the key or a `[Computed]` value |
| CRUD019 | A `[Parent]` page follows its parent's row rules: add a navigation from the child entity to the parent entity, or set `InheritRowRules = false` on purpose |

The full list is in the Attritect guide, "Compile-time checks and generated names".
