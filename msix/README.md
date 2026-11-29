# EazyMarkdown MSIX packaging

This is the Microsoft Store signing path. The Store signs the uploaded package; the file you upload must stay unsigned.

## 1. Reserve an MSIX product in Partner Center

In Partner Center:

1. Apps and games → New product → **MSIX or PWA app**
2. Reserve the name `EazyMarkdown`
3. Open **Product management → Product identity**
4. Copy these exact values:
   - **Package/Identity/Name**
   - **Package/Identity/Publisher**
   - **Package/Properties/PublisherDisplayName**

The existing Win32/EXE product and the MSIX product cannot use the same app name. The certification report says to delete the Win32 name first if you want to reuse it.

## 2. Build the package with those values

From the repository root:

```powershell
.\tools\package-msix.ps1 `
  -PackageName "PASTE_PACKAGE_IDENTITY_NAME_HERE" `
  -Publisher "CN=PASTE_PUBLISHER_HERE" `
  -Output "dist\EazyMarkdown-1.0.0-x64.msix"
```

Outputs:

- `dist\EazyMarkdown-1.0.0-x64.msix`
- `dist\EazyMarkdown-1.0.0-x64.msixupload` (a ZIP containing the `.msix`)

## 3. Upload

Partner Center → your MSIX app → Packages → upload the `.msixupload` or `.msix`.

Leave the package unsigned. The Store re-signs it with a Microsoft certificate.

## Local testing

Installing an unsigned package needs Windows developer mode or sideloading enabled. The `-Register` switch registers the loose layout for local testing:

```powershell
.\tools\package-msix.ps1 -PackageName "..." -Publisher "CN=..." -Register
```

This is optional. A local sideload failure does not prevent Store ingestion.

## Important

- Use the exact `Publisher` string from Partner Center, including the full `CN=...`.
- Use package version `1.0.0.0` for the first submission. Later submissions need a higher version.
- Do not sign the upload copy. Partner Center rejects packages signed by other certificates.
- After MSIX submission, the package URL, `/S` install parameter and EXE return codes are no longer used.