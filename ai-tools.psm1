function Get-DiskSpace {
    <#
    .SYNOPSIS
    Zwraca informacje o dyskach w formacie JSON (MCP-ready)
    #>
    Get-CimInstance Win32_LogicalDisk -Filter "DriveType=3" |
    Select-Object DeviceID,
    @{N='SizeGB'; E={[math]::Round($_.Size/1GB, 1)}},
    @{N='FreeGB'; E={[math]::Round($_.FreeSpace/1GB, 1)}},
    @{N='UsedPercent';E={[math]::Round(($_.Size - $_.FreeSpace) / $_.Size * 100, 1)}} |
    ConvertTo-Json
}

function Get-ServiceStatus {
    <#
    .SYNOPSIS
    Sprawdza status serwisu Windows (MCP-callable)
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$ServiceName
    )

    $service = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($service) {
        [PSCustomObject]@{
            Name = $service.Name
            DisplayName = $service.DisplayName
            Status = $service.Status.ToString()
            StartType = $service.StartType.ToString()
        } | ConvertTo-Json
    } else {
        @{ Error = "Serwis '$ServiceName' nie istnieje" } | ConvertTo-Json
    }
}

Export-ModuleMember -Function Get-DiskSpace, Get-ServiceStatus
