<#
.SYNOPSIS
    Keeps .slnx solution folders in sync with files on disk for Docs/ and .github/.

.DESCRIPTION
    Scans the Docs/ and .github/ directories for non-.gitkeep files and regenerates
    the matching <Folder> entries in LiPi.slnx. Run after adding, renaming, or
    deleting files in those folders.

.EXAMPLE
    .\_Automation\Sync-SlnxFolders.ps1
    .\_Automation\Sync-SlnxFolders.ps1 -WhatIf
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [string]$SlnxPath = (Join-Path $PSScriptRoot '..\LiPi.slnx')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path (Split-Path $SlnxPath -Parent)).Path

function Get-RelativeFiles([string]$Folder) {
    $full = Join-Path $repoRoot $Folder
    if (-not (Test-Path $full)) { return @() }
    @(
        Get-ChildItem $full -Recurse -File |
            Where-Object { $_.Name -ne '.gitkeep' } |
            ForEach-Object {
                $_.FullName.Substring($repoRoot.Length + 1).Replace('\', '/')
            } |
            Sort-Object
    )
}

function Build-FolderXml([string]$FolderName, [string]$DiskPath, [string]$Pad) {
    [string[]]$files = Get-RelativeFiles $DiskPath
    $fullDiskPath = Join-Path $repoRoot $DiskPath

    # Get immediate subdirectories on disk
    $subDirs = @()
    if (Test-Path $fullDiskPath) {
        $subDirs = @(Get-ChildItem $fullDiskPath -Directory | Sort-Object Name)
    }

    if ($files.Count -eq 0 -and $subDirs.Count -eq 0) { return '' }

    $inner = $Pad + '  '
    $sb = [System.Text.StringBuilder]::new()

    $rootFiles = [System.Collections.Generic.List[string]]::new()
    $subs = [ordered]@{}

    foreach ($f in $files) {
        $remainder = $f.Substring($DiskPath.Length + 1)
        $parts = $remainder -split '/'
        if ($parts.Count -eq 1) {
            $rootFiles.Add($f)
        }
        else {
            $subName = $parts[0]
            if (-not $subs.Contains($subName)) {
                $subs[$subName] = [System.Collections.Generic.List[string]]::new()
            }
            $subs[$subName].Add($f)
        }
    }

    # Parent folder with only root-level files
    if ($rootFiles.Count -gt 0) {
        [void]$sb.AppendLine("$Pad<Folder Name=`"/$FolderName/`">")
        foreach ($f in $rootFiles) {
            [void]$sb.AppendLine("$inner<File Path=`"$f`" />")
        }
        [void]$sb.AppendLine("$Pad</Folder>")
    }
    else {
        [void]$sb.AppendLine("$Pad<Folder Name=`"/$FolderName/`" />")
    }

    # Subdirectories as sibling Folder elements with full path in Name
    foreach ($dir in $subDirs) {
        $subName = $dir.Name
        if ($subs.Contains($subName)) {
            [void]$sb.AppendLine("$Pad<Folder Name=`"/$FolderName/$subName/`">")
            foreach ($f in $subs[$subName]) {
                [void]$sb.AppendLine("$inner<File Path=`"$f`" />")
            }
            [void]$sb.AppendLine("$Pad</Folder>")
        }
        else {
            [void]$sb.AppendLine("$Pad<Folder Name=`"/$FolderName/$subName/`" />")
        }
    }

    return $sb.ToString().TrimEnd("`r", "`n")
}

# ── Main ─────────────────────────────────────────────────────────────────────

[xml]$xml = Get-Content $SlnxPath -Raw
$root = $xml.Solution

$syncFolders = [ordered]@{
    '.Docs'   = 'Docs'
    '.github' = '.github'
}

foreach ($name in $syncFolders.Keys) {
    $disk = $syncFolders[$name]

    # Remove all existing folder nodes for this section (parent + subfolders)
    $existing = @($root.Folder | Where-Object { $_.Name -eq "/$name/" -or $_.Name -like "/$name/*" })
    foreach ($node in $existing) {
        [void]$root.RemoveChild($node)
    }

    [string[]]$files = Get-RelativeFiles $disk
    $diskFullPath = Join-Path $repoRoot $disk
    $hasDirs = (Test-Path $diskFullPath) -and @(Get-ChildItem $diskFullPath -Directory).Count -gt 0
    if ($files.Count -eq 0 -and -not $hasDirs) { continue }

    $newXml = Build-FolderXml -FolderName $name -DiskPath $disk -Pad '  '
    $frag = $xml.CreateDocumentFragment()
    $frag.InnerXml = $newXml
    [void]$root.AppendChild($frag)
}

if ($PSCmdlet.ShouldProcess($SlnxPath, 'Update solution folder entries')) {
    # Save with proper indentation
    $utf8NoBom = [System.Text.UTF8Encoding]::new($false)
    $settings = [System.Xml.XmlWriterSettings]@{
        Indent              = $true
        IndentChars         = '  '
        OmitXmlDeclaration  = $true
        NewLineOnAttributes = $false
        Encoding            = $utf8NoBom
    }
    # Reformat by re-parsing the modified XML
    $reformatted = [xml]$xml.OuterXml
    $ms = [System.IO.MemoryStream]::new()
    $writer = [System.Xml.XmlWriter]::Create($ms, $settings)
    try {
        $reformatted.Save($writer)
        $writer.Flush()
        $result = [System.Text.Encoding]::UTF8.GetString($ms.ToArray())
    }
    finally { $writer.Dispose(); $ms.Dispose() }
    Set-Content -Path $SlnxPath -Value "$result`n" -NoNewline -Encoding utf8NoBOM

    $docCount    = @(Get-RelativeFiles 'Docs').Count
    $githubCount = @(Get-RelativeFiles '.github').Count
    Write-Host "Synced $docCount Docs file(s) and $githubCount .github file(s) into $SlnxPath" -ForegroundColor Green
}