<#
.SYNOPSIS
    Kademeli Eğitim Platformu WinForms uygulamasını taşınabilir (self-contained, win-x64)
    olarak Installer\publish klasörüne derler ve Inno Setup kurulumuna hazırlar.

.EXAMPLE
    .\Installer\publish.ps1
#>

[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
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

& dotnet publish $csprojPath `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=false `
    -p:PublishReadyToRun=true `
    -p:PublishTrimmed=false `
    -o $publishDir

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish başarısız oldu (Çıkış kodu: $LASTEXITCODE)."
}

# Geliştirici makinesindeki yerel appsettings.json varsa son kullanıcı paketine dahil etme.
$yerelAyar = Join-Path $publishDir "appsettings.json"
if (Test-Path $yerelAyar) {
    Remove-Item -Path $yerelAyar -Force
    Write-Host "Güvenlik gereği yerel appsettings.json yayın klasöründen kaldırıldı." -ForegroundColor DarkYellow
}

Write-Host ""
Write-Host "Yayınlama tamamlandı: $publishDir" -ForegroundColor Green

if ((Test-Path $pgCtlPath) -and (Test-Path $initDbPath)) {
    Write-Host "Gömülü PostgreSQL 18 dosyaları doğrulandı: Installer\Prerequisites\pgsql\bin" -ForegroundColor Green
    Write-Host "Sonraki adım: Inno Setup 6 ile Installer\setup.iss dosyasını derleyin (ISCC.exe Installer\setup.iss)." -ForegroundColor Cyan
}
else {
    Write-Warning "Gömülü PostgreSQL 18 ikili dosyaları bulunamadı (Installer\Prerequisites\pgsql\bin\pg_ctl.exe)."
    Write-Host "EnterpriseDB PostgreSQL 18 Windows x64 ZIP arşivindeki 'pgsql' klasörünü Installer\Prerequisites\pgsql\ altına çıkarın." -ForegroundColor Yellow
}
