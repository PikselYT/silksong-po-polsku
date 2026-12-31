#!/usr/bin/env bash
# Instalator spolszczenia Hollow Knight: Silksong dla Linuksa, Steam Decka i macOS.
#
#   ./install.sh                      znajduje grę i instaluje spolszczenie
#   ./install.sh --game-dir "ŚCIEŻKA" instaluje we wskazanym folderze gry
#   ./install.sh --dry-run            tylko pokazuje, co by zrobił
#   ./install.sh --uninstall          usuwa spolszczenie (i BepInEx, jeśli wgrał go nasz instalator, a innych modów nie ma)
#
# Co robi:
#   1. znajduje folder gry (biblioteki Steama, GOG) albo bierze go z --game-dir
#   2. rozpoznaje wersję gry: linuksowa, macOS albo windowsowa uruchamiana przez Protona
#   3. pobiera pasujący BepInEx 5 (program wczytujący mody), sprawdza sumę kontrolną i rozpakowuje go
#   4. kopiuje spolszczenie do BepInEx/plugins/SilksongPL
#   5. wypisuje, co wpisać w opcjach uruchamiania gry
# Plików gry nie zmienia.
set -euo pipefail

GAME_NAME="Hollow Knight Silksong"
BEPINEX_VERSION="5.4.23.6"
BEPINEX_URL="https://github.com/BepInEx/BepInEx/releases/download/v$BEPINEX_VERSION"
SHA_linux="f8ac87a97fb1ef85451c04ace1fddb7dd7eb0b079c179b989d6bc462c98bd365"   # BepInEx_linux_x64
SHA_macos="2e711e21f6570da964fce4654b1976500dbe043f61778bce0008500078564638"   # BepInEx_macos_universal
SHA_proton="6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755"  # BepInEx_win_x64
MARKER="BepInEx/.installed_by_silksongpl"

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
game_dir=""; dry_run=0; uninstall=0

fail() { echo "[BŁĄD] $*" >&2; exit 1; }

while [ $# -gt 0 ]; do
  case "$1" in
    --game-dir) [ $# -ge 2 ] || fail "Po --game-dir podaj folder gry."; game_dir="$2"; shift 2 ;;
    --dry-run) dry_run=1; shift ;;
    --uninstall) uninstall=1; shift ;;
    -h|--help) sed -n '2,8p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'; exit 0 ;;
    *) fail "Nieznana opcja: $1 (zobacz --help)" ;;
  esac
done

# SILKSONGPL_OS pozwala sprawdzić logikę skryptu na innym systemie niż docelowy.
case "${SILKSONGPL_OS:-$(uname -s)}" in
  Linux|linux) os="linux" ;;
  Darwin|macos) os="macos" ;;
  *) fail "Ten skrypt jest dla Linuksa i macOS. Na Windowsie uruchom Zainstaluj.bat." ;;
esac

