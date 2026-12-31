# Uygulamayı tek exe olarak yayımlar ve kurulum programını teslim klasörüne üretir.
# Gereken: .NET 10 SDK. Kullanım: .\setup-olustur.ps1
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
dotnet publish src/Kutuphane.UI -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish
if ($LASTEXITCODE) { throw 'Yayımlama başarısız.' }
Move-Item publish/Kutuphane.UI.exe publish/KutuphaneTakip.exe -Force
dotnet build setup -c Release
if ($LASTEXITCODE) { throw 'Kurulum programı derlenemedi.' }
New-Item -ItemType Directory -Force teslim | Out-Null
Copy-Item setup/bin/Release/net48/KutuphaneTakip-Setup.exe teslim -Force
Write-Host 'Hazır: teslim\KutuphaneTakip-Setup.exe'
