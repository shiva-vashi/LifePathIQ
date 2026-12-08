# ──────────────────────────────────────────────────────────────────
# deploy-env.ps1
# Sets environment variables on an Azure Container App from a .env file.
# Usage: ./deploy-env.ps1 -AppName sv-dev -ResourceGroup sv-dev -EnvFile .env
# ──────────────────────────────────────────────────────────────────

param(
    [Parameter(Mandatory = $true)]
    [string]$AppName,

    [Parameter(Mandatory = $true)]
    [string]$ResourceGroup,

    [Parameter(Mandatory = $false)]
    [string]$EnvFile = ".env"
)

if (-not (Test-Path $EnvFile)) {
    Write-Error "Env file not found: $EnvFile"
    exit 1
}

$envVars = @()

Get-Content $EnvFile | ForEach-Object {
    $line = $_.Trim()

    # Skip comments and blank lines
    if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) {
        return
    }

    # Parse KEY=VALUE
    $parts = $line -split "=", 2
    if ($parts.Length -eq 2) {
        $key = $parts[0].Trim()
        $value = $parts[1].Trim().Trim('"').Trim("'")

        if (-not [string]::IsNullOrWhiteSpace($key)) {
            $envVars += "$key=$value"
        }
    }
}

if ($envVars.Count -eq 0) {
    Write-Warning "No environment variables found in $EnvFile"
    exit 0
}

Write-Host "Setting $($envVars.Count) environment variable(s) on $AppName..." -ForegroundColor Cyan
Write-Host ""

foreach ($var in $envVars) {
    $key = ($var -split "=", 2)[0]
    Write-Host "  $key" -ForegroundColor DarkGray
}

Write-Host ""

az containerapp update `
    -n $AppName `
    -g $ResourceGroup `
    --set-env-vars @envVars

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "Environment variables updated successfully." -ForegroundColor Green
} else {
    Write-Error "Failed to update environment variables."
    exit 1
}
