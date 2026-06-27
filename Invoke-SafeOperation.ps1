function Invoke-SafeOperation {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [scriptblock]$Operation,

        [string]$OperationName = "Unnamed",
        [string]$LogFile = "$env:TEMP\operations.log"
    )

    $timestamp = Get-Date -Format 'yyyy-MM-dd HH:mm:ss'
    try {
        Write-Verbose "Start: $OperationName"
        $result = & $Operation
        "$timestamp [OK] $OperationName" | Add-Content -Path $LogFile
        return $result
    }
    catch [System.UnauthorizedAccessException] {
        "$timestamp [BLAD] Brak uprawnien: $_" | Add-Content -Path $LogFile
        Write-Error "Brak uprawnien w '$OperationName'. Uruchom jako administrator."
    }
    catch {
        "$timestamp [BLAD] Nieoczekiwany: $_" | Add-Content -Path $LogFile
        Write-Error "Nieoczekiwany blad w '$OperationName': $_"
    }
}
