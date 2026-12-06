<#
.SYNOPSIS
    Syncs, packs and tests the templates: every template and option is generated, built (warnings as errors) and its
    own tests run, exactly as a user would get it.
.EXAMPLE
    ./build.ps1                 # all templates
.EXAMPLE
    ./build.ps1 -Only cleanarch # one template's cases
.EXAMPLE
    ./build.ps1 -AttritectVersion latest                       # move to the newest Attritect on nuget.org, then test
.EXAMPLE
    ./build.ps1 -AttritectVersion 0.1.0-preview.2 -EngineFeed ../Attritect/artifacts/packages   # test before publishing
#>
[CmdletBinding()]
param(
    [string] $Only,
    [switch] $KeepInstalled,
    # The Attritect version every template uses: a version, or "latest" (the newest on nuget.org). Written into
    # shared/Directory.Packages.props, so the templates keep the version they were tested with.
    [string] $AttritectVersion,
    # A folder of Attritect packages to test with (e.g. a release build not on nuget.org yet). Only for this test run:
    # the generated test solutions get a nuget.config; the templates themselves don't.
    [string] $EngineFeed
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = $PSScriptRoot

function Invoke-Step([string] $Title, [scriptblock] $Action) {
    Write-Host "==> $Title" -ForegroundColor Cyan
    & $Action
    if ($LASTEXITCODE -ne 0) { throw "$Title failed (exit code $LASTEXITCODE)." }
}

if ($AttritectVersion) {
    if ($AttritectVersion -eq 'latest') {
        $versions = (Invoke-RestMethod 'https://api.nuget.org/v3-flatcontainer/attritect.core/index.json').versions
        $AttritectVersion = $versions[-1]
        Write-Host "Latest Attritect on nuget.org: $AttritectVersion"
    }
    $props = Join-Path $root 'shared/Directory.Packages.props'
    $text = [IO.File]::ReadAllText($props) -replace '<AttritectVersion>[^<]*</AttritectVersion>', "<AttritectVersion>$AttritectVersion</AttritectVersion>"
    [IO.File]::WriteAllText($props, $text, (New-Object Text.UTF8Encoding $false))
}
if ($EngineFeed) { $EngineFeed = (Resolve-Path $EngineFeed).Path }

& (Join-Path $root 'scripts/sync.ps1')

$artifacts = Join-Path $root 'artifacts'
Remove-Item (Join-Path $artifacts '*.nupkg') -ErrorAction SilentlyContinue
Invoke-Step 'pack' { dotnet pack (Join-Path $root 'Attritect.Templates.csproj') -o $artifacts -nologo }
$package = Get-ChildItem $artifacts -Filter 'Attritect.Templates.*.nupkg' | Select-Object -First 1

cmd /c 'dotnet new uninstall Attritect.Templates >nul 2>&1'
Invoke-Step 'install' { dotnet new install $package.FullName }

# Each case: template short name, extra options, and what to check.
$cases = @(
    @{ Id = 'minimal';             Template = 'attritect-minimal';   Args = @() },
    @{ Id = 'cleanarch-sqlite';    Template = 'attritect-cleanarch'; Args = @() },
    @{ Id = 'cleanarch-sqlserver'; Template = 'attritect-cleanarch'; Args = @('--db', 'sqlserver') },
    @{ Id = 'cleanarch-tenancy-sqlite';    Template = 'attritect-cleanarch'; Args = @('--tenancy') },
    @{ Id = 'cleanarch-tenancy-sqlserver'; Template = 'attritect-cleanarch'; Args = @('--tenancy', '--db', 'sqlserver') },
    @{ Id = 'cleanarch-empty';         Template = 'attritect-cleanarch'; Args = @('--empty') },
    @{ Id = 'cleanarch-empty-tenancy'; Template = 'attritect-cleanarch'; Args = @('--empty', '--tenancy') },
    @{ Id = 'ntier-sqlite';        Template = 'attritect-ntier';     Args = @() },
    @{ Id = 'ntier-sqlserver';     Template = 'attritect-ntier';     Args = @('--db', 'sqlserver') },
    @{ Id = 'ddd-sqlite';          Template = 'attritect-ddd';       Args = @() },
    @{ Id = 'ddd-sqlserver';       Template = 'attritect-ddd';       Args = @('--db', 'sqlserver') }
)
$installed = (cmd /c 'dotnet new list attritect 2>nul') -join "`n"
$work = Join-Path $artifacts 'test'
if (Test-Path $work) { Remove-Item $work -Recurse -Force }

try {
    foreach ($case in $cases) {
        if ($Only -and $case.Id -notlike "$Only*") { continue }
        if ($installed -notmatch [regex]::Escape($case.Template)) { Write-Warning "$($case.Template) not in the package yet: skipped"; continue }
        $out = Join-Path $work $case.Id
        Invoke-Step "$($case.Id): new"   { dotnet new $case.Template -n Shop -o $out @($case.Args) }
        if ($EngineFeed) {
            @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <add key="attritect-test-feed" value="$EngineFeed" />
  </packageSources>
</configuration>
"@ | Set-Content (Join-Path $out 'nuget.config') -Encoding utf8
        }
        Push-Location $out      # dotnet test reads the generated solution's global.json (test runner) from here
        try {
            Invoke-Step "$($case.Id): build" { dotnet build Shop.slnx -warnaserror -nologo -v q }
            Invoke-Step "$($case.Id): test"  { dotnet test --solution Shop.slnx --no-build }
        }
        finally { Pop-Location }
        if ($case.Id -eq 'cleanarch-sqlite' -and $installed -match 'attritect-page') {
            $app = Join-Path $out 'src/Shop.Application/Catalog'
            Invoke-Step 'page: new'   { dotnet new attritect-page -n ProductReport --entity Product --entity-namespace Shop.Domain.Catalog -o $app }
            Invoke-Step 'page: build' { dotnet build (Join-Path $out 'Shop.slnx') -warnaserror -nologo -v q }
        }
    }
    Write-Host '==> All template cases passed.' -ForegroundColor Green
}
finally {
    if (-not $KeepInstalled) { cmd /c 'dotnet new uninstall Attritect.Templates >nul 2>&1' }
}
