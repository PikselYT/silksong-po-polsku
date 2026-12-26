<h1 align="center">Silksong po polsku</h1>
<p align="center"><b>Nieoficjalne spolszczenie Hollow Knight: Silksong razem z dodatkiem Sea of Sorrow.</b></p>

<p align="center">
  <a href="https://github.com/PikselYT/silksong-po-polsku/releases/latest"><img alt="Najnowsza wersja" src="https://img.shields.io/github/v/release/PikselYT/silksong-po-polsku?color=c9a24a&label=wersja"></a>
  <a href="LICENSE"><img alt="Licencja MIT" src="https://img.shields.io/badge/kod-MIT-blue"></a>
  <img alt="Windows" src="https://img.shields.io/badge/system-Windows-0078d4">
</p>

<p align="center"><img src="docs/dialog.jpg" alt="Okno dialogu w grze z polskim tekstem" width="760"></p>

Mod tłumaczy **całą grę i dodatek**, ponad 6200 tekstów: dialogi, notatki, zadania, dziennik, menu, ekwipunek oraz nazwy lokacji, bossów i przedmiotów. Po angielsku zostaje tylko lista twórców.

<p align="center"><img src="docs/ekwipunek.jpg" alt="Ekwipunek w grze po polsku" width="760"></p>

Font dialogów w grze nie ma większości polskich liter. Mod składa je z części tego samego fontu, więc ą, ę czy ś wyglądają jak reszta tekstu.

## Instalacja

1. Pobierz **`SilksongPL-<wersja>.zip`** z [najnowszego wydania](https://github.com/PikselYT/silksong-po-polsku/releases/latest) i rozpakuj w dowolnym miejscu.
2. Zamknij grę i kliknij dwukrotnie **`Zainstaluj.bat`**. Instalator znajdzie grę (Steam albo GOG), a jeśli trzeba, wgra też [BepInEx](https://github.com/BepInEx/BepInEx), czyli program wczytujący mody.
   > Jeśli Windows pokaże niebieskie okno, kliknij *Więcej informacji*, potem *Uruchom mimo to*. Instalator to zwykły skrypt, można go przeczytać w `install.ps1`.
3. Uruchom grę i ustaw **język angielski** (*Options > Game > Language*). Mod podmienia angielskie teksty, przy innym języku nic nie robi.

Masz już BepInEx 5? Weź `SilksongPL-<wersja>-sam-plugin.zip` i rozpakuj go do folderu gry.

**Odinstalowanie:** `Odinstaluj.bat`. Mod nie zmienia plików gry ani zapisów.

## Ustawienia

W grze, w **Mods** w menu głównym albo w **Opcje > Mods** (działa też z menu pauzy):

<p align="center"><img src="docs/menu.png" alt="Zakładka Mods w opcjach gry" width="660"></p>

| Opcja | Co robi |
|---|---|
| **Spolszczenie** | włącza i wyłącza polskie teksty |
| **Nazwy własne** | *Po polsku*: Muszlowy Las, Dzwonna Bestia. *Oryginalne*: Shellwood, Bell Beast, a reszta zdania dalej po polsku |

Zmiana działa od następnego wyświetlonego tekstu, bez restartu gry.

## Znalazłeś błąd w tłumaczeniu?

Tłumaczenie przygotowało AI (Claude) na podstawie wszystkich tekstów gry. Podstawki nikt jeszcze nie przeszedł po polsku od początku do końca, więc na pewno trafią się pomyłki.
Zgłoś je w [Issues](https://github.com/PikselYT/silksong-po-polsku/issues), najlepiej ze zrzutem ekranu.

Wszystkie teksty są w jednym pliku, `spolszczenie.txt`, i można je poprawiać w Notatniku (w grze leży w `BepInEx\plugins\SilksongPL`):

```
KLUCZ|Tekst z nazwą {Fort Łupieżców=Scourer’s Fort}. <page>Następne okno dialogu.
```

W nawiasie jest najpierw polska nazwa, potem oryginalna. Znaczniki w ostrych nawiasach muszą zostać bez zmian.

## Kiedy coś nie działa

* **Teksty są po angielsku**: sprawdź język gry i opcję *Spolszczenie* w zakładce *Mods*.
* **Nie ma zakładki Mods**: uruchom `Zainstaluj.bat` jeszcze raz. Jeśli nie pomoże, zgłoś błąd i dołącz `BepInEx\LogOutput.log` z folderu gry.
* **Antywirus ostrzega przed `winhttp.dll`**: to część BepInEx, przez którą wczytują się mody. Sumę kontrolną oficjalnego archiwum znajdziesz w [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
* **Przestało działać po aktualizacji gry**: sprawdź, czy jest nowsza wersja moda.

Sprawdzone na wersji GOG 1.1.33502 z BepInEx 5.4.23.6 na Windows 11. Na Steamie jeszcze nie testowałem.

## Budowanie

Potrzebne są .NET SDK i gra z zainstalowanym BepInEx 5.

```powershell
powershell -File build.ps1 -GameDir "D:\Gry\Hollow Knight Silksong"
```

## Informacje prawne

Nieoficjalny projekt fanowski, niezwiązany z Team Cherry. Repozytorium nie zawiera kodu, grafik ani fontów z gry, a do działania potrzebna jest własna kopia gry.
Kod moda jest na licencji [MIT](LICENSE), prawa do oryginalnych tekstów ma Team Cherry.
