<#
.SYNOPSIS
    Local code analysis: build, test, merge coverage, and enforce the per-project
    line-coverage gate. Mirrors the CI workflow (.github/workflows/Building-And-Testing.yml).

.DESCRIPTION
    Runs the same quality gates locally that CI runs on push/PR, so you can catch
    failures before pushing:
      1. dotnet restore / build
      2. dotnet test with XPlat Code Coverage (using CodeCoverage.runsettings)
      3. Merge coverage into a single Cobertura report (ReportGenerator)
      4. Enforce a minimum per-project line-coverage threshold (excluding DTO/console)
      5. Generate a human-readable HTML + text summary report

.PARAMETER Threshold
    Minimum line-coverage percentage each project must meet. Default: 80.

.PARAMETER Configuration
    Build configuration. Default: Debug.

.PARAMETER NoBuild
    Skip restore/build and reuse existing binaries (faster re-runs of tests).

.PARAMETER OpenReport
    Open the generated HTML coverage report in the default browser when done.

.EXAMPLE
    ./scripts/analyze.ps1

.EXAMPLE
    ./scripts/analyze.ps1 -Threshold 85 -OpenReport
#>
[CmdletBinding()]
param(
    [int]$Threshold = 80,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug',
    [switch]$NoBuild,
    [switch]$OpenReport
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# --- Config ---------------------------------------------------------------
$repoRoot     = Split-Path -Parent $PSScriptRoot
$solution     = Join-Path $repoRoot 'LiPi.slnx'
$runsettings  = Join-Path $repoRoot 'CodeCoverage.runsettings'
$coverageDir  = Join-Path $repoRoot 'coverage'
$mergedDir    = Join-Path $coverageDir 'merged'
$reportDir    = Join-Path $coverageDir 'report'
$excluded     = @('LiPi.Dto', 'LiPi.Manual.ConsoleApp')

function Write-Step($msg) { Write-Host "`n=== $msg ===" -ForegroundColor Cyan }
function Fail($msg) { Write-Host "X $msg" -ForegroundColor Red; exit 1 }

Push-Location $repoRoot
try {
    if (-not (Test-Path $solution))    { Fail "Solution not found: $solution" }
    if (-not (Test-Path $runsettings)) { Fail "Runsettings not found: $runsettings" }

    # --- Clean previous coverage -----------------------------------------
    Write-Step 'Cleaning previous coverage output'
    if (Test-Path $coverageDir) { Remove-Item $coverageDir -Recurse -Force }

    # --- Restore & build --------------------------------------------------
    if (-not $NoBuild) {
        Write-Step 'Restoring'
        dotnet restore $solution
        if ($LASTEXITCODE -ne 0) { Fail 'Restore failed' }

        Write-Step "Building ($Configuration)"
        dotnet build $solution --no-restore -c $Configuration
        if ($LASTEXITCODE -ne 0) { Fail 'Build failed' }
    }

    # --- Test with coverage ----------------------------------------------
    Write-Step 'Running tests with coverage'
    $buildFlag = if ($NoBuild) { '' } else { '--no-build' }
    dotnet test $solution $buildFlag -c $Configuration `
        --verbosity normal `
        --settings $runsettings `
        --collect:"XPlat Code Coverage" `
        --logger trx `
        --results-directory $coverageDir
    if ($LASTEXITCODE -ne 0) { Fail 'Tests failed' }

    # --- Ensure ReportGenerator ------------------------------------------
    Write-Step 'Ensuring ReportGenerator tool'
    if (-not (Get-Command reportgenerator -ErrorAction SilentlyContinue)) {
        dotnet tool install --global dotnet-reportgenerator-globaltool | Out-Null
        $env:PATH += [IO.Path]::PathSeparator + (Join-Path $HOME '.dotnet/tools')
    }

    # --- Merge coverage ---------------------------------------------------
    Write-Step 'Merging coverage reports'
    reportgenerator `
        -reports:"$coverageDir/**/coverage.cobertura.xml" `
        -targetdir:"$mergedDir" `
        -reporttypes:Cobertura
    if ($LASTEXITCODE -ne 0) { Fail 'Coverage merge failed' }

    reportgenerator `
        -reports:"$mergedDir/Cobertura.xml" `
        -targetdir:"$reportDir" `
        -reporttypes:"Html;TextSummary" | Out-Null

    # --- Enforce per-project gate ----------------------------------------
    Write-Step "Enforcing $Threshold% per-project line coverage"
    [xml]$report = Get-Content (Join-Path $mergedDir 'Cobertura.xml')
    $min = $Threshold / 100
    $failed = @()

    foreach ($pkg in $report.SelectNodes('//package')) {
        $name = $pkg.name
        if ($excluded -contains $name) {
            Write-Host "- $name (excluded)" -ForegroundColor DarkGray
            continue
        }
        $rate = [double]$pkg.GetAttribute('line-rate')
        $pct  = [math]::Round($rate * 100, 1)
        if ($rate -lt $min) {
            $failed += "$name = $pct%"
            Write-Host "X $name = $pct% (below $Threshold%)" -ForegroundColor Red
        }
        else {
            Write-Host "OK $name = $pct%" -ForegroundColor Green
        }
    }

    Write-Host ''
    if ($failed.Count -gt 0) {
        Write-Host "Coverage gate FAILED for: $($failed -join ', ')" -ForegroundColor Red
        $exit = 1
    }
    else {
        Write-Host "All non-excluded projects meet the $Threshold% line-coverage gate." -ForegroundColor Green
        $exit = 0
    }

    $htmlIndex = Join-Path $reportDir 'index.html'
    Write-Host "`nHTML report: $htmlIndex" -ForegroundColor Yellow
    if ($OpenReport -and (Test-Path $htmlIndex)) { Start-Process $htmlIndex }

    exit $exit
}
finally {
    Pop-Location
}
