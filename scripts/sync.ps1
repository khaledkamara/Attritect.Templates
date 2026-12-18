<#
.SYNOPSIS
    Copies the shared solution files and the AI kit into every project template under content/.
.DESCRIPTION
    shared/ holds global.json, Directory.Build.props, Directory.Packages.props and .gitignore, used by every template.
    shared/ai-kit is the Attritect AI kit; it is refreshed from the sibling engine repo (../Attritect/ai/kit) when that
    repo is present. Each template's AGENTS.md is the kit's AGENTS.md with the "This project" section replaced by the
    template's .template.config/this-project.md.
#>
[CmdletBinding()]
param([string] $KitSource)

$ErrorActionPreference = 'Stop'
if (-not $KitSource) { $KitSource = Join-Path $PSScriptRoot '../../Attritect/ai/kit' }
$root = Split-Path $PSScriptRoot -Parent
$shared = Join-Path $root 'shared'
$kit = Join-Path $shared 'ai-kit'

if (Test-Path $KitSource) {
    if (Test-Path $kit) { Remove-Item $kit -Recurse -Force }
    Copy-Item $KitSource $kit -Recurse -Force
    Write-Host "AI kit refreshed from $KitSource"
}
if (-not (Test-Path (Join-Path $kit 'AGENTS.md'))) { throw "AI kit not found in $kit." }

$kitAgents = Get-Content (Join-Path $kit 'AGENTS.md') -Raw
$start = $kitAgents.IndexOf('## This project')
$end = $kitAgents.IndexOf('## How Attritect works')
if ($end -lt 0) { $end = $kitAgents.Length }   # since kit 0.3.7 the .NET guide is .attritect/dotnet.md and "This project" is the last section
if ($start -lt 0 -or $end -lt $start) { throw 'The kit AGENTS.md has no "This project" section.' }

foreach ($template in Get-ChildItem (Join-Path $root 'content') -Directory) {
    $thisProject = Join-Path $template.FullName '.template.config/this-project.md'
    if (-not (Test-Path $thisProject)) { continue }     # item templates have no solution files

    foreach ($file in 'global.json', 'Directory.Build.props', 'Directory.Packages.props', '.gitignore') {
        Copy-Item (Join-Path $shared $file) (Join-Path $template.FullName $file) -Force
    }
    # Replace each kit file or folder (copying a folder onto an existing one would nest it).
    foreach ($item in Get-ChildItem $kit -Force | Where-Object Name -ne 'AGENTS.md') {
        $target = Join-Path $template.FullName $item.Name
        if (Test-Path $target) { Remove-Item $target -Recurse -Force }
        Copy-Item $item.FullName $target -Recurse -Force
    }

    $agents = $kitAgents.Substring(0, $start) + (Get-Content $thisProject -Raw) + $kitAgents.Substring($end)
    [IO.File]::WriteAllText((Join-Path $template.FullName 'AGENTS.md'), $agents.TrimStart([char]0xFEFF), (New-Object Text.UTF8Encoding $false))
    Write-Host "synced $($template.Name)"
}
