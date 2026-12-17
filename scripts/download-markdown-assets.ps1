param(
    [switch]$Apply,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$gamesRoot = Join-Path $root "games"
$allowedTypes = @{
    "image/jpeg" = ".jpg"
    "image/png" = ".png"
    "image/gif" = ".gif"
    "image/webp" = ".webp"
    "image/svg+xml" = ".svg"
    "image/avif" = ".avif"
    "video/mp4" = ".mp4"
    "video/webm" = ".webm"
    "audio/mpeg" = ".mp3"
    "audio/wav" = ".wav"
    "application/pdf" = ".pdf"
}

$summary = [ordered]@{
    mode = if ($Apply) { "apply" } else { "dry-run" }
    gameFolders = 0
    markdownFiles = 0
    directUrlsFound = 0
    downloaded = 0
    reused = 0
    skipped = 0
    failed = 0
    replacedLinks = 0
}

$AddTypeStatus = Add-Type -AssemblyName System.Net.Http -ErrorAction SilentlyContinue
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(15)
$client.DefaultRequestHeaders.UserAgent.ParseAdd("GameResearchAssetPreserver/1.0")

function Get-SafeBaseName {
    param([Uri]$Uri)

    $name = [IO.Path]::GetFileName([Uri]::UnescapeDataString($Uri.AbsolutePath))
    if (-not $name) { return "asset" }
    $name = [regex]::Replace($name, '[<>:"/\\|?*\x00-\x1F]', "_")
    if ($name.Length -gt 100) { $name = $name.Substring(0, 100) }
    return [IO.Path]::GetFileNameWithoutExtension($name)
}

function Get-ContentExtension {
    param([string]$Url, [string]$ContentType)

    $cleanType = ($ContentType -split ";")[0].Trim().ToLowerInvariant()
    if ($allowedTypes.ContainsKey($cleanType)) {
        return $allowedTypes[$cleanType]
    }

    try {
        $path = ([Uri]$Url).AbsolutePath
        $ext = [IO.Path]::GetExtension([Uri]::UnescapeDataString($path)).ToLowerInvariant()
        if ($allowedTypes.Values -contains $ext) { return $ext }
    } catch {}
    return $null
}

function Test-SuspiciousContent {
    param([byte[]]$Bytes, [string]$ContentType)

    if (-not $Bytes -or $Bytes.Length -lt 32) { return $true }
    $text = [Text.Encoding]::ASCII.GetString($Bytes, 0, [Math]::Min($Bytes.Length, 512)).ToLowerInvariant()
    if ($text.Contains("<html") -or $text.Contains("<!doctype") -or $text.Contains("age gate")) { return $true }
    return $false
}

$gameFolders = Get-ChildItem $gamesRoot -Directory
$summary.gameFolders = $gameFolders.Count

foreach ($folder in $gameFolders) {
    $assetsRoot = Join-Path $folder.FullName "assets"
    $manifestPath = Join-Path $assetsRoot "manifest.json"
    $manifest = @()
    if (Test-Path $manifestPath) {
        try { $manifest = @(Get-Content $manifestPath -Raw | ConvertFrom-Json) } catch { $manifest = @() }
    }
    $manifestByUrl = @{}
    foreach ($entry in $manifest) {
        if ($entry.original_url) { $manifestByUrl[$entry.original_url] = $entry }
    }

    $markdownFiles = Get-ChildItem $folder.FullName -Filter "*.md" -File
    $summary.markdownFiles += $markdownFiles.Count

    foreach ($md in $markdownFiles) {
        $text = Get-Content $md.FullName -Raw
        $replacements = @{}
        $matches = [regex]::Matches($text, '(?<prefix>!?\[[^\]]*\]\()(?<url>https?://[^)\s]+)(?<suffix>\))')
        foreach ($match in $matches) {
            $url = $match.Groups["url"].Value
            try {
                $urlPath = ([Uri]$url).AbsolutePath
                $urlExt = [IO.Path]::GetExtension([Uri]::UnescapeDataString($urlPath)).ToLowerInvariant()
                if ($allowedTypes.Values -notcontains $urlExt) {
                    continue
                }
            } catch {
                continue
            }

            try {
                $uri = [Uri]$url
                $headOrGet = $client.GetAsync($uri, [System.Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
                if (-not $headOrGet.IsSuccessStatusCode) {
                    $summary.skipped++
                    continue
                }

                $contentType = $headOrGet.Content.Headers.ContentType.MediaType
                $ext = Get-ContentExtension -Url $url -ContentType $contentType
                if (-not $ext) {
                    $summary.skipped++
                    $headOrGet.Dispose()
                    continue
                }
                $summary.directUrlsFound++

                if (-not $Apply) {
                    $summary.skipped++
                    $headOrGet.Dispose()
                    continue
                }

                $bytes = $headOrGet.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
                $headOrGet.Dispose()
                if (Test-SuspiciousContent -Bytes $bytes -ContentType $contentType) {
                    $summary.skipped++
                    continue
                }
                if ($bytes.Length -gt 100MB) {
                    $summary.skipped++
                    continue
                }

                $sha = [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace("-", "").ToLowerInvariant()
                $base = Get-SafeBaseName -Uri $uri
                $fileName = "$($sha.Substring(0,12))-$base$ext"
                New-Item -ItemType Directory -Force -Path $assetsRoot | Out-Null
                $assetPath = Join-Path $assetsRoot $fileName

                if ((Test-Path $assetPath) -and -not $Force) {
                    $summary.reused++
                } else {
                    [IO.File]::WriteAllBytes($assetPath, $bytes)
                    $summary.downloaded++
                }

                $relative = "assets/$fileName"
                $replacements[$url] = $relative
                $entry = [ordered]@{
                    original_url = $url
                    local_path = $relative
                    sha256 = $sha
                    bytes = $bytes.Length
                    content_type = $contentType
                    source_markdown = $md.Name
                    downloaded_at = (Get-Date).ToString("yyyy-MM-ddTHH:mm:sszzz")
                }
                $manifestByUrl[$url] = [pscustomobject]$entry
                $summary.replacedLinks++
            } catch {
                $summary.failed++
                Write-Host "FAILED $url :: $($_.Exception.Message)" -ForegroundColor Yellow
            }
        }

        if ($Apply -and $replacements.Count -gt 0) {
            foreach ($pair in $replacements.GetEnumerator()) {
                $text = $text.Replace($pair.Key, $pair.Value)
            }
            [IO.File]::WriteAllText($md.FullName, $text, [Text.UTF8Encoding]::new($false))
        }
    }

    if ($Apply) {
        New-Item -ItemType Directory -Force -Path $assetsRoot | Out-Null
        $manifestValues = @($manifestByUrl.Values)
        $manifestValues |
            ConvertTo-Json -Depth 5 |
            Set-Content -Encoding UTF8 $manifestPath
    }
}

$summary | ConvertTo-Json -Depth 4
$client.Dispose()
