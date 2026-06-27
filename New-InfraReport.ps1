param(
    [string[]]$Servers = @('SRV-WEB01', 'SRV-DB01', 'SRV-APP01'),
    [string]$ReportPath = "$env:TEMP\infra-report.json"
)

# Load necessary functions
. ./Get-SystemHealth.ps1
. ./Invoke-SafeOperation.ps1
. ./Invoke-FleetDiagnostic.ps1

$localHealth = Invoke-SafeOperation -OperationName "System Health Check" -Operation {
    Get-SystemHealth -ScanType Full
}

$fleetResults = Invoke-SafeOperation -OperationName "Fleet Diagnostic" -Operation {
    Invoke-FleetDiagnostic -Servers $Servers
}

$report = [PSCustomObject]@{
    Timestamp = Get-Date -Format 'o'
    LocalHealth = $localHealth
    FleetResults = $fleetResults | ConvertFrom-Json
    Summary = @{
        TotalServers = $Servers.Length
        Online = ($fleetResults | ConvertFrom-Json | Where-Object { $_.Status -eq 'Online' }).Count
    }
}

$report | ConvertTo-Json -Depth 4 | Out-File -FilePath $ReportPath
$report | Format-Table
