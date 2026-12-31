# Buduje plugin i pakuje do release\ instalator, dwie paczki oraz SHA256SUMS.txt:
#   SilksongPL-setup-<wersja>.exe         instalator w jednym pliku (ta sama zawartość co paczka niżej)
#   SilksongPL-<wersja>.zip               instalator, BepInEx i spolszczenie
#   SilksongPL-<wersja>-sam-plugin.zip    samo spolszczenie, do rozpakowania w folderze gry
# Potrzebne: .NET SDK i gra z zainstalowanym BepInEx 5. Uruchom: powershell -File build.ps1 -GameDir "D:\Gry\Hollow Knight Silksong"
param([string]$GameDir = "C:\Program Files (x86)\GOG Galaxy\Games\Hollow Knight Silksong")

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$BepInExUrl = "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip"
$BepInExSha256 = "6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755"

function Get-Sha256([string]$path) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($path)
    try { return ([BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() }
    finally { $stream.Dispose(); $sha.Dispose() }
}

# Compress-Archive w PowerShellu 5.1 zapisuje ścieżki z odwrotnym ukośnikiem, więc archiwum powstaje ręcznie.
function New-Zip([string]$sourceDir, [string]$zipPath) {
    if (Test-Path $zipPath) { Remove-Item $zipPath }
    $base = (Resolve-Path $sourceDir).Path.TrimEnd('\')
    $fs = [System.IO.File]::Create($zipPath)
    $zip = New-Object System.IO.Compression.ZipArchive($fs, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($f in Get-ChildItem $base -Recurse -File) {
            $name = $f.FullName.Substring($base.Length + 1).Replace('\', '/')
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $f.FullName, $name, [System.IO.Compression.CompressionLevel]::Optimal)
        }
    } finally { $zip.Dispose(); $fs.Dispose() }
}

$csproj = Join-Path $root "src\SilksongPL.csproj"
$version = ([xml](Get-Content $csproj)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
dotnet build $csproj -c Release "-p:GameDir=$($GameDir.TrimEnd('\'))"
if ($LASTEXITCODE -ne 0) { throw "dotnet build nie powiódł się" }
# Wspólne menu naszych modów. Kod pochodzi z szablonu modów, tu jest jego kopia. Wersja jest w menu\menu.json.
$menuVersion = ([System.IO.File]::ReadAllText((Join-Path $root "menu\menu.json")) | ConvertFrom-Json).wersja
if (-not [System.IO.File]::ReadAllText((Join-Path $root "menu\MenuInfo.g.cs")).Contains("`"$menuVersion`"")) { throw "menu\MenuInfo.g.cs ma inną wersję niż menu\menu.json" }
dotnet build (Join-Path $root "menu\Menu.csproj") -c Release "-p:GameDir=$($GameDir.TrimEnd('\'))" "-p:DataDir=$($GameDir.TrimEnd('\'))\Hollow Knight Silksong_Data" "-p:Version=$menuVersion" -p:MenuGra=silksong
if ($LASTEXITCODE -ne 0) { throw "dotnet build menu nie powiódł się" }
$menu = Join-Path $root "build\menu\PikselytMenu.dll"
$plugin = Join-Path $root "dist\SilksongPL\SilksongPL.dll"
$texts = Join-Path $root "spolszczenie.txt"

$cache = Join-Path $root "build\cache"
New-Item -ItemType Directory -Force $cache | Out-Null
$bepZip = Join-Path $cache "BepInEx_win_x64_5.4.23.6.zip"
if (-not (Test-Path $bepZip)) { Invoke-WebRequest -Uri $BepInExUrl -OutFile $bepZip }
$hash = Get-Sha256 $bepZip
if ($hash -ne $BepInExSha256) { throw "Zła suma kontrolna BepInEx ($hash)" }

$release = Join-Path $root "release"
if (Test-Path $release) { Remove-Item $release -Recurse -Force }

$easy = Join-Path $release "SilksongPL-$version"
New-Item -ItemType Directory -Force $easy | Out-Null
Copy-Item $plugin, $menu, $texts, $bepZip, "$root\LICENSE", "$root\THIRD-PARTY-NOTICES.md" $easy
Copy-Item "$root\installer\*" $easy
New-Zip $easy "$easy.zip"

$light = Join-Path $release "SilksongPL-$version-sam-plugin"
$pluginDir = Join-Path $light "BepInEx\plugins\SilksongPL"
New-Item -ItemType Directory -Force $pluginDir | Out-Null
Copy-Item $plugin, $menu, $texts, "$root\LICENSE", "$root\packaging\CZYTAJ-sam-plugin.txt", "$root\installer\Aktualizuj.bat", "$root\installer\update.ps1", "$root\installer\Odinstaluj.bat", "$root\installer\install.sh", "$root\installer\uninstall.ps1" $pluginDir
New-Zip $light "$light.zip"

# Instalator w jednym pliku: paczka z instalatorem wbudowana w mały program, który ją rozpakowuje i uruchamia install.ps1.
$setup = Join-Path $release "SilksongPL-setup-$version.exe"
$info = Join-Path $root "build\SetupInfo.cs"
[System.IO.File]::WriteAllText($info, "[assembly: System.Reflection.AssemblyTitle(`"Silksong po polsku - instalator`")]`n[assembly: System.Reflection.AssemblyProduct(`"Silksong po polsku`")]`n[assembly: System.Reflection.AssemblyVersion(`"$version.0`")]`n[assembly: System.Reflection.AssemblyFileVersion(`"$version.0`")]`n")
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /optimize+ /platform:anycpu "/out:$setup" "/resource:$easy.zip,paczka.zip" /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "$root\installer-exe\Setup.cs" $info
if ($LASTEXITCODE -ne 0) { throw "kompilacja instalatora .exe nie powiodła się" }

$lines = foreach ($f in $setup, "$easy.zip", "$light.zip") { "{0} *{1}" -f (Get-Sha256 $f), (Split-Path -Leaf $f) }
[System.IO.File]::WriteAllText((Join-Path $release "SHA256SUMS.txt"), ($lines -join "`n") + "`n")
$lines
