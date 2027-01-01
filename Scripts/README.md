# Scripts of DiGi.GIS.WebAPI — Index

Scripts that concern only the GIS Web API. The scripts that serve every repository, and the conventions for both, are in
`DiGi.Maintenance/Scripts` (paths are relative to the workspace root; `Maintenance - Scripts.md` in
`DiGi.Maintenance/documentation/AI Guidelines`). Run them from this folder unless a section says otherwise.

| Script | Run when |
|--------|----------|
| [CheckBuildingDataColumns.ps1](CheckBuildingDataColumns.ps1) | Checking which `building_data` columns a deployed host has and how full they are for a county, for example before a Year Built training or prediction run. Read-only, but one county at a time. |
| [SummarizeAddressPointImportLog.ps1](SummarizeAddressPointImportLog.ps1) | Summarizing a finished AddressPoint import from the host's logs, **on the database server** (written for DiGi.GIS.PostgreSQL.UI#31). |
| [ReadCallerUsage.ps1](ReadCallerUsage.ps1) | Totalling what each account or address read from the API, **on the database server** (DiGi.GIS.WebAPI#117). |

Keys and machine settings stay in `DiGi.Maintenance/user files`: never put one here or in this file, both are public.

## Check the building_data columns of a host
Reads the column catalogue of a deployed host and, with `-CountyId`, the fill rate of a county. A fill rate does not say that
the values are usable: `-Distribution` shows exact zeros, minimum, median and maximum per column (`Coding - GIS Administrative
Data.md`). Never run it for several counties at once: concurrent calls exhaust the connection pool of the host.
```powershell
# Which allow-list columns exist at all
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\CheckBuildingDataColumns.ps1" -Group

# How full they are for one county part
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\CheckBuildingDataColumns.ps1" -CountyId 104106 -Group

# Are the values usable? -All reads the whole county instead of one page
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\CheckBuildingDataColumns.ps1" -CountyId 8948 -Distribution -Column "Radial*" -All
```

## Summarize an AddressPoint import
One row per import request, from the Serilog files in every `logs` folder under `-Root`: timestamps, county ids and the Inside /
Nearest / Unmatched / Outside / Skipped / Written counts. To group by voivodeship, copy the `AddressPoints_Import_Report.txt` of the
tray task next to the logs and pass it with `-ReportPath`.
```powershell
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\SummarizeAddressPointImportLog.ps1" -Root "<software directory>" -From "2026-10-24" -Until "2026-10-27" -ReportPath ".\AddressPoints_Import_Report.txt"
```

## Total the use per caller
Requests and megabytes (before compression) per account, `anonymous <address>` or `key <address>`, from the `CallerUsage` lines
the service writes once an hour. The counting refuses nothing. A service that is killed rather than stopped loses the last
period, and the host keeps a limited number of log files, so read them before they roll off. The output is personal data
(e-mails and addresses): keep it out of the repository and of issues. `-BulkOnly` totals only the routes of
[Bulk Read Routes.md](<../documentation/Bulk Read Routes.md>).
```powershell
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\ReadCallerUsage.ps1" .\ReadCallerUsage.ps1" -Root "<software directory>"
