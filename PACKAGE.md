# Attritect templates

`dotnet new` templates for [Attritect](https://github.com/khaledkamara/Attritect), the architecture engine for
attribute-driven .NET apps: describe a model with attributes and get the full CRUD API, validation, permissions and
more.

```powershell
dotnet new install Attritect.Templates
```

| Template | Command | What you get |
|---|---|---|
| Minimal | `dotnet new attritect-minimal -n MyApp` | One project, one page over SQLite: try Attritect in two minutes |
| Clean Architecture | `dotnet new attritect-cleanarch -n MyApp` | Domain / Application / Infrastructure / Web, tests and architecture tests |
| N-tier | `dotnet new attritect-ntier -n MyApp` | Presentation / Business / Data layers, tests and layer tests |
| DDD | `dotnet new attritect-ddd -n MyApp` | Rich domain model (factories, behavior methods, domain events) driven through the engine's domain adapter |
| Page (item) | `dotnet new attritect-page -n Supplier` | A new page model and its rules class, in the current folder |

Options for the solution templates: `--db sqlite` (default, no setup) or `--db sqlserver`.

Multi-tenant SaaS: `dotnet new attritect-cleanarch -n MyApp --tenancy` adds a Tenants page, makes the sample pages
tenant data (filtered, stamped and checked by the engine), signs development requests in per tenant (`X-Tenant`
header) and includes a test that proves one tenant never sees another tenant's rows.

No sample: `dotnet new attritect-cleanarch -n MyApp --empty` starts without the Categories and Products pages
(the engine, tenancy, tests and AI kit stay), so you or your AI assistant start from your own pages.

Every solution uses the free Attritect packages from nuget.org, runs and tests out of the box, and includes the
Attritect AI kit (`AGENTS.md` and skills) so AI coding assistants follow the project's rules from day one.

MIT licensed.
