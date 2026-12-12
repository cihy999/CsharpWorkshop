$ErrorActionPreference = "Stop"
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$errors = [System.Collections.Generic.List[string]]::new()

function Add-Error([string]$msg) {
    $errors.Add($msg)
}

Write-Host "== 1. Checking YAML Front Matter, H1, and no inter-note links in docs/topics/ =="
$topicDocs = Get-ChildItem -Path (Join-Path $repoRoot "docs/topics") -Recurse -Filter "*.md"
foreach ($doc in $topicDocs) {
    $rel = [System.IO.Path]::GetRelativePath($repoRoot, $doc.FullName)
    $content = Get-Content -LiteralPath $doc.FullName -Raw -Encoding UTF8

    # Check YAML Front Matter at top
    if ($content -notmatch '\A---\r?\n([\s\S]*?)\r?\n---(?:\r?\n|\z)') {
        Add-Error "FRONTMATTER: $rel missing YAML Front Matter at line 1"
    } else {
        $fm = $Matches[1]
        if ($fm -notmatch '(?m)^title:\s*\S+') {
            Add-Error "FRONTMATTER: $rel missing 'title:' field"
        }
        if ($fm -notmatch '(?m)^tags:\s*\S+') {
            Add-Error "FRONTMATTER: $rel missing 'tags:' field"
        }
    }

    # Check H1 heading
    if ($content -notmatch '(?m)^# \S+') {
        Add-Error "HEADING: $rel missing '# ' H1 heading"
    }

    # Check no inter-note .md links pointing to other docs/topics/*.md
    $rx = '\[[^\]]+\]\((?:<([^>]+)>|([^)\s]+))\)'
    foreach ($m in [regex]::Matches($content, $rx)) {
        $rawTarget = if ($m.Groups[1].Success) { $m.Groups[1].Value } else { $m.Groups[2].Value }
        if ($rawTarget -match '^(https?:|mailto:|#)') { continue }
        $pathPart = [System.Uri]::UnescapeDataString(($rawTarget -split '#', 2)[0])
        if ($pathPart -match '\.md$') {
            $resolved = [System.IO.Path]::GetFullPath((Join-Path $doc.DirectoryName $pathPart))
            $topicsRoot = [System.IO.Path]::GetFullPath((Join-Path $repoRoot "docs/topics"))
            if ($resolved.StartsWith($topicsRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
                Add-Error "INTER-NOTE-LINK: $rel -> $rawTarget (notes under docs/topics/ must not link to each other)"
            }
        }
    }
}

Write-Host "== 2. Checking local links, anchors, and .scratch/ references =="
$auditFiles = [System.Collections.Generic.List[string]]::new()
$auditFiles.Add((Join-Path $repoRoot "README.md"))
Get-ChildItem -Path (Join-Path $repoRoot "docs/topics") -Recurse -File | Where-Object { $_.Extension -in ".md", ".html" } | ForEach-Object { $auditFiles.Add($_.FullName) }
Get-ChildItem -Path (Join-Path $repoRoot "samples") -Recurse -Filter "README.md" | ForEach-Object { $auditFiles.Add($_.FullName) }

$checkedLinks = 0
foreach ($full in $auditFiles) {
    $rel = [System.IO.Path]::GetRelativePath($repoRoot, $full)
    $dir = Split-Path $full -Parent
    $content = Get-Content -LiteralPath $full -Raw -Encoding UTF8

    if ($rel -ne "README.md" -and $content -match '\.scratch') {
        Add-Error "SCRATCH-REF: $rel contains '.scratch' reference"
    }

    $targets = [System.Collections.Generic.List[string]]::new()
    if ($full -match '\.md$') {
        $rx = '\[[^\]]+\]\((?:<([^>]+)>|([^)\s]+))\)'
        foreach ($m in [regex]::Matches($content, $rx)) {
            $targets.Add($(if ($m.Groups[1].Success) { $m.Groups[1].Value } else { $m.Groups[2].Value }))
        }
    } elseif ($full -match '\.html$') {
        $rx = '(?:href|src)="([^"]+)"'
        foreach ($m in [regex]::Matches($content, $rx)) {
            $targets.Add($m.Groups[1].Value)
        }
    }

    foreach ($rawTarget in $targets) {
        if ($rawTarget -match '^(https?:|mailto:|#)') { continue }
        $checkedLinks++
        $parts = $rawTarget -split '#', 2
        $relPath = [System.Uri]::UnescapeDataString($parts[0])
        $anchor = if ($parts.Count -gt 1) { $parts[1] } else { $null }
        $resolved = Join-Path $dir $relPath
        if (-not (Test-Path -LiteralPath $resolved)) {
            Add-Error "BROKEN-LINK: $rel -> $rawTarget (missing file)"
            continue
        }
        if ($anchor) {
            $targetContent = Get-Content -LiteralPath $resolved -Raw -Encoding UTF8
            if ($targetContent -notmatch ("id=`"" + [regex]::Escape($anchor) + "`"")) {
                Add-Error "BROKEN-ANCHOR: $rel -> $rawTarget (missing id=`"$anchor`")"
            }
        }
    }
}
Write-Host "Checked $($topicDocs.Count) topic docs and $checkedLinks local links."

if ($errors.Count -gt 0) {
    Write-Host ""
    Write-Host "FAILED with $($errors.Count) error(s):" -ForegroundColor Red
    foreach ($e in $errors) {
        Write-Host "  - $e" -ForegroundColor Red
    }
    exit 1
}

Write-Host ""
Write-Host "ALL CHECKS PASSED!" -ForegroundColor Green
