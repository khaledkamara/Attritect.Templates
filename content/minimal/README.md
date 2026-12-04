# AttritectApp

The smallest [Attritect](https://github.com/khaledkamara/Attritect) app: one entity, one page model and a few lines
of startup (`src/AttritectApp/Todos.cs` and `Program.cs`) give a full CRUD API over SQLite.

```powershell
dotnet run --project src/AttritectApp
```

```powershell
Invoke-RestMethod http://localhost:5190/api/crud/todos -Method Post -ContentType application/json -Body '{"title":"Write docs","priority":3}'
Invoke-RestMethod 'http://localhost:5190/api/crud/todos?f.title=docs&sort=title:asc'
```

Outside Production every request is signed in with every permission: **replace that with real authentication before
going live.** `dotnet test` runs the smoke tests.

Growing? Start the next app from `dotnet new attritect-cleanarch` (or `-ntier`, `-ddd`). This project includes the
Attritect AI kit (`AGENTS.md`, `.claude/skills/`) for AI coding assistants.
