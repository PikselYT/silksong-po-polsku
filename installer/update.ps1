# Aktualizacja spolszczenia Silksonga. Zamiast tego pliku uruchom Aktualizuj.bat.
#
# Co robi:
#   1. sprawdza na GitHubie najnowsze wydanie spolszczenia
#   2. jeśli jest nowsze od zainstalowanego, pobiera paczkę, sprawdza jej sumę kontrolną i podmienia pliki moda
#   3. na życzenie pobiera same najświeższe teksty prosto z repozytorium (poprawki tłumaczenia między wydaniami)
# Poprzednie teksty zostają obok jako spolszczenie.poprzednie.txt. Plików gry ani zapisów skrypt nie rusza.
param(
    [string]$GameDir = "",
    [switch]$Teksty,    # od razu pobierz najświeższe teksty z repozytorium, bez pytania
    [switch]$Wymus,     # zainstaluj najnowsze wydanie jeszcze raz, nawet jeśli wersja się zgadza
    [switch]$NoPause
)

$ErrorActionPreference = "Stop"
$Repo = "PikselYT/silksong-po-polsku"
$GameName = "Hollow Knight Silksong"
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12

function Done([int]$code) {
    if (-not $NoPause) { Read-Host "Naciśnij Enter, żeby zamknąć" | Out-Null }
    exit $code
}

function Fail([string]$msg) {
    Write-Host ""
    Write-Host "[BŁĄD] $msg" -ForegroundColor Red
    Done 1
}