# Wersja gry w folderze: proton (windowsowy .exe), macos (.app) albo linux (plik wykonywalny obok folderu *_Data).
game_kind() {
  local dir="$1" data
  if [ -f "$dir/$GAME_NAME.exe" ]; then echo "proton"; return; fi
  if [ -d "$dir/$GAME_NAME.app" ]; then echo "macos"; return; fi
  for data in "$dir"/*_Data; do
    [ -d "$data/Managed" ] && { echo "linux"; return; }
  done
  return 1
}

# Nazwa pliku wykonywalnego wersji linuksowej, np. "Hollow Knight Silksong" albo z końcówką .x86_64.
linux_executable() {
  local dir="$1" data base
  for data in "$dir"/*_Data; do
    [ -d "$data/Managed" ] || continue
    base="$(basename "${data%_Data}")"
    for name in "$base" "$base.x86_64" "$base.x64"; do
      [ -f "$dir/$name" ] && { echo "$name"; return; }
    done
  done
  return 1
}

steam_libraries() {
  local root vdf
  for root in "$HOME/.local/share/Steam" "$HOME/.steam/steam" "$HOME/.steam/root" \
              "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam" \
              "$HOME/snap/steam/common/.local/share/Steam" \
              "$HOME/Library/Application Support/Steam"; do
    [ -d "$root" ] || continue
    echo "$root"
    vdf="$root/steamapps/libraryfolders.vdf"
    [ -f "$vdf" ] && sed -n 's/^[[:space:]]*"path"[[:space:]]*"\(.*\)"[[:space:]]*$/\1/p' "$vdf"
  done
}

find_game() {
  local lib candidate
  # skrypt uruchomiony z BepInEx/plugins/SilksongPL: gra jest trzy foldery wyżej
  candidate="$(cd "$here/../../.." 2>/dev/null && pwd || true)"
  [ -n "$candidate" ] && game_kind "$candidate" >/dev/null 2>&1 && { echo "$candidate"; return; }
  while IFS= read -r lib; do
    candidate="$lib/steamapps/common/$GAME_NAME"
    game_kind "$candidate" >/dev/null 2>&1 && { echo "$candidate"; return; }
  done < <(steam_libraries)
  for candidate in "$HOME/GOG Games/$GAME_NAME/game" "$HOME/GOG Games/$GAME_NAME" \
                   "$HOME/Games/$GAME_NAME" "/Applications/$GAME_NAME"; do
    game_kind "$candidate" >/dev/null 2>&1 && { echo "$candidate"; return; }
  done
  return 1
}

sha256_of() {
  if command -v sha256sum >/dev/null 2>&1; then sha256sum "$1" | cut -d' ' -f1
  else shasum -a 256 "$1" | cut -d' ' -f1; fi
}

echo "=== Spolszczenie Silksonga ==="
echo

if [ -z "$game_dir" ]; then
  game_dir="$(find_game)" || fail "Nie znalazłem gry. Podaj folder: ./install.sh --game-dir \"/ścieżka/do/$GAME_NAME\""
fi
[ -d "$game_dir" ] || fail "'$game_dir' nie jest folderem."
game_dir="$(cd "$game_dir" && pwd)"
kind="$(game_kind "$game_dir")" || fail "'$game_dir' nie wygląda na folder gry (brak pliku gry i folderu z danymi)."
[ "$os" = "macos" ] && [ "$kind" = "linux" ] && fail "W '$game_dir' jest linuksowa wersja gry, a to jest macOS."
echo "Folder gry: $game_dir"
case "$kind" in
  proton) echo "Wersja gry: windowsowa (uruchamiana przez Protona albo Wine)" ;;
  linux)  echo "Wersja gry: linuksowa" ;;
  macos)  echo "Wersja gry: macOS" ;;
esac

dest="$game_dir/BepInEx/plugins/SilksongPL"

# Blok w klamrach: bash wczytuje go w całości przed wykonaniem, więc skrypt może usunąć folder, w którym sam leży.
if [ "$uninstall" = 1 ]; then {
  if [ "$dry_run" = 1 ]; then echo "[próba] usunąłbym '$dest'"; exit 0; fi
  rm -rf "$dest"
  rm -f "$game_dir/BepInEx/config/pikselyt.silksong.pl.cfg"
  echo "Spolszczenie usunięte."
  # ustawienia wspólnego menu znikają z ostatnim modem, który je niósł
  if [ -z "$(find "$game_dir/BepInEx/plugins" -name PikselytMenu.dll -print 2>/dev/null)" ]; then
    rm -f "$game_dir/BepInEx/config/pikselyt.silksong.menu.cfg"
  fi
  others="$(find "$game_dir/BepInEx/plugins" "$game_dir/BepInEx/patchers" -mindepth 1 -print 2>/dev/null | head -n 1 || true)"
  ours="$(find "$game_dir/BepInEx" -maxdepth 1 -name '.installed_by_*' -print 2>/dev/null | head -n 1 || true)"
  if [ -n "$others" ]; then
    echo "BepInEx zostawiam, bo używają go inne mody."
  elif [ -n "$ours" ]; then
    rm -rf "$game_dir/BepInEx"
    rm -f "$game_dir/winhttp.dll" "$game_dir/doorstop_config.ini" "$game_dir/.doorstop_version" \
          "$game_dir/changelog.txt" "$game_dir/run_bepinex.sh" "$game_dir/libdoorstop.so" "$game_dir/libdoorstop.dylib"
    echo "BepInEx usunięty. Usuń też wpis z opcji uruchamiania gry."
  else
    echo "BepInEx zostawiam, bo nie wgrał go nasz instalator."
  fi
  exit 0
}; fi

for f in SilksongPL.dll PikselytMenu.dll spolszczenie.txt; do
  [ -f "$here/$f" ] || fail "Obok skryptu brakuje pliku $f. Najpierw rozpakuj całe archiwum."
done

has_bepinex=0
[ -f "$game_dir/BepInEx/core/BepInEx.dll" ] && has_bepinex=1

if [ "$dry_run" = 1 ]; then
  echo "[próba] spolszczenie trafiłoby do '$dest'; BepInEx już jest: $has_bepinex"
  exit 0
fi

if [ "$has_bepinex" = 1 ]; then
  echo "BepInEx jest już zainstalowany, zostawiam go bez zmian."
else
  case "$kind" in
    proton) zip_name="BepInEx_win_x64_$BEPINEX_VERSION.zip"; want="$SHA_proton" ;;
    linux)  zip_name="BepInEx_linux_x64_$BEPINEX_VERSION.zip"; want="$SHA_linux" ;;
    macos)  zip_name="BepInEx_macos_universal_$BEPINEX_VERSION.zip"; want="$SHA_macos" ;;
  esac
  command -v unzip >/dev/null 2>&1 || fail "Brakuje programu unzip. Zainstaluj go i uruchom skrypt ponownie."
  [ "$kind" = "proton" ] && [ -e "$game_dir/winhttp.dll" ] && fail "W folderze gry jest winhttp.dll z innego programu do modów. Usuń go albo zainstaluj BepInEx 5 ręcznie."
  tmp=""
  if [ -f "$here/$zip_name" ]; then
    zip="$here/$zip_name"
  else
    command -v curl >/dev/null 2>&1 || fail "Brakuje programu curl. Zainstaluj go albo pobierz $zip_name ręcznie i połóż obok skryptu."
    tmp="$(mktemp -d)"; zip="$tmp/$zip_name"
    echo "Pobieram BepInEx $BEPINEX_VERSION..."
    curl -fsSL --retry 2 -o "$zip" "$BEPINEX_URL/$zip_name" || fail "Nie udało się pobrać BepInEx. Sprawdź połączenie z internetem."
  fi
  got="$(sha256_of "$zip")"
  [ "$got" = "$want" ] || fail "Archiwum BepInEx ma złą sumę kontrolną (jest $got). Niczego nie rozpakowałem."
  echo "Instaluję BepInEx $BEPINEX_VERSION..."
  unzip -oq "$zip" -d "$game_dir"
  [ -n "$tmp" ] && rm -rf "$tmp"
  echo "BepInEx $BEPINEX_VERSION" > "$game_dir/$MARKER"
  if [ "$kind" != "proton" ]; then
    if [ "$kind" = "linux" ]; then exe="$(linux_executable "$game_dir")" || fail "Nie znalazłem pliku wykonywalnego gry w '$game_dir'."
    else exe="$GAME_NAME.app"; fi
    # wpisz nazwę gry do skryptu startowego BepInEx (bez sed -i, którego składnia różni się na macOS)
    sed "s|^executable_name=\"\"|executable_name=\"$exe\"|" "$game_dir/run_bepinex.sh" > "$game_dir/run_bepinex.sh.new"
    mv "$game_dir/run_bepinex.sh.new" "$game_dir/run_bepinex.sh"
    chmod +x "$game_dir/run_bepinex.sh"
  fi
fi

mkdir -p "$dest"
cp "$here/SilksongPL.dll" "$here/PikselytMenu.dll" "$here/spolszczenie.txt" "$dest/"
for f in install.sh; do [ -f "$here/$f" ] && cp "$here/$f" "$dest/"; done
chmod +x "$dest/install.sh" 2>/dev/null || true

echo
echo "Gotowe! Zostały dwie rzeczy:"
echo
case "$kind" in
  proton)
    echo "1. W Steamie: prawy przycisk na grze > Właściwości > Opcje uruchamiania, wpisz:"
    echo '     WINEDLLOVERRIDES="winhttp=n,b" %command%'
    ;;
  *)
    echo "1. W Steamie: prawy przycisk na grze > Właściwości > Opcje uruchamiania, wpisz:"
    echo '     ./run_bepinex.sh %command%'
    echo "   Bez Steama uruchamiaj grę skryptem: \"$game_dir/run_bepinex.sh\""
    ;;
esac
echo "2. Ustaw w grze język angielski."
echo
echo "Spolszczenie włączysz i wyłączysz w menu głównym, w zakładce Mody."
echo "Klawisz F3 w każdej chwili przełącza polski i oryginalny tekst."
echo "Odinstalowanie: \"$dest/install.sh\" --uninstall"
