# Odev Takip'i Windows icin tek .exe olarak paketler (uygulama\ klasoru).
# Calistirma: powershell -ExecutionPolicy Bypass -File paketle.ps1
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

Write-Host '1/3 Site derleniyor (React)...'
npm --prefix client install
npm --prefix client run build
if ($LASTEXITCODE -ne 0) { throw 'Site derlenemedi.' }

Write-Host '2/3 Program paketleniyor (.NET, win-x64, tek dosya)...'
$out = Join-Path $PSScriptRoot 'uygulama'
if (Test-Path $out) {
    # Eski paketi sil; veritabani ve yuklenen dosyalar kalsin
    Get-ChildItem $out | Where-Object { $_.Name -notlike 'odevtakip.db*' -and $_.Name -ne 'uploads' } |
        Remove-Item -Recurse -Force
}
dotnet publish server/OdevTakip.Api -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o $out
if ($LASTEXITCODE -ne 0) { throw 'Paketleme basarisiz.' }

Write-Host '3/3 Gereksiz dosyalar temizleniyor...'
Remove-Item (Join-Path $out 'web.config'), (Join-Path $out 'appsettings.Development.json') -ErrorAction SilentlyContinue
Write-Host "Hazir: $out\OdevTakip.Api.exe"
