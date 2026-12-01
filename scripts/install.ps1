<#
.SYNOPSIS
    Builds (self-contained, single file) and installs HeadsetSwitch for the current user (no admin rights needed).

.DESCRIPTION
    - stops a running instance
    - removes the old AirPodOnOff app (the former name), keeping its selected device
    - publishes the app to %LOCALAPPDATA%\Programs\HeadsetSwitch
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
    [string]$InstallDir = (Join-Path $env:LOCALAPPDATA 'Programs\HeadsetSwitch'),
    [switch]$NoAutoStart,
    [switch]$NoStart
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\src\HeadsetSwitch\HeadsetSwitch.csproj' | Resolve-Path
$exe = Join-Path $InstallDir 'HeadsetSwitch.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

function Write-Step([string]$text) { Write-Host "==> $text" -ForegroundColor Cyan }

# 1. .NET SDK
Write-Step 'Checking .NET SDK'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK not found. Install .NET 11 SDK: https://dotnet.microsoft.com/download'
}
$sdks = @(& dotnet --list-sdks | ForEach-Object { [int]($_ -split '\.')[0] })
if (-not ($sdks | Where-Object { $_ -ge 11 })) {
    throw ".NET 11 SDK or newer is required (found: $((& dotnet --list-sdks) -join ', '))."
}

# 2. Stop running instance (the exe is locked while it runs)
$running = Get-Process HeadsetSwitch -ErrorAction SilentlyContinue
if ($running) {
    Write-Step 'Stopping running HeadsetSwitch'
    $running | Stop-Process -Force
    $running | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
}

# 3. Remove the old AirPodOnOff app (former name of this app)
$legacyDir = Join-Path $env:LOCALAPPDATA 'Programs\AirPodOnOff'
$legacySettings = 'HKCU:\Software\AirPodOnOff'
$legacy = Get-Process AirPodOnOff -ErrorAction SilentlyContinue
if ($legacy -or (Test-Path $legacyDir) -or (Test-Path $legacySettings)) {
    Write-Step 'Removing old AirPodOnOff'
    if ($legacy) {
        $legacy | Stop-Process -Force
        $legacy | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
    }
    Remove-ItemProperty $runKey -Name AirPodOnOff -ErrorAction SilentlyContinue

    $selected = (Get-ItemProperty $legacySettings -Name SelectedDevice -ErrorAction SilentlyContinue).SelectedDevice
    $settings = 'HKCU:\Software\HeadsetSwitch'
    if ($selected -and -not (Get-ItemProperty $settings -Name SelectedDevice -ErrorAction SilentlyContinue)) {
        New-Item $settings -Force | Out-Null
        Set-ItemProperty $settings -Name SelectedDevice -Value $selected
    }

    Remove-Item $legacySettings -Recurse -ErrorAction SilentlyContinue
    Remove-Item (Join-Path $env:LOCALAPPDATA 'AirPodOnOff') -Recurse -Force -ErrorAction SilentlyContinue
    if (Test-Path $legacyDir) { Remove-Item $legacyDir -Recurse -Force }
}

# 4. Build + publish
Write-Step "Publishing to $InstallDir"
$rid = if ([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture -eq 'Arm64') { 'win-arm64' } else { 'win-x64' }
# Publish to a temp dir first so stale files of older (framework-dependent) installs do not survive
$staging = Join-Path ([IO.Path]::GetTempPath()) "HeadsetSwitch-publish-$PID"
try {
    & dotnet publish $project -p:PublishProfile=$rid -o $staging -nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit code $LASTEXITCODE)." }
    if (Test-Path $InstallDir) { Get-ChildItem $InstallDir -Force | Remove-Item -Recurse -Force }
    else { New-Item $InstallDir -ItemType Directory | Out-Null }
    Copy-Item (Join-Path $staging '*') $InstallDir -Recurse -Force
} finally {
    Remove-Item $staging -Recurse -Force -ErrorAction SilentlyContinue
}

# 5. Autostart
if ($NoAutoStart) {
    Remove-ItemProperty $runKey -Name HeadsetSwitch -ErrorAction SilentlyContinue
    Write-Step 'Autostart disabled'
} else {
    Set-ItemProperty $runKey -Name HeadsetSwitch -Value "`"$exe`""
    Write-Step 'Autostart at logon enabled'
}

if ($NoStart) {
    Write-Step "Installed (not started): $exe"
    return
}

# 6. Start (the app pins its own tray icon next to the clock once Windows registers it)
Write-Step 'Starting HeadsetSwitch'
Start-Process $exe

Write-Host ''
Write-Host "Done. Left-click the headphone icon to connect/disconnect, right-click for the menu." -ForegroundColor Green
