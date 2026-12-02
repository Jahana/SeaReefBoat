# Stops the running C# servers gracefully (XI.Host stop: as Ctrl+C, in the order login, map, search, profile, world;
# map writes its last persist sweep first). docs/superpowers/specs/2026-11-30-host-detach-design.md
#
#   powershell -ExecutionPolicy Bypass -File tools\stop_servers.ps1              # all of them
#   powershell -ExecutionPolicy Bypass -File tools\stop_servers.ps1 -Kill        # kill any still running after -Wait s
#   powershell -ExecutionPolicy Bypass -File tools\stop_servers.ps1 -Modes map,login
param(
    [string[]]$Modes = @('all'),
    [int]$Wait = 120,
    [switch]$Kill
)
$ErrorActionPreference = 'Stop'
$Modes = @($Modes | ForEach-Object { $_ -split ',' } | Where-Object { $_ -ne '' })

$running = @(Get-Process XI.Host -ErrorAction SilentlyContinue)
if ($running.Count -eq 0) { Write-Host 'no XI.Host running'; exit 0 }
# any build with stop will do: the first exe a server runs from that knows it
$exe = $running | ForEach-Object Path | Where-Object { $_ } | Sort-Object -Unique |
    Where-Object { (& $_ 2>&1 | Out-String) -match 'XI.Host stop' } | Select-Object -First 1
if (-not $exe) { throw "no running XI.Host is a build with XI.Host stop (or its path is not readable); Stop-Process is the only way to end it" }
$argv = @('stop') + $Modes + @("wait=$Wait", "kill=$(if ($Kill) { 1 } else { 0 })")
# under Stop, Windows PowerShell turns a native stderr line into a terminating error when the output is redirected
$ErrorActionPreference = 'Continue'
& $exe @argv
exit $LASTEXITCODE
