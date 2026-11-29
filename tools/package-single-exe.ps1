<#
.SYNOPSIS
    Builds a single-file, self-extracting EazyMarkdown.exe.

.DESCRIPTION
    WinUI 3 + Windows App SDK has runtime extraction constraints, so the reliable
    single-file deliverable is a small self-contained launcher with the complete
    portable app payload embedded as a ZIP. On first launch the payload is
    extracted to %LOCALAPPDATA%\EazyMarkdown\app-<version> and then started.
#>
[CmdletBinding()]
param(
    [string]$Version = '1.0.0',
    [string]$Configuration = 'Release',
    [string]$Runtime = 'win-x64'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$launcher = Join-Path $root 'launcher'
$payloadFolder = Join-Path $launcher 'payload-folder'
$payloadZip = Join-Path $launcher 'payload.zip'
$dist = Join-Path $root 'dist'
$finalExe = Join-Path $dist "EazyMarkdown-$Version-win-x64.exe"

Write-Host '1/4  Publishing portable WinUI 3 app...' -ForegroundColor Cyan
Remove-Item $payloadFolder -Recurse -Force -ErrorAction SilentlyContinue
dotnet publish (Join-Path $root 'EazyMarkdown.csproj') `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:Platform=x64 `
    -p:PublishSingleFile=false `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $payloadFolder `
    -v:minimal

if (-not (Test-Path (Join-Path $payloadFolder 'EazyMarkdown.exe'))) {
    throw 'Portable app publish failed: EazyMarkdown.exe not found.'
}

Write-Host '2/4  Building embedded payload...' -ForegroundColor Cyan
Remove-Item $payloadZip -Force -ErrorAction SilentlyContinue
Compress-Archive -Path (Join-Path $payloadFolder '*') -DestinationPath $payloadZip -CompressionLevel Optimal

Write-Host '3/4  Publishing single-file launcher...' -ForegroundColor Cyan
Remove-Item $dist -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $dist | Out-Null
dotnet publish (Join-Path $launcher 'EazyMarkdownLauncher.csproj') `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $dist `
    -v:minimal

$builtExe = Join-Path $dist 'EazyMarkdown.exe'
if (-not (Test-Path $builtExe)) {
    throw 'Launcher publish failed: EazyMarkdown.exe not found.'
}

Move-Item $builtExe $finalExe -Force
Get-ChildItem $dist -File | Where-Object { $_.Name -ne (Split-Path $finalExe -Leaf) } | Remove-Item -Force

Write-Host '4/4  Done.' -ForegroundColor Green
$file = Get-Item $finalExe
Write-Host ("Single EXE: {0} ({1:N1} MB)" -f $file.FullName, ($file.Length / 1MB)) -ForegroundColor Green