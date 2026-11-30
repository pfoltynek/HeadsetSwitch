<#
.SYNOPSIS
    Builds and installs AirPodOnOff for the current user (no admin rights needed).

.DESCRIPTION
    - stops a running instance
    - publishes the app to %LOCALAPPDATA%\Programs\AirPodOnOff
    - registers autostart at logon (HKCU\...\Run) unless -NoAutoStart
    - starts the app (it pins its own icon next to the clock, not hidden under ^)

    Run again any time to update to the current source.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\install.ps1
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\install.ps1 -NoAutoStart
#>
[CmdletBinding()]
param(
    [string]$InstallDir = (Join-Path $env:LOCALAPPDATA 'Programs\AirPodOnOff'),
    [switch]$NoAutoStart,
    [switch]$NoStart
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\src\AirPodOnOff\AirPodOnOff.csproj' | Resolve-Path
$exe = Join-Path $InstallDir 'AirPodOnOff.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

function Write-Step([string]$text) { Write-Host "==> $text" -ForegroundColor Cyan }

# 1. .NET SDK
Write-Step 'Checking .NET SDK'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK not found. Install .NET 10 SDK: https://dotnet.microsoft.com/download'
}
$sdks = @(& dotnet --list-sdks | ForEach-Object { [int]($_ -split '\.')[0] })
if (-not ($sdks | Where-Object { $_ -ge 10 })) {
    throw ".NET 10 SDK or newer is required (found: $((& dotnet --list-sdks) -join ', '))."
}

# 2. Stop running instance (the exe is locked while it runs)
$running = Get-Process AirPodOnOff -ErrorAction SilentlyContinue
if ($running) {
    Write-Step 'Stopping running AirPodOnOff'
    $running | Stop-Process -Force
    $running | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
}

# 3. Build + publish
Write-Step "Publishing to $InstallDir"
& dotnet publish $project -c Release -o $InstallDir -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit code $LASTEXITCODE)." }

# 4. Autostart
if ($NoAutoStart) {
    Remove-ItemProperty $runKey -Name AirPodOnOff -ErrorAction SilentlyContinue
    Write-Step 'Autostart disabled'
} else {
    Set-ItemProperty $runKey -Name AirPodOnOff -Value "`"$exe`""
    Write-Step 'Autostart at logon enabled'
}

if ($NoStart) {
    Write-Step "Installed (not started): $exe"
    return
}

# 5. Start (the app pins its own tray icon next to the clock once Windows registers it)
Write-Step 'Starting AirPodOnOff'
Start-Process $exe

Write-Host ''
Write-Host "Done. Left-click the headphone icon to connect/disconnect, right-click for the menu." -ForegroundColor Green
