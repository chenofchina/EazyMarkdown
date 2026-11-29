param(
    [string]$PackageName = "MaogeDev.EazyMarkdown",
    [string]$Publisher = "CN=Maoge Dev",
    [string]$Output = "",
    [switch]$Register
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$layout = Join-Path $repo "msix\layout"
$publish = Join-Path $repo "msix\publish"
$makeappx = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\makeappx.exe"

if (-not (Test-Path $makeappx)) {
    $found = Get-ChildItem "C:\Program Files (x86)\Windows Kits\10\bin" -Recurse -Filter makeappx.exe -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -match "\\x64\\" } |
        Select-Object -First 1
    if (-not $found) { throw "makeappx.exe not found. Install the Windows SDK." }
    $makeappx = $found.FullName
}

if (-not $Output) {
    $Output = Join-Path $repo "dist\EazyMarkdown-1.0.0-x64.msix"
}

Remove-Item $layout, $publish -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $layout, $publish | Out-Null

Write-Host "1/4 Publishing app payload..."
dotnet publish (Join-Path $repo "EazyMarkdown.csproj") `
    -c Release -p:Platform=x64 -r win-x64 --self-contained true `
    -p:WindowsPackageType=None `
    -o $publish -v:minimal
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

Write-Host "2/4 Building MSIX layout..."
Copy-Item (Join-Path $publish "*") $layout -Recurse -Force
New-Item -ItemType Directory -Force -Path (Join-Path $layout "Assets") | Out-Null
Copy-Item (Join-Path $repo "msix\Assets\*") (Join-Path $layout "Assets") -Force

$manifest = Get-Content (Join-Path $repo "msix\AppxManifest.template.xml") -Raw
$manifest = $manifest.Replace("__PACKAGE_NAME__", $PackageName).Replace("__PUBLISHER__", $Publisher)
Set-Content (Join-Path $layout "AppxManifest.xml") $manifest -Encoding UTF8

Write-Host "3/4 Packing MSIX (package name: $PackageName)..."
New-Item -ItemType Directory -Force -Path (Split-Path $Output) | Out-Null
& $makeappx pack /d $layout /p $Output /o
if ($LASTEXITCODE -ne 0) { throw "makeappx failed." }

Write-Host "4/4 Done."
Get-Item $Output | Select-Object FullName, @{n="MB";e={[math]::Round($_.Length/1MB,2)}}

$uploadRoot = Join-Path $env:TEMP ("msixupload-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $uploadRoot | Out-Null
Copy-Item $Output $uploadRoot -Force
$uploadPath = [IO.Path]::ChangeExtension($Output, ".msixupload")
$zipPath = [IO.Path]::ChangeExtension($Output, ".zip")
Remove-Item $uploadPath, $zipPath -Force -ErrorAction SilentlyContinue
Compress-Archive -Path (Join-Path $uploadRoot "*") -DestinationPath $zipPath -CompressionLevel Optimal
Move-Item $zipPath $uploadPath -Force
Remove-Item $uploadRoot -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Store upload: $uploadPath"

if ($Register) {
    Write-Host "Registering loose layout for local testing..."
    try {
        Add-AppxPackage -Register (Join-Path $layout "AppxManifest.xml") -ForceUpdateFromAnyVersion
        $pkg = Get-AppxPackage -Name $PackageName | Select-Object -First 1
        if ($pkg) {
            Write-Host "Registered: $($pkg.PackageFullName)"
            Write-Host "Launch: explorer.exe shell:AppsFolder\$($pkg.PackageFamilyName)!App"
        }
    }
    catch {
        Write-Warning "Loose registration failed. This does not affect the Store package: $($_.Exception.Message)"
    }
}