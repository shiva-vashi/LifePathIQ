#!/usr/bin/env pwsh
# Import gita-comments.json into Azure Table Storage (GitaCommentTracker table)
# Uses OAuth2 bearer token via 'az account get-access-token'

$TenantId = "641aa4fb-a00c-4079-a3a6-30822a57d655"
$TableUrl = "https://svdevstorageacc.table.core.windows.net/GitaCommentTracker"
$jsonPath = "C:\Users\vmasin703\Downloads\gita-comments.json"

# Login to correct tenant
Write-Host "Logging into Azure (tenant: $TenantId)..." -ForegroundColor Cyan
az logout 2>$null
az login --tenant $TenantId --scope "https://storage.azure.com/.default" --use-device-code

# Get OAuth2 token for Azure Storage
$tokenResponse = az account get-access-token --resource "https://storage.azure.com/" --tenant $TenantId -o json | ConvertFrom-Json
$accessToken = $tokenResponse.accessToken

if (-not $accessToken) {
    Write-Host "Failed to acquire access token. Exiting." -ForegroundColor Red
    exit 1
}

Write-Host "Token acquired successfully." -ForegroundColor Green

$json = Get-Content $jsonPath -Raw | ConvertFrom-Json

$count = 0
foreach ($prop in $json.PSObject.Properties) {
    $verseId = $prop.Name
    foreach ($c in $prop.Value) {
        $rowKey = [Guid]::NewGuid().ToString()
        $dateStr = ([DateTime]$c.Date).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ")

        $body = @{
            PartitionKey = $verseId
            RowKey       = $rowKey
            UserName     = $c.UserName
            Comment      = $c.Comment
            CommentDate  = $dateStr
            "CommentDate@odata.type" = "Edm.DateTime"
        } | ConvertTo-Json

        $headers = @{
            "Authorization" = "Bearer $accessToken"
            "Content-Type"  = "application/json"
            "Accept"        = "application/json;odata=nometadata"
            "x-ms-version"  = "2020-12-06"
            "x-ms-date"     = [DateTime]::UtcNow.ToString("R")
        }

        try {
            Invoke-RestMethod -Uri $TableUrl -Method Post -Headers $headers -Body $body
            $count++
            Write-Host "Inserted comment for verse $verseId ($count)"
        }
        catch {
            Write-Host "Failed for verse $verseId : $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

Write-Host "`nDone. Imported $count comments into GitaCommentTracker."
