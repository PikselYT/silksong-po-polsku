<h1 align="center">Silksong po polsku</h1>
<p align="center"><b>Nieoficjalne spolszczenie Hollow Knight: Silksong razem z dodatkiem Sea of Sorrow.</b></p>

<p align="center">
  <a href="https://github.com/PikselYT/silksong-po-polsku/releases/latest"><img alt="Najnowsza wersja" src="https://img.shields.io/github/v/release/PikselYT/silksong-po-polsku?color=c9a24a&label=wersja"></a>
  <a href="LICENSE"><img alt="Licencja MIT" src="https://img.shields.io/badge/kod-MIT-blue"></a>
  <img alt="Windows" src="https://img.shields.io/badge/system-Windows-0078d4">
</p>

<p align="center"><a href="https://pikselyt.github.io/silksong-po-polsku/"><b>Strona projektu</b></a>: pokaz przełączania języka i zrzuty z gry.</p>

## Co dostajesz

* **Całą grę i dodatek Sea of Sorrow po polsku.** Ponad 6200 tekstów: dialogi, notatki, zadania, dziennik, mapa, ekwipunek, menu, osiągnięcia, pieśni postaci i napisy końcowe. Po angielsku zostają tylko nazwiska twórców.
* **Klawisz F3: polski i oryginał na zmianę.** W każdej chwili, także w środku rozmowy, jednym klawiszem zamieniasz polski tekst na oryginalny i z powrotem. Zmienia się kwestia na ekranie, kolejne kwestie tej rozmowy, podpowiedzi przycisków, tytuły obszarów, mapa i ekwipunek. Przydaje się, gdy chcesz zobaczyć, jak coś brzmi w oryginale, albo sprawdzić nazwę przed zajrzeniem do wiki.
* **Nazwy własne po polsku albo oryginalne.** Wolisz Shellwood od Skorupiego Boru? Jeden przełącznik zostawia nazwy miejsc, postaci i przedmiotów po angielsku, a reszta zdania dalej jest po polsku.
* **Polskie litery w foncie gry.** Font dialogów nie ma większości polskich liter. Mod składa je z części tego samego fontu, więc ą, ę czy ś wyglądają jak reszta tekstu.
* **Ustawienia w menu gry.** Zakładka Mody w menu głównym i w opcjach, także z menu pauzy. Bez grzebania w plikach. Jeśli zainstalujesz [inne nasze mody](#nasze-pozostałe-mody), ich opcje będą w tej samej zakładce.
* **Instalację i aktualizację jednym kliknięciem.** `Zainstaluj.bat` sam znajduje grę (Steam albo GOG), a `Aktualizuj.bat` pobiera nowe wydanie i na życzenie najświeższe poprawki tekstów.
* **Odporność na aktualizacje gry.** Mod nie podmienia plików gry, więc po łatce gra dalej się uruchamia. Jego części (tłumaczenie, klawisz F3, zakładka Mody) startują osobno: gdy łatka zepsuje jedną, pozostałe działają. Nowe teksty z łatki zostają po angielsku, a mod wypisuje je do pliku `brakujace-teksty.txt`.
* **Nietknięte pliki gry i zapisy.** Mod działa obok gry i odinstalowuje się jednym skryptem.

Dla jasności: tłumaczenie przygotowało AI (Claude). Od wersji 2.1.1 cały tekst jest przeczytany i porównany z oryginałem, a poprawki z grania nanosimy na bieżąco. Działa na Windowsie. Jeśli wolisz tłumaczenie pisane przez ludzi, zajrzyj do sekcji [Inne polskie spolszczenia](#inne-polskie-spolszczenia).

<p align="center"><img src="docs/mszysta-grota.jpg" alt="Pierwsza lokacja w grze z polskim tytułem Mszysta Grota" width="760"></p>

| | |
|---|---|
| ![Sherma śpiewa pod kościaną bramą](docs/dialog.jpg) | ![Rozmowa z Córką Kuźni](docs/corka-kuzni.jpg) |
| ![Spotkanie z karawaną pcheł](docs/pchla-karawana.jpg) | ![Menu główne po polsku z przyciskiem Mody](docs/menu-glowne.jpg) |
| ![Pierwsze spotkanie ze Szwaczką](docs/szwaczka.jpg) | ![Tytuł krainy Szare Moczary](docs/szare-moczary.jpg) |

Zrzuty pochodzą z pierwszego aktu gry.

**Klawisz F3** podmienia tekst na ekranie, bez wychodzenia z rozmowy. Ta sama kwestia przed naciśnięciem i po nim:

<p align="center"><img src="docs/f3.jpg" alt="Ta sama kwestia dialogu po polsku i w oryginale, przełączona klawiszem F3" width="660"></p>

## Co nowego

* **2.2.0:** zakładka Mody wspólna z naszymi pozostałymi modami, polskie litery bez zmiany kroju po przełączeniu języka gry, podpis „Dzwonny Gród” mieści się na dużej mapie. W tekstach między innymi Szpon Grozy zamiast Grozoszponu i zakapturzone robaki zamiast zasłoniętych.
* **2.1.4:** piętnaście poprawek tekstu po trzech przeglądach: zdania nienaturalne po polsku, porównanie z ręcznym spolszczeniem zdanie po zdaniu oraz sprawdzenie dwuznacznych miejsc w sześciu oficjalnych wersjach językowych gry.
* **2.1.3:** instalator w jednym pliku `.exe` (bez wypakowywania), eksperymentalny skrypt `install.sh` dla Linuksa, Steam Decka i macOS, odinstalowanie prosto z folderu moda.
* **2.1.2:** przegląd nazw. Moczary zamiast wrzosowisk (mapa i postacie nazywały tę samą krainę różnie), boss Skrzydło Moczarów, kapliczka dla „shrine” i kaplica dla „chapel”, poprawione tytuły postaci.
* **2.1.1:** odporność na aktualizacje gry i plik `brakujace-teksty.txt`, napisy końcowe i ekrany Stalowej Duszy po polsku, kilkadziesiąt poprawek po przeczytaniu całego tłumaczenia, rymy w pieśniach tam, gdzie rymuje oryginał.
* **2.1.0:** klawisz F3, `Aktualizuj.bat`, poprawki po porównaniu z ręcznym spolszczeniem.

Każda poprawka tekstu jest opisana w [CHANGELOG](CHANGELOG.md) jako „było, jest, dlaczego”.

## Instalacja

**[Pobierz najnowszą wersję](https://github.com/PikselYT/silksong-po-polsku/releases/latest)** · Windows · sprawdzone na Silksong 1.1.33502 (Sea of Sorrow) w wersji GOG · na Steamie powinno działać tak samo, ale nie było jeszcze testowane

W skrócie:

1. **Pobierz** `SilksongPL-setup-<wersja>.exe`.
2. **Uruchom go**, sam znajdzie grę. Windows pokaże niebieskie okno, bo plik nie ma płatnego podpisu: kliknij *Więcej informacji*, potem *Uruchom mimo to*.
3. **Ustaw w grze język angielski.** Gotowe, gra jest po polsku.

Wolisz widzieć, co uruchamiasz? Pobierz `SilksongPL-<wersja>.zip`, wypakuj go i uruchom `Zainstaluj.bat`. To ten sam instalator jako zwykły skrypt, opisany niżej krok po kroku.

Chcesz od razu także inne nasze mody? Spolszczenie jest też we [wspólnym instalatorze](https://pikselyt.github.io/silksong-mods-hub/pl/), w którym zaznaczasz, co ma trafić do gry.

### Krok po kroku

**Samo wypakowanie paczki nie wystarczy**, po nim trzeba jeszcze uruchomić instalator. Całość trwa około minuty.

1. **Pobierz** `SilksongPL-<wersja>.zip` z [najnowszego wydania](https://github.com/PikselYT/silksong-po-polsku/releases/latest) (sekcja *Assets* na dole strony).
2. **Wypakuj całe archiwum** do dowolnego folderu, na przykład na pulpit: prawy przycisk myszy, *Wyodrębnij wszystkie*. Nie musi to być folder gry. Nie uruchamiaj instalatora z wnętrza zipa, bo nie znajdzie potrzebnych plików.
3. **Zamknij grę**, jeśli jest włączona.
4. **Kliknij dwukrotnie `Zainstaluj.bat`.** Otworzy się okno, w którym instalator po kolei:
   - znajdzie grę w wersji Steam albo GOG, a jeśli mu się nie uda, poprosi o wskazanie folderu z plikiem `Hollow Knight Silksong.exe`,
   - wgra [BepInEx](https://github.com/BepInEx/BepInEx), czyli program wczytujący mody (jest w paczce). Jeśli już go masz, zostawi go bez zmian,
   - skopiuje spolszczenie do `BepInEx\plugins\SilksongPL` w folderze gry.

   Kiedy zobaczysz *Gotowe!*, naciśnij Enter. Wypakowany folder możesz usunąć albo zostawić, żeby mieć pod ręką `Odinstaluj.bat`.
5. **Uruchom grę** tak jak zawsze, przez Steam, GOG albo skrót.
6. **Ustaw język angielski**: *Options > Game > Language > English*. Mod podmienia angielskie teksty, więc przy innym języku nic nie zmieni.

Gotowe: menu jest po polsku, a w menu głównym pojawia się przycisk **Mody**. W trakcie gry **F3** przełącza polski i oryginalny tekst.

> **Windows pokazuje niebieskie okno?** Kliknij *Więcej informacji*, potem *Uruchom mimo to*. Instalator to zwykły skrypt, można go przeczytać w `install.ps1`.
>
> **Instalator pisze, że Windows nie pozwala zapisywać w folderze gry?** Kliknij `Zainstaluj.bat` prawym przyciskiem i wybierz *Uruchom jako administrator*.

### Masz już BepInEx 5

Tylko wtedy wystarczy samo wypakowanie. Pobierz `SilksongPL-<wersja>-sam-plugin.zip` i wypakuj go do folderu gry, tego z plikiem `Hollow Knight Silksong.exe`.

### Aktualizacja

Zamknij grę i kliknij dwukrotnie `Aktualizuj.bat` w folderze `BepInEx\plugins\SilksongPL` w grze. Skrypt:

1. sprawdza na GitHubie najnowsze wydanie i porównuje je z zainstalowanym,
2. jeśli jest nowsze, pobiera paczkę, sprawdza jej sumę kontrolną i podmienia pliki moda,
3. pyta, czy pobrać też najświeższe teksty prosto z repozytorium. Poprawki tłumaczenia trafiają tam częściej niż nowe wydania.

Ustawienia zostają. Poprzednie teksty skrypt zachowuje obok jako `spolszczenie.poprzednie.txt`, więc własne poprawki nie przepadną, ale trzeba je przenieść ręcznie. Skrypt nie rusza plików gry ani zapisów i łączy się tylko z GitHubem.

`Aktualizuj.bat` jest w paczkach od wersji 2.1.0. Starszą wersję zaktualizuj ręcznie: zrób to samo co przy instalacji, z nowszą paczką, bez usuwania czegokolwiek.

### Odinstalowanie

Zamknij grę i kliknij dwukrotnie `Odinstaluj.bat` w folderze `BepInEx\plugins\SilksongPL` w grze (jest też w pobranej paczce). Jeśli BepInEx wgrał ten instalator i nie masz innych modów, zapyta, czy usunąć też jego. Mod nie zmienia plików gry ani zapisów.

## Ustawienia

W grze, w **Mody > Silksong po polsku** w menu głównym albo w **Opcje > Mody > Silksong po polsku** (działa też z menu pauzy). Przy wyłączonym spolszczeniu zakładka nazywa się *Mods*.

<p align="center"><img src="docs/menu.png" alt="Ekran spolszczenia w zakładce Mody" width="660"></p>

| Opcja | Co robi |
|---|---|
| **Spolszczenie** | włącza i wyłącza polskie teksty |
| **Nazwy własne** | *Po polsku*: Skorupi Bór, Dzwonna Bestia. *Oryginalne*: Shellwood, Bell Beast, a reszta zdania dalej po polsku |
| **Szybkie przełączanie** | klawisz **F3** w każdej chwili przełącza polski i oryginalny tekst, także w otwartym dialogu |

Zmiana działa od razu, bez restartu gry. Klawisz F3 podmienia kwestię, która jest na ekranie, i wszystkie następne, więc łatwo porównać tłumaczenie z oryginałem. Inny klawisz ustawisz w pliku `BepInEx\config\pikselyt.silksong.pl.cfg` (pole `Klawisz`).

## Linux, Steam Deck i macOS (eksperymentalnie)

W paczce jest też skrypt `install.sh`. Wypakuj paczkę, otwórz terminal w jej folderze i uruchom:

```bash
bash install.sh
```

Skrypt znajduje grę w bibliotekach Steama, rozpoznaje jej wersję (linuksowa, macOS albo windowsowa uruchamiana przez Protona), pobiera pasujący BepInEx 5 z jego oficjalnego repozytorium, sprawdza sumę kontrolną i kopiuje spolszczenie. Na końcu wypisuje, co wpisać w opcjach uruchamiania gry w Steamie. Gdy nie znajdzie gry, podaj folder sam: `bash install.sh --game-dir "/ścieżka/do/gry"`. Odinstalowanie: `bash install.sh --uninstall`. BepInEx zostaje, jeśli używają go inne mody.

Uczciwie o stanie: logika skryptu jest sprawdzona na Ubuntu na atrapie folderu gry, ale samej gry z modem nikt jeszcze nie uruchomił na Linuksie ani na macOS. Jeśli spróbujesz, daj znać w [zgłoszeniach](https://github.com/PikselYT/silksong-po-polsku/issues), czy zadziałało.

## Znalazłeś błąd w tłumaczeniu?

Tłumaczenie przygotowało AI (Claude) na podstawie wszystkich tekstów gry. Cały plik został potem przeczytany i porównany z oryginałem, a miejsca podejrzane sprawdzone w kontekście sceny. Gry nikt jeszcze nie przeszedł po polsku od początku do końca, więc zdania, które dobrze wyglądają na papierze, a zgrzytają na ekranie, na pewno się trafią.
Zgłoś je w [Issues](https://github.com/PikselYT/silksong-po-polsku/issues), najlepiej ze zrzutem ekranu.

Jeśli po aktualizacji gry widzisz angielskie zdania, to nowe teksty, których mod jeszcze nie zna. Ich lista jest w `BepInEx\plugins\SilksongPL\brakujace-teksty.txt` (plik powstaje tylko wtedy, gdy czegoś brakuje). Możesz dołączyć go do zgłoszenia.

Wszystkie teksty są w jednym pliku, `spolszczenie.txt`, i można je poprawiać w Notatniku (w grze leży w `BepInEx\plugins\SilksongPL`):

```
KLUCZ|Tekst z nazwą {Fort Łupieżców=Scourer’s Fort}. <page>Następne okno dialogu.
```

W nawiasie jest najpierw polska nazwa, potem oryginalna. Znaczniki w ostrych nawiasach muszą zostać bez zmian.

## Inne polskie spolszczenia

Nie jesteśmy jedyni i dobrze, im więcej Silksonga po polsku, tym lepiej.

**[Spolszczenie zespołu NO DEER ALLOWED](https://hydall.github.io/Silksong-PL/)** to ręczne tłumaczenie podstawowej gry, robione i ogrywane przez ludzi. Działa na Windowsie, Linuksie i macOS, a polski pojawia się w nim jako zwykły język w opcjach gry. Ma świetne, pomysłowe nazwy własne i bardzo naturalną polszczyznę. Jeśli chcesz przejść podstawkę w tłumaczeniu pisanym przez ludzi, zacznij od niego.

Porównaliśmy oba tłumaczenia tekst po tekście (stan na grudzień 2026, ich wersja 1.3.1) i sporo się z tego nauczyliśmy. Po tej lekturze poprawiliśmy u siebie między innymi angielskie wykrzykniki, „muszle” w miejscach, gdzie chodziło o skorupy robaków, oraz zbyt dosłowne nazwy krain. Potem przeczytaliśmy całe własne tłumaczenie od początku do końca. Nazwy i teksty są nasze, nie kopiowaliśmy cudzych, ale inspirację uczciwie odnotowujemy.

Czym się różnimy: nasze spolszczenie obejmuje też dodatek Sea of Sorrow, nie podmienia plików gry i pozwala jednym przełącznikiem wrócić do oryginalnych nazw własnych.

Znasz inne polskie spolszczenie Silksonga albo Hollow Knighta? Daj znać w [Issues](https://github.com/PikselYT/silksong-po-polsku/issues), dopiszemy.

## Nasze pozostałe mody

* **[Statystyki](https://pikselyt.github.io/silksong-stats/pl/)**: paski zdrowia przeciwników i bossów, obrażenia broni i umiejętności w ekwipunku.
* **[Wygoda](https://pikselyt.github.io/silksong-qol/pl/)**: powrót do ławki z menu pauzy, zestawy narzędzi, szybsze dialogi i oznaczenia na mapie.
* **[Walki z bossami](https://pikselyt.github.io/silksong-boss-rematch/pl/)**: jeszcze raz stajesz do walki z pokonanym bossem, a mod mierzy czas.

Wszystkie są na [stronie zbiorczej](https://pikselyt.github.io/silksong-mods-hub/pl/) razem ze wspólnym instalatorem. *English: [Silksong Mods](https://pikselyt.github.io/silksong-mods-hub/).*

## Kiedy coś nie działa

* **Teksty są po angielsku**: sprawdź język gry i opcję *Spolszczenie* w zakładce *Mody*.
* **Nie ma przycisku Mody**: samo wypakowanie paczki nie wystarczy, uruchom `Zainstaluj.bat`. Jeśli nie pomoże, zgłoś błąd i dołącz dwa logi: `BepInEx\LogOutput.log` z folderu gry oraz `Player.log` z `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight Silksong`. Wpisy moda zaczynają się od `[SilksongPL]`.
* **Antywirus ostrzega przed `winhttp.dll`**: to część BepInEx, przez którą wczytują się mody. Sumę kontrolną oficjalnego archiwum znajdziesz w [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
* **Po aktualizacji gry część tekstów jest po angielsku**: to nowe teksty z łatki. Uruchom `Aktualizuj.bat`, a jeśli nic nie zmieni, zgłoś to i dołącz `brakujace-teksty.txt` z folderu `BepInEx\plugins\SilksongPL`.
* **Po aktualizacji gry przestała działać jedna funkcja** (na przykład F3 albo zakładka Mody): pozostałe powinny działać dalej. Powód jest w `Player.log` we wpisie `[SilksongPL] część … nie działa z tą wersją gry`. Zgłoś błąd z tym logiem.

Sprawdzone na wersji GOG 1.1.33502 z BepInEx 5.4.23.6 na Windows 11. Na Steamie jeszcze nie testowane.

## Budowanie

Potrzebne są .NET SDK i gra z zainstalowanym BepInEx 5.

```powershell
powershell -File build.ps1 -GameDir "D:\Gry\Hollow Knight Silksong"
```

## Autorzy

* **PikselYT:** pomysł, decyzje o tłumaczeniu i wyglądzie, granie po polsku i wyłapywanie błędów.
* **Claude (AI firmy Anthropic):** tłumaczenie i jego porównanie z oryginałem, kod moda, instalator, strona i automatyczne próby w grze.

## Informacje prawne

Nieoficjalny projekt fanowski, niezwiązany z Team Cherry. Repozytorium nie zawiera kodu, fontów ani plików wyjętych z gry, a do działania potrzebna jest własna kopia gry. Zrzuty ekranu i oficjalne grafiki dodatku na stronie projektu należą do Team Cherry.
Kod moda jest na licencji [MIT](LICENSE), prawa do oryginalnych tekstów ma Team Cherry.