function Get-Sha256([string]$path) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($path)
    try { return ([BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() }
    finally { $stream.Dispose(); $sha.Dispose() }
}

function Get-File([string]$url, [string]$path) {
    Invoke-WebRequest -Uri $url -OutFile $path -UseBasicParsing -Headers @{ "User-Agent" = "SilksongPL-aktualizacja" }
}

# Rozpakowuje tylko do folderu moda. Skrypt .bat, który właśnie działa, zostaje pominięty, jeśli się nie zmienił.
function Expand-Plugin([string]$zipPath, [string]$gameDir, [string]$pluginDir) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $allowed = [System.IO.Path]::GetFullPath($pluginDir).TrimEnd('\') + '\'
    $zip = [System.IO.Compression.ZipFile]::OpenRead($zipPath)
    try {
        foreach ($e in $zip.Entries) {
            if ($e.FullName.EndsWith('/')) { continue }
            $target = [System.IO.Path]::GetFullPath((Join-Path $gameDir $e.FullName))
            if (-not $target.StartsWith($allowed, [StringComparison]::OrdinalIgnoreCase)) { throw "Paczka zawiera plik spoza folderu moda: $($e.FullName)" }
            New-Item -ItemType Directory -Force (Split-Path -Parent $target) | Out-Null
            if ($target.EndsWith('.bat') -and (Test-Path $target)) {
                $stream = $e.Open(); $buffer = New-Object System.IO.MemoryStream
                try { $stream.CopyTo($buffer) } finally { $stream.Dispose() }
                $old = [System.IO.File]::ReadAllBytes($target)
                if ([Convert]::ToBase64String($old) -eq [Convert]::ToBase64String($buffer.ToArray())) { continue }
            }
            [System.IO.Compression.ZipFileExtensions]::ExtractToFile($e, $target, $true)
        }
    } finally { $zip.Dispose() }
}

function Save-PreviousTexts([string]$pluginDir) {
    $texts = Join-Path $pluginDir "spolszczenie.txt"
    if (Test-Path $texts) { Copy-Item $texts (Join-Path $pluginDir "spolszczenie.poprzednie.txt") -Force }
}

Write-Host ""
Write-Host "=== Aktualizacja spolszczenia Silksonga ===" -ForegroundColor Cyan
Write-Host ""

# Skrypt leży w BepInEx\plugins\SilksongPL, więc folder gry jest trzy poziomy wyżej.
$game = if ($GameDir) { $GameDir } else { [System.IO.Path]::GetFullPath((Join-Path $Here "..\..\..")) }
$plugin = Join-Path $game "BepInEx\plugins\SilksongPL"
$dll = Join-Path $plugin "SilksongPL.dll"
if (-not (Test-Path $dll)) { Fail "Nie widzę spolszczenia w '$plugin'. Uruchom ten skrypt z folderu BepInEx\plugins\SilksongPL w grze albo zainstaluj mod od nowa." }
if (Get-Process -Name $GameName -ErrorAction SilentlyContinue) { Fail "Gra jest uruchomiona. Zamknij ją i spróbuj ponownie." }

$installed = [version]"0.0"
try { $installed = [version](([System.Diagnostics.FileVersionInfo]::GetVersionInfo($dll).ProductVersion -split '[+-]')[0]) } catch { }
Write-Host "Zainstalowana wersja: $installed"

$work = Join-Path ([System.IO.Path]::GetTempPath()) ("SilksongPL-" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force $work | Out-Null
try {
    try { $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repo/releases/latest" -UseBasicParsing -Headers @{ "User-Agent" = "SilksongPL-aktualizacja" } }
    catch { Fail "Nie udało się połączyć z GitHubem. Sprawdź internet i spróbuj później. ($($_.Exception.Message))" }
    $latest = [version]($release.tag_name.TrimStart('v'))
    Write-Host "Najnowsze wydanie:    $latest"

    if ($latest -gt $installed -or $Wymus) {
        $zipName = "SilksongPL-$latest-sam-plugin.zip"
        $zipAsset = $release.assets | Where-Object { $_.name -eq $zipName } | Select-Object -First 1
        $sumAsset = $release.assets | Where-Object { $_.name -eq "SHA256SUMS.txt" } | Select-Object -First 1
        if (-not $zipAsset -or -not $sumAsset) { Fail "W wydaniu $latest brakuje paczki '$zipName' albo sum kontrolnych. Pobierz mod ręcznie ze strony projektu." }
        Write-Host "Pobieram $zipName..."
        $zip = Join-Path $work $zipName
        $sums = Join-Path $work "SHA256SUMS.txt"
        Get-File $zipAsset.browser_download_url $zip
        Get-File $sumAsset.browser_download_url $sums
        $expected = (Get-Content $sums | Where-Object { $_ -match [regex]::Escape($zipName) } | Select-Object -First 1) -split '\s+' | Select-Object -First 1
        if (-not $expected -or (Get-Sha256 $zip) -ne $expected.ToLower()) { Fail "Suma kontrolna pobranej paczki się nie zgadza. Nic nie zostało zmienione, spróbuj ponownie." }
        Save-PreviousTexts $plugin
        Expand-Plugin $zip $game $plugin
        Write-Host "Zainstalowano wersję $latest." -ForegroundColor Green
        if ($release.html_url) { Write-Host "Lista zmian: $($release.html_url)" }
    } else {
        Write-Host "Masz już najnowsze wydanie." -ForegroundColor Green
    }

    $wantTexts = [bool]$Teksty
    if (-not $Teksty -and -not $NoPause) {
        Write-Host ""
        Write-Host "Między wydaniami w repozytorium pojawiają się poprawki samego tłumaczenia."
        $wantTexts = (Read-Host "Pobrać najświeższe teksty prosto z repozytorium? [t/N]") -match '^[tTyY]'
    }
    if ($wantTexts) {
        $new = Join-Path $work "spolszczenie.txt"
        Get-File "https://raw.githubusercontent.com/$Repo/main/spolszczenie.txt" $new
        # zabezpieczenie przed stroną błędu albo uciętym plikiem: plik musi wyglądać jak teksty moda
        $lines = [System.IO.File]::ReadAllLines($new)
        $entries = @($lines | Where-Object { $_ -match '^[A-Za-z0-9_ ]+\|' }).Count
        if ($entries -lt 5000 -or $lines[0] -notmatch '^#') { Fail "Pobrany plik nie wygląda na teksty spolszczenia ($entries wpisów). Nic nie zostało zmienione." }
        $current = Join-Path $plugin "spolszczenie.txt"
        if ((Test-Path $current) -and (Get-Sha256 $current) -eq (Get-Sha256 $new)) {
            Write-Host "Teksty są już aktualne." -ForegroundColor Green
        } else {
            Save-PreviousTexts $plugin
            Copy-Item $new $current -Force
            Write-Host "Pobrano najświeższe teksty ($entries wpisów)." -ForegroundColor Green
        }
    }
} catch [System.UnauthorizedAccessException] {
    Fail "Windows nie pozwala zapisywać w folderze gry. Kliknij Aktualizuj.bat prawym przyciskiem i wybierz 'Uruchom jako administrator'."
} finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host ""
Write-Host "Poprzednie teksty, jeśli coś się zmieniło, są w pliku spolszczenie.poprzednie.txt."
Done 0
