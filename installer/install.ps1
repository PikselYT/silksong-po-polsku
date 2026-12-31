# Instalator spolszczenia Silksonga. Zamiast tego pliku uruchom Zainstaluj.bat.
#
# Co robi:
#   1. znajduje folder gry (Steam, GOG) albo prosi o wskazanie
#   2. instaluje BepInEx (program wczytujący mody) z dołączonego archiwum, jeśli go jeszcze nie ma
#   3. kopiuje spolszczenie do BepInEx\plugins\SilksongPL
param(
    [string]$GameDir = "",
    [switch]$NoPause,
    [switch]$DryRun   # tylko pokazuje, co by zrobił
)

$ErrorActionPreference = "Stop"
$GameName = "Hollow Knight Silksong"
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path

function Done([int]$code) {
    if (-not $NoPause) { Read-Host "Naciśnij Enter, żeby zamknąć" | Out-Null }
    exit $code
}

function Fail([string]$msg) {
    Write-Host ""
    Write-Host "[BŁĄD] $msg" -ForegroundColor Red
    Done 1
}

$BepInExZip = Join-Path $Here "BepInEx_win_x64_5.4.23.6.zip"
$BepInExSha256 = "6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755"

# Plain .NET instead of Get-FileHash / Expand-Archive: works on every Windows PowerShell, whatever modules are loaded.
function Get-Sha256([string]$path) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($path)
    try { return ([BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() }
    finally { $stream.Dispose(); $sha.Dispose() }
}

function Expand-ZipOverwrite([string]$zipPath, [string]$dest) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $root = [System.IO.Path]::GetFullPath($dest)
    $zip = [System.IO.Compression.ZipFile]::OpenRead($zipPath)
    try {
        foreach ($e in $zip.Entries) {
            $target = [System.IO.Path]::GetFullPath((Join-Path $root $e.FullName))
            if (-not $target.StartsWith($root, [StringComparison]::OrdinalIgnoreCase)) { throw "Unsafe path in archive: $($e.FullName)" }
            if ($e.FullName.EndsWith('/')) { New-Item -ItemType Directory -Force $target | Out-Null; continue }
            New-Item -ItemType Directory -Force (Split-Path -Parent $target) | Out-Null
            [System.IO.Compression.ZipFileExtensions]::ExtractToFile($e, $target, $true)
        }
    } finally { $zip.Dispose() }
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

Write-Host ""
Write-Host "=== Spolszczenie Silksonga ===" -ForegroundColor Cyan
Write-Host ""

$game = Find-GameDir
if (-not $game) { $game = Select-GameDir }
Write-Host "Folder gry: $game"

foreach ($f in 'SilksongPL.dll', 'PikselytMenu.dll', 'spolszczenie.txt') {
    if (-not (Test-Path (Join-Path $Here $f))) { Fail "Obok instalatora brakuje pliku $f. Najpierw rozpakuj całe archiwum." }
}
$hasBepInEx = Test-Path (Join-Path $game "BepInEx\core\BepInEx.dll")
$dest = Join-Path $game "BepInEx\plugins\SilksongPL"
if ($DryRun) {
    Write-Host "[próba] spolszczenie trafiłoby do '$dest'; BepInEx już jest: $hasBepInEx"
    Done 0
}
if (Get-Process -Name $GameName -ErrorAction SilentlyContinue) { Fail "Gra jest uruchomiona. Zamknij ją i spróbuj ponownie." }

try {
    if ($hasBepInEx) {
        Write-Host "BepInEx jest już zainstalowany, zostawiam go bez zmian."
    } else {
        if (Test-Path (Join-Path $game "winhttp.dll")) { Fail "W folderze gry jest winhttp.dll z innego programu do modów. Usuń go albo zainstaluj BepInEx 5 ręcznie." }
        if (-not (Test-Path $BepInExZip)) { Fail "Obok instalatora brakuje archiwum BepInEx. Najpierw rozpakuj całe archiwum." }
        if ((Get-Sha256 $BepInExZip) -ne $BepInExSha256) { Fail "Archiwum BepInEx jest uszkodzone. Pobierz paczkę jeszcze raz." }
        Write-Host "Instaluję BepInEx 5.4.23.6..."
        Expand-ZipOverwrite $BepInExZip $game
        # po tym odinstalator pozna, że może usunąć także BepInEx
        Set-Content -Path (Join-Path $game "BepInEx\.installed_by_silksongpl") -Value "BepInEx 5.4.23.6" -Encoding ASCII
    }
    New-Item -ItemType Directory -Force $dest | Out-Null
    Copy-Item (Join-Path $Here "SilksongPL.dll"), (Join-Path $Here "PikselytMenu.dll"), (Join-Path $Here "spolszczenie.txt") $dest -Force
    # aktualizacja i odinstalowanie leżą obok moda, żeby były pod ręką także bez tej paczki (instalator .exe jej nie zostawia)
    foreach ($f in 'Aktualizuj.bat', 'update.ps1', 'Odinstaluj.bat', 'uninstall.ps1') { if (Test-Path (Join-Path $Here $f)) { Copy-Item (Join-Path $Here $f) $dest -Force } }
} catch [System.UnauthorizedAccessException] {
    Fail "Windows nie pozwala zapisywać w folderze gry. Kliknij instalator prawym przyciskiem i wybierz 'Uruchom jako administrator'."
}

Write-Host ""
Write-Host "Gotowe!" -ForegroundColor Green
Write-Host "Ustaw w grze język angielski. Spolszczenie włączysz i wyłączysz w menu głównym, w zakładce Mody."
Write-Host "Klawisz F3 w każdej chwili przełącza polski i oryginalny tekst."
Done 0
