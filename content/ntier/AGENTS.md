# AGENTS.md: working on an Attritect project

This project is built on **Attritect**, a CRUD engine where each screen is one annotated class. Attritect comes for
four languages (C#, TypeScript, PHP and Python), with the same pattern and different code. Before changing code, find
which one the code you're changing uses, then read **only** that guide. Cursor, GitHub Copilot, Windsurf, Codex, Gemini and Claude Code all
load this file.

## Which guide

Look at the project file closest to the files you're changing (the same folder, or the nearest one above it):

| You find | Engine | Read | Build and test |
|---|---|---|---|
| A `.csproj` (or `.sln` / `.slnx`) with a `PackageReference` or `ProjectReference` to `Attritect.*` | Attritect for .NET (C#, attributes) | `.attritect/dotnet.md`, and the skills in `.claude/skills/attritect-*` | `dotnet build`, `dotnet test` |
| A `package.json` with `attritect` (or `attritect-ts`) in `dependencies` or `devDependencies`, or TypeScript code that imports from `"attritect"` | Attritect for TypeScript (decorators) | `.attritect/typescript.md` | `npm run build`, `npm test` |
| A `composer.json` that requires `khaledkamara/attritect`, or PHP code that uses the `Attritect\` namespace | Attritect for PHP (attributes) | `.attritect/php.md` | `composer test` |
| A `pyproject.toml` or `requirements.txt` that lists `attritect`, or Python code that imports `attritect` | Attritect for Python (`Annotated` markers) | `.attritect/python.md` | `python -m pytest -q` |

- A repository can hold more than one, for example a .NET API and a Python service. Decide per folder, by the files
  you change. If one task changes several, read each of their guides and keep each engine's code in its own project.
- Never mix them: write each project in its own language with its own guide's syntax and commands, never another
  engine's (no C# attributes in PHP, no TypeScript decorators in Python, no `dotnet` commands outside .NET).
- The `.claude/skills/attritect-*` skills are for .NET only.
- If none applies, the code you're changing doesn't use Attritect: don't apply any of these guides there.

## This project

Created from the Attritect N-tier template: each tier uses only the tier below it (Web â†’ Business â†’ Data).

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

Where the generic skills say Domain / Application / Infrastructure, read: entities â†’ Data, page models and rules â†’
Business, DbContext and migrations â†’ Data, wiring â†’ Web.

