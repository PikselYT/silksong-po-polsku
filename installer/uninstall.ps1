# Odinstalowuje spolszczenie. Zamiast tego pliku uruchom Odinstaluj.bat.
param(
    [string]$GameDir = "",
    [string]$From = "",     # folder, z którego uruchomiono Odinstaluj.bat (sam skrypt działa z kopii w folderze tymczasowym)
    [switch]$NoPause,
    [switch]$RemoveBepInEx   # usuwa BepInEx bez pytania (tylko jeśli wgrał go ten instalator i nie ma innych modów)
)

$ErrorActionPreference = "Stop"
$GameName = "Hollow Knight Silksong"
$Here = if ($From) { [IO.Path]::GetFullPath($From) } else { Split-Path -Parent $MyInvocation.MyCommand.Path }

function Done([int]$code) {
    if (-not $NoPause) { Read-Host "Naciśnij Enter, żeby zamknąć" | Out-Null }
    exit $code
}

function Fail([string]$msg) {
    Write-Host ""
    Write-Host "[BŁĄD] $msg" -ForegroundColor Red
    Done 1
}

function Test-GameDir($dir) {
    return $dir -and (Test-Path (Join-Path $dir "$GameName.exe")) -and (Test-Path (Join-Path $dir "${GameName}_Data\Managed\Assembly-CSharp.dll"))
}

function Get-SteamLibraries {
    $roots = @()
    foreach ($key in 'HKCU:\Software\Valve\Steam', 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam', 'HKLM:\SOFTWARE\Valve\Steam') {
        try {
            $p = Get-ItemProperty -Path $key -ErrorAction Stop
            foreach ($n in 'SteamPath', 'InstallPath') { if ($p.$n) { $roots += $p.$n } }
        } catch { }
    }
    foreach ($e in ${env:ProgramFiles(x86)}, $env:ProgramFiles) { if ($e) { $roots += (Join-Path $e 'Steam') } }
    $libs = @()
    foreach ($r in ($roots | Select-Object -Unique)) {
        if (-not (Test-Path $r)) { continue }
        $libs += $r
        $vdf = Join-Path $r 'steamapps\libraryfolders.vdf'
        if (Test-Path $vdf) {
            foreach ($m in [regex]::Matches((Get-Content $vdf -Raw), '"path"\s+"([^"]+)"')) {
                $libs += $m.Groups[1].Value.Replace('\\', '\')
            }
        }
    }
    return $libs | Where-Object { Test-Path $_ } | ForEach-Object { [IO.Path]::GetFullPath($_) } | Select-Object -Unique
}

function Get-GogDirs {
    foreach ($key in 'HKLM:\SOFTWARE\WOW6432Node\GOG.com\Games', 'HKLM:\SOFTWARE\GOG.com\Games') {
        if (Test-Path $key) {
            foreach ($g in Get-ChildItem $key) { $p = (Get-ItemProperty $g.PSPath).path; if ($p) { $p } }
        }
    }
}

function Find-GameDir {
    if ($GameDir) {
        if (Test-GameDir $GameDir) { return (Resolve-Path $GameDir).Path }
        Fail "'$GameDir' nie wygląda na folder gry (brakuje $GameName.exe)."
    }
    if (Test-GameDir $Here) { return $Here }
    # skrypt uruchomiony z BepInEx\plugins\SilksongPL: gra jest trzy foldery wyżej
    $above = [IO.Path]::GetFullPath((Join-Path $Here '..\..\..'))
    if (Test-GameDir $above) { return $above }
    foreach ($lib in Get-SteamLibraries) {
        $candidate = Join-Path $lib "steamapps\common\$GameName"
        if (Test-GameDir $candidate) { return $candidate }
    }
    foreach ($candidate in Get-GogDirs) { if (Test-GameDir $candidate) { return $candidate } }
    return $null
}

function Select-GameDir {
    Write-Host "Nie udało się znaleźć gry. Wskaż folder, w którym jest '$GameName.exe'."
    Add-Type -AssemblyName System.Windows.Forms
    $dlg = New-Object System.Windows.Forms.FolderBrowserDialog
    $dlg.Description = "Wskaż folder gry (ten z plikiem $GameName.exe)"
    if ($dlg.ShowDialog() -ne [System.Windows.Forms.DialogResult]::OK) { Fail "Nie wybrano folderu." }
    if (-not (Test-GameDir $dlg.SelectedPath)) { Fail "W tym folderze nie ma $GameName.exe." }
    return $dlg.SelectedPath
}

$game = Find-GameDir
if (-not $game) { $game = Select-GameDir }
if (Get-Process -Name $GameName -ErrorAction SilentlyContinue) { Fail "Gra jest uruchomiona. Zamknij ją i spróbuj ponownie." }

Write-Host ""
Write-Host "=== Usuwanie spolszczenia Silksonga ===" -ForegroundColor Cyan
Write-Host "Folder gry: $game"

$bepInEx = Join-Path $game "BepInEx"
# skrypt może leżeć w folderze, który zaraz usunie, a Windows nie usuwa folderu bieżącego
Set-Location $env:TEMP
foreach ($p in (Join-Path $bepInEx "plugins\SilksongPL"), (Join-Path $bepInEx "config\pikselyt.silksong.pl.cfg")) {
    if (Test-Path $p) { Remove-Item $p -Recurse -Force }
}
Write-Host "Spolszczenie usunięte."
# ustawienia wspólnego menu znikają z ostatnim modem, który je niósł
$menuConfig = Join-Path $bepInEx "config\pikselyt.silksong.menu.cfg"
$otherMenu = Get-ChildItem (Join-Path $bepInEx "plugins") -Recurse -Filter "PikselytMenu.dll" -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $otherMenu -and (Test-Path $menuConfig)) { Remove-Item $menuConfig -Force }

$plugins = Join-Path $bepInEx "plugins"
# patchers to drugie miejsce, w którym BepInEx trzyma cudze mody
$otherMods = $plugins, (Join-Path $bepInEx "patchers") | Where-Object { Test-Path -LiteralPath $_ } | Get-ChildItem -Force | Select-Object -First 1
# znacznik zostawia ten instalator (.installed_by_silksongpl) albo wspólny (.installed_by_pikselyt)
$ours = (Test-Path $bepInEx) -and (Get-ChildItem $bepInEx -Force -Filter ".installed_by_*" | Select-Object -First 1)
if ($ours -and -not $otherMods) {
    $answer = if ($RemoveBepInEx) { "t" } else { Read-Host "BepInEx wgrał nasz instalator, a innych modów nie ma. Usunąć go też? (t/N)" }
    if ($answer -match '^[tTyY]') {
        foreach ($item in 'winhttp.dll', 'doorstop_config.ini', '.doorstop_version', 'changelog.txt', 'BepInEx') {
            $p = Join-Path $game $item
            if (Test-Path $p) { Remove-Item $p -Recurse -Force }
        }
        Write-Host "BepInEx usunięty."
    }
} else {
    Write-Host "BepInEx zostaje bez zmian."
}
Write-Host ""
Write-Host "Gotowe." -ForegroundColor Green
Done 0
