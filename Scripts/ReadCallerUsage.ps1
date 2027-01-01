<#
.SYNOPSIS
    Totals what each caller read from the GIS Web API, from the host's logs (DiGi-Organization/DiGi.GIS.WebAPI#117).

.DESCRIPTION
    Run on the DATABASE SERVER, where the GIS extension writes its Serilog files. The service writes one line per
    caller and route once an hour, at the change of the UTC day and when it stops; this script adds them up.
    A caller is an account e-mail, 'anonymous <address>' or 'key <address>' (the key is not verified).
    Bytes are counted before response compression. Read-only.

    The output names accounts and addresses: it is personal data, so do not publish it or commit it.

.PARAMETER Root
    Software directory to search for 'logs' folders (the server's installation root).

.PARAMETER From
    Only periods that began at or after this moment (default: no lower bound).

.PARAMETER ByRoute
    One row per caller and route instead of one row per caller.

.PARAMETER BulkOnly
    Only the bulk read routes, as listed in documentation/Bulk Read Routes.md. The list is read from beside this script,
    so run it from a copy of the repository or keep the two folders together.

.EXAMPLE
    .\ReadCallerUsage.ps1 -Root "<software directory>"

.EXAMPLE
    .\ReadCallerUsage.ps1 -Root "<software directory>" -From "2027-01-01" -ByRoute | Export-Csv .\usage.csv -NoTypeInformation
#>
param(
    [Parameter(Mandatory = $true)][string]$Root,
    [Nullable[DateTimeOffset]]$From = $null,
    [switch]$ByRoute,
    [switch]$BulkOnly
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $Root)) { throw "Root not found: $Root" }

$bulkRoutes = $null
if ($BulkOnly) {
    $listPath = Join-Path (Split-Path -Parent $PSScriptRoot) 'documentation\Bulk Read Routes.md'
    if (-not (Test-Path -LiteralPath $listPath)) { throw "The list of bulk routes was not found: $listPath" }
    $bulkRoutes = @(Get-Content -LiteralPath $listPath | ForEach-Object { if ($_ -match '^\| (GET|POST) \| `(?<route>[^`]+)` \|$') { $Matches['route'] } })
    if ($bulkRoutes.Count -eq 0) { throw "No routes read from $listPath" }
}

$logFiles = @(Get-ChildItem -LiteralPath $Root -Recurse -File -Filter 'log*.txt' -ErrorAction SilentlyContinue | Where-Object { $_.Directory.Name -eq 'logs' })
if ($logFiles.Count -eq 0) { throw "No log*.txt files found in 'logs' folders under $Root" }

$pattern = ' CallerUsage: caller (?<caller>.+), route (?<route>\S+), requests (?<requests>\d+), bytes (?<bytes>\d+), since (?<since>\S+)$'
$totals = @{}
foreach ($file in $logFiles) {
    # FileShare ReadWrite: the service holds the current file open.
    $stream = New-Object System.IO.FileStream($file.FullName, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::ReadWrite)
    $reader = New-Object System.IO.StreamReader($stream)
    try {
        while ($null -ne ($line = $reader.ReadLine())) {
            if ($line -notmatch $pattern) { continue }
            if ($null -ne $From -and [DateTimeOffset]::Parse($Matches['since'], [Globalization.CultureInfo]::InvariantCulture) -lt $From) { continue }
            # $Matches is replaced by the next -match, and -notcontains makes none.
            if ($null -ne $bulkRoutes -and $bulkRoutes -notcontains $Matches['route']) { continue }
            $route = if ($ByRoute) { $Matches['route'] } else { '' }
            $key = "$($Matches['caller'])|$route"
            if (-not $totals.ContainsKey($key)) {
                $totals[$key] = [pscustomobject]@{ Caller = $Matches['caller']; Route = $route; Requests = [long]0; Megabytes = [double]0; Days = @{} }
            }
            $total = $totals[$key]
            $total.Requests += [long]$Matches['requests']
            $total.Megabytes += [long]$Matches['bytes'] / 1MB
            $total.Days[$Matches['since'].Substring(0, 10)] = $true
        }
    }
    finally { $reader.Dispose() }
}

if ($totals.Count -eq 0) { Write-Warning "No CallerUsage lines in $($logFiles.Count) log file(s)."; return }

$properties = @('Caller') + $(if ($ByRoute) { 'Route' }) + @('Requests', @{ Name = 'Megabytes'; Expression = { [math]::Round($_.Megabytes, 2) } }, @{ Name = 'ActiveDays'; Expression = { $_.Days.Count } })
$totals.Values | Sort-Object Megabytes, Requests -Descending | Select-Object -Property $properties
