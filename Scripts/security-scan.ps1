<#
.SYNOPSIS
    Local security analysis for the LiPi solution. Runs fast dependency/security checks
    that need no extra tooling, plus an optional CodeQL scan.

.DESCRIPTION
    Runs layered security checks locally so you can catch issues before pushing:
      1. Vulnerable NuGet packages   (dotnet list package --vulnerable, JSON-parsed)
      2. Deprecated NuGet packages   (dotnet list package --deprecated, JSON-parsed)
      3. Secret scanning             (gitleaks, if available)
      4. Security-focused build      (Release build; surfaces analyzer/CA security warnings)
      5. (Optional) Full CodeQL scan (github/codeql database create + analyze) when the
         CodeQL CLI is available, using the 'security-and-quality' query suite. CodeQL
         doesn't run in CI: code scanning on a private repo needs GitHub Advanced Security.

    The fast checks (1-4) require no extra tooling beyond the .NET SDK (gitleaks is
    optional and skipped with a hint if missing). The CodeQL step is skipped with a
    hint if the 'codeql' CLI is not on PATH (or provided via -CodeqlPath).

.PARAMETER Full
    Run the full CodeQL database creation + analysis. Requires the CodeQL CLI.

.PARAMETER CodeqlPath
    Path to the codeql executable if it is not on PATH.

.PARAMETER Configuration
    Build configuration used for the security build / CodeQL trace. Default: Release.

.PARAMETER FailOnVulnerable
    Exit non-zero if any vulnerable package or leaked secret is found. Default: on.

.EXAMPLE
    ./scripts/security-scan.ps1

.EXAMPLE
    ./scripts/security-scan.ps1 -Full

.EXAMPLE
    ./scripts/security-scan.ps1 -Full -CodeqlPath 'C:\tools\codeql\codeql.exe'
#>
[CmdletBinding()]
param(
    [switch]$Full,
    [string]$CodeqlPath,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [bool]$FailOnVulnerable = $true
)

$ErrorActionPreference = 'Stop'

# --- Config ---------------------------------------------------------------
$repoRoot   = Split-Path -Parent $PSScriptRoot
$solution   = Join-Path $repoRoot 'LiPi.slnx'
$sarifDir   = Join-Path $repoRoot 'security'
$dbDir      = Join-Path $sarifDir 'codeql-db'
$sarifFile  = Join-Path $sarifDir 'codeql-results.sarif'

function Write-Step($msg) { Write-Host "`n=== $msg ===" -ForegroundColor Cyan }
function Fail($msg) { Write-Host "X $msg" -ForegroundColor Red; exit 1 }

# Parse 'dotnet list package' JSON output into flat vulnerable/deprecated records.
function Get-PackageFindings {
    param([string[]]$Arguments, [string]$Kind)

    $raw = dotnet list $solution package @Arguments --format json 2>&1
    $jsonText = ($raw | Out-String).Trim()
    if (-not $jsonText.StartsWith('{')) { return @() }   # older SDK / no JSON support

    $data = $jsonText | ConvertFrom-Json
    $findings = @()
    foreach ($project in $data.projects) {
        if (-not $project.frameworks) { continue }
        foreach ($fw in $project.frameworks) {
            foreach ($pkg in @($fw.topLevelPackages) + @($fw.transitivePackages)) {
                if (-not $pkg) { continue }
                if ($Kind -eq 'vulnerable' -and $pkg.vulnerabilities) {
                    foreach ($v in $pkg.vulnerabilities) {
                        $findings += [pscustomobject]@{
                            Project  = Split-Path $project.path -Leaf
                            Package  = $pkg.id
                            Resolved = $pkg.resolvedVersion
                            Severity = $v.severity
                            Advisory = $v.advisoryurl
                        }
                    }
                }
                elseif ($Kind -eq 'deprecated' -and $pkg.deprecationReasons) {
                    $findings += [pscustomobject]@{
                        Project  = Split-Path $project.path -Leaf
                        Package  = $pkg.id
                        Resolved = $pkg.resolvedVersion
                        Reasons  = ($pkg.deprecationReasons -join ', ')
                    }
                }
            }
        }
    }
    return $findings
}

$issues = @()

