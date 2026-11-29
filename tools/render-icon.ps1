<#
.SYNOPSIS
    Renders Assets/EazyMarkdown.svg into a transparent PNG and a multi-size
    Windows ICO. Re-run this after editing the SVG.

.NOTES
    Requirements:
      - Microsoft Edge (headless rendering)
      - Python 3 with Pillow
#>
[CmdletBinding()]
param(
    [string]$EdgePath = '',
    [string]$Python = 'python'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$assets = Join-Path $root 'Assets'
$svg = Join-Path $assets 'EazyMarkdown.svg'
$png = Join-Path $assets 'icon-256.png'
$ico = Join-Path $assets 'EazyMarkdown.ico'

if (-not (Test-Path $svg)) {
    throw "SVG not found: $svg"
}

if ([string]::IsNullOrWhiteSpace($EdgePath)) {
    $candidates = @(
        'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe',
        'C:\Program Files\Microsoft\Edge\Application\msedge.exe'
    )
    $EdgePath = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if ([string]::IsNullOrWhiteSpace($EdgePath) -or -not (Test-Path $EdgePath)) {
    throw 'Microsoft Edge was not found. Pass -EdgePath explicitly.'
}

$tempDir = Join-Path $env:TEMP ('eazymarkdown-icon-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force -Path $tempDir | Out-Null

try {
    $htmlPath = Join-Path $tempDir 'icon.html'
    $userDataDir = Join-Path $tempDir 'profile'
    $svgUrl = (New-Object System.Uri $svg).AbsoluteUri

    @"
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8" />
<style>
  html, body {
    width: 256px;
    height: 256px;
    margin: 0;
    padding: 0;
    overflow: hidden;
    background: transparent;
  }
  img {
    display: block;
    width: 256px;
    height: 256px;
  }
</style>
</head>
<body>
  <img src="$svgUrl" alt="EazyMarkdown" />
</body>
</html>
"@ | Set-Content -Path $htmlPath -Encoding utf8

    if (Test-Path $png) {
        Remove-Item $png -Force
    }

    $htmlUrl = (New-Object System.Uri $htmlPath).AbsoluteUri
    & $EdgePath `
        --headless=new `
        --disable-gpu `
        --no-sandbox `
        --hide-scrollbars `
        --default-background-color=00000000 `
        --force-device-scale-factor=1 `
        --window-size=256,256 `
        "--user-data-dir=$userDataDir" `
        "--screenshot=$png" `
        $htmlUrl | Out-Null

    if (-not (Test-Path $png)) {
        throw 'Edge did not produce icon-256.png.'
    }

    $pythonCode = @"
from PIL import Image
im = Image.open(r'$png').convert('RGBA')
im.save(r'$ico', format='ICO', sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)])
print('ICO written:', r'$ico')
"@

    & $Python -c $pythonCode
    if ($LASTEXITCODE -ne 0) {
        throw 'Pillow failed to build the ICO.'
    }
}
finally {
    Remove-Item $tempDir -Recurse -Force -ErrorAction SilentlyContinue
}