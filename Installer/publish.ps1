<#
.SYNOPSIS
    Kademeli Eğitim Platformu WinForms uygulamasını taşınabilir (self-contained, win-x64)
    olarak Installer\publish klasörüne derler ve isteğe bağlı Authenticode dijital imza uygular.

.EXAMPLE
    .\Installer\publish.ps1

.EXAMPLE
    .\Installer\publish.ps1 -Version 1.0.1 -CertificatePath .\cert.pfx -CertificatePassword $env:CERT_PASS
#>

[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$Version = "",
    [string]$CertificatePath = "",
    [string]$CertificatePassword = "",
    [string]$TimestampUrl = "http://timestamp.digicert.com"
)

$ErrorActionPreference = "Stop"

$installerDir = $PSScriptRoot
$repoRoot = Split-Path -Parent $installerDir
$csprojPath = Join-Path $repoRoot "KademeliEgitimPlatformu.csproj"
$publishDir = Join-Path $installerDir "publish"
$pgCtlPath = Join-Path $installerDir "Prerequisites\pgsql\bin\pg_ctl.exe"
$initDbPath = Join-Path $installerDir "Prerequisites\pgsql\bin\initdb.exe"

if (-not (Test-Path $csprojPath)) {
    throw "Proje dosyası bulunamadı: $csprojPath"
}

Write-Host "=== Kademeli Eğitim Platformu Yayınlama (Self-Contained $Runtime) ===" -ForegroundColor Cyan

if (Test-Path $publishDir) {
    Write-Host "Önceki publish klasörü temizleniyor: $publishDir" -ForegroundColor Yellow
    Remove-Item -Path $publishDir -Recurse -Force
}

New-Item -ItemType Directory -Path $publishDir -Force | Out-Null

$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"

$publishArgs = @(
    "publish", $csprojPath,
    "-c", $Configuration,
    "-r", $Runtime,
    "--self-contained", "true",
    "-p:PublishSingleFile=false",
    "-p:PublishReadyToRun=true",
    "-p:PublishTrimmed=false",
    "-o", $publishDir
)

if (-not [string]::IsNullOrWhiteSpace($Version)) {
    $temizSurum = $Version.TrimStart('v', 'V')
    $publishArgs += "-p:Version=$temizSurum"
    $publishArgs += "-p:FileVersion=$temizSurum.0"
    $publishArgs += "-p:AssemblyVersion=$temizSurum.0"
}

& dotnet @publishArgs

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish başarısız oldu (Çıkış kodu: $LASTEXITCODE)."
}

# Geliştirici makinesindeki yerel appsettings.json varsa son kullanıcı paketine dahil etme.
$yerelAyar = Join-Path $publishDir "appsettings.json"
if (Test-Path $yerelAyar) {
    Remove-Item -Path $yerelAyar -Force
    Write-Host "Güvenlik gereği yerel appsettings.json yayın klasöründen kaldırıldı." -ForegroundColor DarkYellow
}

# İsteğe bağlı Authenticode kod imzalama (güvenilen PFX/HSM sertifikası verildiğinde)
if (-not [string]::IsNullOrWhiteSpace($CertificatePath)) {
    if (-not (Test-Path $CertificatePath)) {
        throw "Sertifika dosyası bulunamadı: $CertificatePath"
    }

    $signToolCmd = Get-Command signtool.exe -ErrorAction SilentlyContinue
    $signTool = if ($signToolCmd) { $signToolCmd.Source } else { $null }
    if (-not $signTool) {
        $sdkSignTool = Get-ChildItem "C:\Program Files (x86)\Windows Kits\10\bin\*\x64\signtool.exe" -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending |
            Select-Object -First 1
        if ($sdkSignTool) {
            $signTool = $sdkSignTool.FullName
        }
    }

    if (-not $signTool) {
        throw "signtool.exe bulunamadı. Windows 10/11 SDK kurulu olmalı veya PATH içinde yer almalıdır."
    }

    $imzalanacakDosyalar = @(
        (Join-Path $publishDir "KademeliEgitimPlatformu.exe"),
        (Join-Path $publishDir "KademeliEgitimPlatformu.dll")
    ) | Where-Object { Test-Path $_ }

    foreach ($dosya in $imzalanacakDosyalar) {
        Write-Host "Authenticode ile imzalanıyor: $(Split-Path -Leaf $dosya)" -ForegroundColor Cyan
        $signArgs = @("sign", "/fd", "SHA256", "/tr", $TimestampUrl, "/td", "SHA256", "/f", $CertificatePath)
        if (-not [string]::IsNullOrWhiteSpace($CertificatePassword)) {
            $signArgs += @("/p", $CertificatePassword)
        }
        $signArgs += $dosya

        & $signTool @signArgs
        if ($LASTEXITCODE -ne 0) {
            throw "signtool imzalama başarısız oldu: $dosya (Çıkış kodu: $LASTEXITCODE)."
        }
    }
}

Write-Host ""
Write-Host "Yayınlama tamamlandı: $publishDir" -ForegroundColor Green

foreach ($kontrolDosya in @("KademeliEgitimPlatformu.exe", "KademeliEgitimPlatformu.dll")) {
    $tamYol = Join-Path $publishDir $kontrolDosya
    if (Test-Path $tamYol) {
        $ozet = (Get-FileHash -Path $tamYol -Algorithm SHA256).Hash
        Write-Host "  SHA-256 ($kontrolDosya): $ozet" -ForegroundColor DarkCyan
    }
}

if ((Test-Path $pgCtlPath) -and (Test-Path $initDbPath)) {
    Write-Host "Gömülü PostgreSQL 18 dosyaları doğrulandı: Installer\Prerequisites\pgsql\bin" -ForegroundColor Green
    Write-Host "Sonraki adım: Inno Setup 6 ile Installer\setup.iss dosyasını derleyin (ISCC.exe Installer\setup.iss)." -ForegroundColor Cyan
}
else {
    Write-Warning "Gömülü PostgreSQL 18 ikili dosyaları bulunamadı (Installer\Prerequisites\pgsql\bin\pg_ctl.exe)."
    Write-Host "EnterpriseDB PostgreSQL 18 Windows x64 ZIP arşivindeki 'pgsql' klasörünü Installer\Prerequisites\pgsql\ altına çıkarın." -ForegroundColor Yellow
}
