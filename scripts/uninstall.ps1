<#
.SYNOPSIS
    Removes HeadsetSwitch for the current user: app files, autostart, settings and log.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1 -KeepSettings
#>
[CmdletBinding()]
param(
    [string]$InstallDir = (Join-Path $env:LOCALAPPDATA 'Programs\HeadsetSwitch'),
    [switch]$KeepSettings
)

$ErrorActionPreference = 'Stop'

function Write-Step([string]$text) { Write-Host "==> $text" -ForegroundColor Cyan }

$running = Get-Process HeadsetSwitch -ErrorAction SilentlyContinue
if ($running) {
    Write-Step 'Stopping running HeadsetSwitch'
    $running | Stop-Process -Force
    $running | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
}

Write-Step 'Removing autostart'
Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name HeadsetSwitch -ErrorAction SilentlyContinue

# The tray icon entry in HKCU:\Control Panel\NotifyIconSettings is intentionally left alone:
# Explorer caches it in memory and would not recreate it after a reinstall until it restarts.

if (Test-Path $InstallDir) {
    Write-Step "Removing $InstallDir"
    Remove-Item $InstallDir -Recurse -Force
}

if (-not $KeepSettings) {
    Write-Step 'Removing settings and log'
    Remove-Item 'HKCU:\Software\HeadsetSwitch' -Recurse -ErrorAction SilentlyContinue
    Remove-Item (Join-Path $env:LOCALAPPDATA 'HeadsetSwitch') -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host ''
Write-Host 'HeadsetSwitch uninstalled.' -ForegroundColor Green
