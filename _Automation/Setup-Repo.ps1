<#
.SYNOPSIS
    One-time repo setup: configures Git hooks path and renormalizes line endings.

.EXAMPLE
    .\_Automation\Setup-Repo.ps1
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent

Push-Location $repoRoot
try {
    # Point Git to the shared hooks folder
    git config core.hooksPath .githooks
    Write-Host 'Git hooks path set to .githooks/' -ForegroundColor Green

    # Renormalize line endings for any existing files
    git add --renormalize .
    Write-Host 'Line endings renormalized' -ForegroundColor Green
}
finally { Pop-Location }
