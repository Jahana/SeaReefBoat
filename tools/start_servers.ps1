# Starts the five C# servers detached (XI.Host detach=..., docs/superpowers/specs/2026-11-30-host-detach-design.md):
# world, profile, search, map, login, each one only after the one before it is serving. Works in csharp/run.
#
#   powershell -ExecutionPolicy Bypass -File tools\start_servers.ps1                  # newest run\host*, db port 3307
#   powershell -ExecutionPolicy Bypass -File tools\start_servers.ps1 -HostDir host12 -Window
#
# Hidden (default): logs in run\<mode>.log / <mode>.err.log, the previous ones moved to run\old-logs\<stamp>\.
# -Window: each server in its own minimized console instead.
# Watch one: run\hostN\XI.Host.exe attach map (Ctrl+C leaves the viewer). Stop them: tools\stop_servers.ps1.
param(
    [string]$HostDir,
    [int]$DbPort = 3307,
    [switch]$Window,
    [string]$MapIp = '127.0.0.1',
    [int]$MapPort = 54230,
    [int]$Wait = 180,
    # more key=value options for every server, comma separated, e.g. -Extra db.name=xidb_lane6,roe=0
    # (under -File a comma list arrives as one string: split here)
    [string[]]$Extra = @()
)
$ErrorActionPreference = 'Stop'

$run = Join-Path (Split-Path $PSScriptRoot -Parent) 'run'
if (-not (Test-Path $run)) { throw "no run folder at $run (dotnet publish src/XI.Host -c Release -o run/hostN)" }
Set-Location $run

if (-not $HostDir) {
    $newest = Get-ChildItem -Directory -Filter 'host*' |
        Where-Object { Test-Path (Join-Path $_.FullName 'XI.Host.exe') } |
        Sort-Object { (Get-Item (Join-Path $_.FullName 'XI.Host.exe')).LastWriteTime } -Descending |
        Select-Object -First 1
    if (-not $newest) { throw "no run\host* folder with XI.Host.exe" }
    $HostDir = $newest.Name
}
$exe = Join-Path $run (Join-Path $HostDir 'XI.Host.exe')
if (-not (Test-Path $exe)) { throw "$exe not found" }
# a publish older than detach would run the first server in the foreground: republish instead
if (-not ((& $exe 2>&1 | Out-String) -match 'detach=')) {
    throw "$HostDir\XI.Host.exe predates detach; publish a new one (dotnet publish src/XI.Host -c Release -o run/hostN)"
}

$running = @(Get-Process XI.Host -ErrorAction SilentlyContinue)
if ($running.Count -gt 0) {
    Write-Host "XI.Host already running (pid $(($running | ForEach-Object Id) -join ', ')); stop it first"
    exit 1
}

# the previous logs, all five under one stamp
$logs = @(Get-ChildItem -File -Filter '*.log')
if ($logs.Count -gt 0) {
    $old = Join-Path $run (Join-Path 'old-logs' (Get-Date -Format 'yyyyMMdd-HHmmss'))
    New-Item -ItemType Directory -Force $old | Out-Null
    $logs | Move-Item -Destination $old
}

$Extra = @($Extra | ForEach-Object { $_ -split ',' } | Where-Object { $_ -ne '' })
$style = if ($Window) { 'window' } else { 'hidden' }
Write-Host "starting from $HostDir ($style, db.port=$DbPort)"
$servers = @(
    @('world'),
    @('profile'),
    @('search'),
    @('map', "ip=$MapIp", "port=$MapPort"),
    @('login')
)
# under Stop, Windows PowerShell turns a native stderr line into a terminating error when the output is redirected
$ErrorActionPreference = 'Continue'
foreach ($s in $servers) {
    $argv = $s + @("detach=$style", "detach.wait=$Wait", "db.port=$DbPort") + $Extra
    & $exe @argv
    if ($LASTEXITCODE -ne 0) {
        Write-Host "$($s[0]) failed (exit $LASTEXITCODE); the servers started before it are still running"
        exit $LASTEXITCODE
    }
}
Write-Host 'all five servers ready'
