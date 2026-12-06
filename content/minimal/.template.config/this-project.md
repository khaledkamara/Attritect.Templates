## This project

Created from the Attritect minimal template: one project.

| | |
|---|---|
| Entities, page models and DbContext | `src/AttritectApp/Todos.cs` (split into folders as the app grows) |
| Composition root | `src/AttritectApp/Program.cs` |
| Tests | `tests/AttritectApp.Tests` |
| Tenant key | none: a single-tenant app, so ignore the `Tenancy` rules |
| Translations | none yet (add `UseLocalization<T>()` and `.resx` files when needed) |
| Schema changes | none: SQLite tables are created from the model at startup (`EnsureCreated`). Move to migrations as the app grows. |
| Custom data access | none yet; custom code must check permissions itself (see below) |
| Who the host is | no host role configured |
| Sign-in | a development-only middleware in `Program.cs` signs everyone in with `crud:*`: replace before going live |
| Build and test | `dotnet build` while working; `dotnet test` once at the end |

