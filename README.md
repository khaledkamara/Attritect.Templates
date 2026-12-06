# Attritect templates

`dotnet new` templates for [Attritect](https://github.com/khaledkamara/Attritect). Published as the NuGet package
**Attritect.Templates**: see [PACKAGE.md](PACKAGE.md) for what users get.

| Template | Short name | Folder |
|---|---|---|
| Minimal | `attritect-minimal` | `content/minimal` |
| Clean Architecture | `attritect-cleanarch` | `content/cleanarch` |
| N-tier | `attritect-ntier` | `content/ntier` |
| DDD | `attritect-ddd` | `content/ddd` |
| Page (item) | `attritect-page` | `content/page` |

Each solution template uses the same sample (Categories → Products), so the architectures can be compared side by
side, and supports `--db sqlite|sqlserver`. `attritect-cleanarch` also has `--tenancy` (multi-tenant SaaS, with a
tenant-isolation test) and `--empty` (no sample pages, for starting your own app).

## Layout

| Path | What it is |
|---|---|
| `content/<template>/` | The template as it's generated; `AttritectApp` is replaced by the name the user gives |
| `content/<template>/.template.config/` | `template.json` (options) and `this-project.md` (the AI kit's "This project" section) |
| `shared/` | Files every solution gets (`global.json`, `Directory.*.props`, `.gitignore`) and the AI kit copy |
| `scripts/sync.ps1` | Copies `shared/` and the AI kit into every template (run by `build.ps1`) |
| `build.ps1` | Sync, pack, install, then generate every template and option, build it with warnings as errors, and run its tests |

Don't edit the copies of shared files inside `content/`; edit `shared/` (or the engine's `ai/kit`) and run
`build.ps1`.

## Build and test

```powershell
./build.ps1                  # every template and option (a few minutes)
./build.ps1 -Only ddd        # one template
```

The generated solutions restore the published Attritect packages from nuget.org. To move the templates to a new
engine version, change `AttritectVersion` in `shared/Directory.Packages.props` and run `build.ps1`.

## License

[MIT](LICENSE).
