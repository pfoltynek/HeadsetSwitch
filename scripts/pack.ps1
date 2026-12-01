<#
.SYNOPSIS
    Publishes HeadsetSwitch (self-contained single file) and packs a Velopack installer + update packages.

.DESCRIPTION
    Output goes to <OutputDir>/<rid>/ (Setup.exe, full/delta .nupkg, releases.<rid>.json). The folder is NOT
    cleaned: previous packages in it are used to generate delta packages.

.EXAMPLE
    ./scripts/pack.ps1 -Version 1.0.0 -Rid win-x64 -OutputDir releases
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [ValidateSet('win-x64', 'win-arm64')][string]$Rid = $(if ([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture -eq 'Arm64') { 'win-arm64' } else { 'win-x64' }),
    [string]$OutputDir = 'releases'
)

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$project = Join-Path $root 'src\HeadsetSwitch\HeadsetSwitch.csproj'
$publishDir = Join-Path $root "src\HeadsetSwitch\bin\publish\$Rid"
$icon = Join-Path $root 'src\HeadsetSwitch\app.ico'
$out = Join-Path $OutputDir $Rid

function Invoke-Checked([string]$what, [scriptblock]$command) {
    & $command
    if ($LASTEXITCODE -ne 0) { throw "$what failed (exit code $LASTEXITCODE)." }
}

Push-Location $root
try {
    Invoke-Checked 'dotnet tool restore' { dotnet tool restore --verbosity quiet }

    if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
    Invoke-Checked 'dotnet publish' { dotnet publish $project "-p:PublishProfile=$Rid" "-p:Version=$Version" -nologo -v q }

    New-Item $out -ItemType Directory -Force | Out-Null
    # Shortcuts: Start menu only (no desktop icon for a tray app). Installer UI texts are fixed by Velopack (English).
    Invoke-Checked 'vpk pack' {
        dotnet vpk pack --packId HeadsetSwitch --packVersion $Version --packDir $publishDir `
            --mainExe HeadsetSwitch.exe --channel $Rid --runtime $Rid --icon $icon `
            --packTitle HeadsetSwitch --packAuthors 'Petr Foltýnek' --shortcuts StartMenuRoot --outputDir $out
    }
    Write-Host "Packed $Version ($Rid) into $out" -ForegroundColor Green
} finally {
    Pop-Location
}