Push-Location $repoRoot
try {
    if (-not (Test-Path $solution)) { Fail "Solution not found: $solution" }

    # --- 1. Restore (needed for accurate package graph) ------------------
    Write-Step 'Restoring packages'
    dotnet restore $solution
    if ($LASTEXITCODE -ne 0) { Fail 'Restore failed' }

    # --- 2. Vulnerable packages (SCA, JSON-parsed) -----------------------
    Write-Step 'Scanning for vulnerable NuGet packages'
    $vuln = Get-PackageFindings -Arguments @('--vulnerable', '--include-transitive') -Kind 'vulnerable'
    if ($vuln.Count -gt 0) {
        $vuln | Format-Table Severity, Package, Resolved, Project -AutoSize | Out-String | Write-Host
        $high = @($vuln | Where-Object { $_.Severity -in @('High', 'Critical') })
        Write-Host ("Found {0} vulnerability finding(s), {1} High/Critical." -f $vuln.Count, $high.Count) -ForegroundColor Red
        $issues += "Vulnerable NuGet package(s): $($vuln.Count) finding(s)"
    }
    else {
        Write-Host 'No vulnerable packages.' -ForegroundColor Green
    }

    # --- 3. Deprecated packages (JSON-parsed, informational) -------------
    Write-Step 'Scanning for deprecated NuGet packages'
    $dep = Get-PackageFindings -Arguments @('--deprecated', '--include-transitive') -Kind 'deprecated'
    if ($dep.Count -gt 0) {
        $dep | Format-Table Package, Resolved, Reasons, Project -AutoSize | Out-String | Write-Host
        Write-Host "Note: $($dep.Count) deprecated package(s) found (informational)." -ForegroundColor Yellow
    }
    else {
        Write-Host 'No deprecated packages.' -ForegroundColor Green
    }

    # --- 4. Secret scanning ----------------------------------------------
    Write-Step 'Scanning for committed secrets'
    $gitleaks = Get-Command gitleaks -ErrorAction SilentlyContinue
    if (-not $gitleaks) {
        Write-Host 'gitleaks not found. Skipping secret scan.' -ForegroundColor Yellow
        Write-Host 'Install: winget install gitleaks  (or https://github.com/gitleaks/gitleaks/releases)' -ForegroundColor Yellow
    }
    else {
        New-Item -ItemType Directory -Path $sarifDir -Force | Out-Null
        $leaksReport = Join-Path $sarifDir 'gitleaks.sarif'
        # 'detect' scans git history; add --no-git to also scan the working tree only.
        gitleaks detect --source $repoRoot --report-format sarif --report-path $leaksReport --redact --exit-code 1
        if ($LASTEXITCODE -ne 0) {
            Write-Host "Secrets detected! See $leaksReport" -ForegroundColor Red
            $issues += 'Committed secret(s) detected by gitleaks'
        }
        else {
            Write-Host 'No secrets detected.' -ForegroundColor Green
        }
    }

    # --- 5. Security build (analyzers / CA rules) ------------------------
    Write-Step "Security build ($Configuration) -- surfacing analyzer warnings"
    $buildLog = dotnet build $solution -c $Configuration --no-restore `
        -warnaserror:false /p:EnableNETAnalyzers=true /p:AnalysisMode=AllEnabledByDefault 2>&1
    $buildLog | Write-Host
    if ($LASTEXITCODE -ne 0) { $issues += 'Security build failed' }
    $secWarnings = $buildLog | Select-String -Pattern 'warning CA\d{4}'
    if ($secWarnings) {
        Write-Host "`nSecurity-related analyzer warnings (CAxxxx):" -ForegroundColor Yellow
        $secWarnings | ForEach-Object { Write-Host "  $_" -ForegroundColor Yellow }
    }

    # --- 6. Optional full CodeQL scan ------------------------------------
    if ($Full) {
        Write-Step 'Running full CodeQL analysis'
        $codeql = if ($CodeqlPath) { $CodeqlPath }
                  elseif (Get-Command codeql -ErrorAction SilentlyContinue) { 'codeql' }
                  else { $null }

        if (-not $codeql) {
            Write-Host 'CodeQL CLI not found. Skipping full scan.' -ForegroundColor Yellow
            Write-Host 'Install it from https://github.com/github/codeql-action (or the CLI bundle)' -ForegroundColor Yellow
            Write-Host 'then re-run:  ./scripts/security-scan.ps1 -Full -CodeqlPath <path-to-codeql>' -ForegroundColor Yellow
        }
        else {
            if (Test-Path $dbDir) { Remove-Item $dbDir -Recurse -Force }
            New-Item -ItemType Directory -Path $sarifDir -Force | Out-Null

            Write-Host 'Creating CodeQL database (this traces a clean build)...' -ForegroundColor DarkGray
            & $codeql database create $dbDir `
                --language=csharp `
                --command="dotnet build $solution -c $Configuration --no-incremental" `
                --overwrite
            if ($LASTEXITCODE -ne 0) { $issues += 'CodeQL database creation failed' }
            else {
                Write-Host 'Analyzing with security-and-quality suite...' -ForegroundColor DarkGray
                & $codeql database analyze $dbDir `
                    'csharp-security-and-quality.qls' `
                    --format=sarifv2.1.0 `
                    --output=$sarifFile
                if ($LASTEXITCODE -ne 0) { $issues += 'CodeQL analysis failed' }
                else { Write-Host "SARIF results: $sarifFile" -ForegroundColor Yellow }
            }
        }
    }
    else {
        Write-Host "`n(Full CodeQL scan skipped. Add -Full to run it.)" -ForegroundColor DarkGray
    }

    # --- Summary ----------------------------------------------------------
    Write-Step 'Security summary'
    if ($issues.Count -gt 0) {
        $issues | ForEach-Object { Write-Host "X $_" -ForegroundColor Red }
        if ($FailOnVulnerable) { exit 1 }
    }
    else {
        Write-Host 'No blocking security issues detected.' -ForegroundColor Green
    }
    exit 0
}
finally {
    Pop-Location
}
