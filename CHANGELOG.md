# Zmiany

## 2.2.0

Spolszczenie ma teraz wspólną zakładkę Mody z naszymi pozostałymi modami. Do tego poprawione polskie litery, podpis na mapie i kilka tekstów.

### Zmiany w modzie

* Zakładka Mody pokazuje listę modów, a ustawienia spolszczenia mają w niej własny ekran: **Mody > Silksong po polsku**. Inne nasze mody dopisują się do tej samej listy.
* Wyłączone mody są na liście przygaszone. Gdy spolszczenie jest wyłączone, jego pozostałe opcje są wyszarzone.
* Zakładka jest teraz osobnym plikiem `PikselytMenu.dll`, wspólnym dla naszych modów. Instalator i `Aktualizuj.bat` wgrywają go razem ze spolszczeniem.
* Polskie litery nie zmieniają kroju na grubszy po przełączeniu języka gry. Wcześniej pomagało dopiero ponowne uruchomienie.
* Podpis „Dzwonny Gród” na dużej mapie łamie się na dwie linie i mieści w swojej krainie.
* Tytuł przed walką z Wielką Matką Jedwab jest po polsku. W angielskiej wersji gry to obrazek, więc dotąd zostawał nieprzetłumaczony.
* `install.sh --uninstall` (Linux, Steam Deck, macOS) nie usuwa już BepInEx, jeśli używają go inne mody. Wcześniej znikały razem z nim.
* Dotychczasowe ustawienia zostają.

### Poprawki tekstów

| Było | Jest | Dlaczego |
|---|---|---|
| „Grozoszpon” (kapitan piratów, boss dodatku) | „Szpon Grozy” | „Dreadclaw”. Zrost był dosłowną kalką i brzmiał sztucznie; dwa słowa brzmią jak prawdziwy przydomek kapitana. |
| „zasłonięte robaki” (stałe określenie robaków z Cytadeli, 8 zdań: opiekunka, Hornet, Córka Kuźni, szwaczka, kowal szpil, opis zadania) | „zakapturzone robaki” | „veiled bugs”. Słowo „veiled” opisuje strój, nie opętanie, a jednostki z Cytadeli mają na głowach kaptury. Sama gra nazywa to nakrycie kapturem: „forced to cowl their face forever more”, „shackled and cowled”, „remain cowled”, i te miejsca mieliśmy już jako „kaptur”. Tak samo zrobiła oficjalna wersja portugalska („insetos encapuzados”); pozostałe mają welon, który po polsku kojarzy się ze ślubem. Kaptur zachowuje skojarzenie zakonne. |
| „Pojmały mnie dziwne robaki o twarzach zasłoniętych welonami.” | „Pojmały mnie dziwne robaki w kapturach zasłaniających twarze.” | pierwszy opis tych samych robaków, spójnie z nowym określeniem |
| „Zasłaniają się w służbie wiary, a może jako niewolnicy czegoś większego...” | „Zakrywają twarze w służbie wiary, a może jako niewolnicy czegoś większego...” | „They veil themselves in service to their faith, or perhaps as slaves to something greater”. Jedyne zdanie w grze, które wiąże zasłoniętą twarz ze służbą i zniewoleniem. „Zasłaniać się czymś” znaczy po polsku także „wymawiać się”. |

## 2.1.4 (2026-12-28)

Wydanie z poprawkami tekstu. Kod moda bez zmian.

Piętnaście poprawek z trzech przeglądów: zdania, które brzmiały nienaturalnie po polsku (pierwsze wyłapane na zrzucie z gry), porównanie z ręcznym spolszczeniem NO DEER ALLOWED zdanie po zdaniu (5543 wspólne kwestie) oraz sprawdzenie miejsc dwuznacznych w angielskim w sześciu oficjalnych wersjach językowych gry (niemieckiej, francuskiej, hiszpańskiej, włoskiej, portugalskiej i rosyjskiej).

| Było | Jest | Dlaczego |
|---|---|---|
| „Może wam odpowiadać, jest tam bezpiecznie.” (Hornet do Pchlego Mistrza, 2 miejsca) | „Tam możecie znaleźć bezpieczeństwo, którego szukacie.” | zdanie bez podmiotu czytało się jak „może wam odpowiedzieć”; w oryginale „That place may well suit your needs for safety”, a pchły szukają właśnie bezpiecznego domu (po drodze odrzucone: „Powinno się wam nadać”, za potoczne dla Hornet) |
| „Cieszę się, że wam odpowiada, Pchli Mistrzu.” (2 miejsca) | „Cieszę się, że to miejsce wam odpowiada, Pchli Mistrzu.” | ten sam kłopot co wyżej: bez podmiotu „odpowiada” czyta się jak odpowiedź; oryginał ma „the location suits” |
| „To ciche jezioro i jego brzeg mogą się nadać.” | „…mogą okazać się odpowiednie.” | „may prove suitable”; „nadać się” za potoczne dla Hornet |
| „Nie wyjdziesz dobrze na tym, że zrobisz sobie ze mnie wroga.” | „Źle na tym wyjdziesz, jeśli zrobisz sobie ze mnie wroga.” | kalka z „You would not fare well to make an enemy of me” |
| „Winą niech dzielą się ci, co przyjdą po nas, jak im się podoba.” | „Winę niech rozdzielają wedle uznania ci, co przyjdą po nas.” | „apportion blame” to rozdzielać winę, a „dzielić się winą” znaczy co innego |
| „Ciało dobrze stworzone do walki” | „Ciało stworzone do walki” | kalka z „well suited for combat” |
| „Może być, że czeka cię jeszcze jakiś wzrost...” (Twórca Masek) | „…jeszcze jakiś rozwój...” | „growth” o postaci to rozwój; „wzrost” brzmiał sztywno. Potoczne „Może być, że” zostaje, bo tak mówi postać („Could be there's…”) |
| „Sięgnąć wysokości, które chcieliśmy ukryć, i pokłonić się prawdziwej władczyni tej krainy?” (Ostatni Dyrygent) | „Sięgnij wysokości… i pokłoń się prawdziwej władczyni tej krainy.” | w oryginale to polecenie („Reach those heights… and bow”), a u nas było trzecim pytaniem z rzędu |
| „Warto wiedzieć, gdzie ich szukać.” (opis znacznika handlarzy) | „Tym znacznikiem oznaczysz sobie, gdzie ich szukać.” | zdanie gubiło sam przedmiot („keep track of their locations with this pin”) |
| „…najbardziej z najbardziej młodych, żeby ich zebrać i wyhodować na silnych.” | „…a młodych najbardziej z najbardziej, żeby ich zebrać i żeby rośli silni.” | „our young most of most” to „przede wszystkim młodych”, a nie „najmłodszych z młodych”; łamana mowa pchły zostaje |
| „Ty i twoja dostawa, oboje możecie być krusi!” | „Ty i twoje dostawy, jedno i drugie bywa kruche!” | „oboje” nie pasuje do osoby i paczki |
| „Myślę, że masz bystrzejszy wzrok.” (Hornet do wartownika) | „Myślę, że widzisz więcej.” | „more perceptive than that”: zdanie urywało porównanie |
| „o niewidzialnym jarzmie, które rodzi się przez całe życie?” (Hornet do Evy o herbie) | „…które dźwiga się przez całe życie?” | „yoke born through a lifetime”: jarzmo się dźwiga, „born” czytamy jako „borne”; tak samo rozumie to ręczne tłumaczenie i pięć z sześciu sprawdzonych oficjalnych wersji gry (niemiecka, francuska, włoska, portugalska, rosyjska; hiszpańska ma dosłownie „zrodzone”) |
| „Ale mniejsza z tym... to był serdeczny gest” (naprawiacz z Kościanego Dna) | „A co ważniejsze... to był serdeczny gest” | odwrócony sens: „More than that, though” to „co ważniejsze”, a nie „mniejsza z tym”; zgodnie mówią to wszystkie sprawdzone oficjalne wersje („Und vor allem”, „Mais surtout”, „Ma c’è di più”, „Mas mais que isso”) |
| „Wyśpiewaliśmy wasze łańcuchy...” (wspomnienie pontyfika) | „Wyśpiewaliśmy twoje łańcuchy...” | angielskie „your” nie zdradza liczby; niemiecka, francuska, włoska i hiszpańska wersja mają liczbę pojedynczą, bo pontyfik mówi do uwięzionego Boskiego Jedwabiu, a nie do robaków |

## 2.1.3 (2026-12-27)

Wydanie z nowymi sposobami instalacji. Kod moda bez zmian.

* **Instalator w jednym pliku:** `SilksongPL-setup-2.1.3.exe`. Pobierasz, uruchamiasz, gotowe, bez wypakowywania archiwum. W środku jest ta sama paczka i ten sam skrypt co w `Zainstaluj.bat`.
* **Linux, Steam Deck i macOS (eksperymentalnie):** skrypt `install.sh` w obu paczkach. Logika sprawdzona na Ubuntu na atrapie folderu gry; gry z modem na tych systemach nikt jeszcze nie uruchomił.
* **Odinstalowanie z folderu moda:** `Odinstaluj.bat` leży teraz także w `BepInEx\plugins\SilksongPL`, nie trzeba trzymać pobranej paczki.
* **Strona projektu:** https://pikselyt.github.io/silksong-po-polsku/

Poprawka tekstu:

| Było | Jest | Dlaczego |
|---|---|---|
| „Ostry robaku” na początku zdania u Córki Kuźni w trzecim akcie (2 miejsca) | „Szpiczasty robaku” | w oryginale „pointy bug”; wcześniejsza poprawka 15 miejsc szukała zapisu małą literą i ominęła te dwa |

## 2.1.2 (2026-12-27)

Wydanie z samymi poprawkami tekstów, po przeglądzie nazw (tytuły postaci i nazwy na mapie). Kod moda bez zmian.

| Było | Jest | Dlaczego |
|---|---|---|
| tytuł „Znużony Pielgrzym" | „Znużona Pątniczka" | to kobieta: Sherma mówi o niej „biedna podróżniczka", Hornet zwraca się „pani" |
| tytuł „Uroczysty Pielgrzym" | „Poważny Pielgrzym" | „solemn" o osobie prowadzącej pogrzeb; uroczysta bywa okazja, nie robak |
| tytuł „Dawny Pokutnik" | „Stary Pokutnik" | „old" znaczy tu wiek („tak długo siedzę w ciszy"), a „dawny" to „były" |
| 12 nazw, które przy opcji „Nazwy własne: oryginalne" zostawały po polsku albo mieszały języki („Marchia March", „Festival Pcheł", „Łaźnia Citadel") | przełączają się w całości | brakowało zapisu obu wersji nazwy |
| „kaplica" tam, gdzie oryginał ma „shrine": Pierwsza Kaplica, Dzwonna Kaplica, Strażnik Kaplicy Seth i 27 miejsc w dialogach | „kapliczka": Pierwsza Kapliczka, Dzwonna Kapliczka, Strażnik Kapliczki Seth | „shrine" i „chapel" były jednym słowem; „kaplica" zostaje dla „chapel" (Kaplica Bestii, Zrujnowana Kaplica) |
| „wrzosowiska" w dialogach (26 miejsc), przy krainie o nazwie „Szare Moczary" | „moczary" | mapa i postacie nazywały to samo miejsce różnie; „moor" jest tu podmokłe („soaked moors", „dark pools") |
| boss „Wrzososkrzydły" (Moorwing) | „Skrzydło Moczarów" | po zmianie „moor" na moczary; nazwa trzyma oba człony oryginału i jest neutralna jak on (odrzucone: Moczaroskrzydły, Moczarnik, Szaroskrzydły, Postrach Moczarów) |
| „Skrzydło Moczarów grasowało wśród wież Szarych Moczarów" | „…grasowało wśród tutejszych wież" | „Moczarów" dwa razy w jednym zdaniu |

## 2.1.1 (2026-12-27)

Wydanie po pierwszym pełnym przeczytaniu tłumaczenia i po wzmocnieniu moda na wypadek aktualizacji gry.

### Odporność na aktualizacje gry
- Mod podpina się do funkcji gry po pozycji parametrów, a nie po ich nazwach. Przemianowanie parametru w łatce gry nie odłącza już tłumaczenia.
- Części moda startują osobno: tłumaczenie, polskie litery w foncie, klawisz F3 i zakładka Mody. Awaria jednej po łatce gry nie wyłącza pozostałych, a powód trafia do logu. Gdy nie da się podpiąć otwartego dialogu, klawisz F3 dalej przełącza pozostałe napisy.
- Przy starcie gry mod porównuje teksty gry ze swoimi i wypisuje brakujące do `BepInEx\plugins\SilksongPL\brakujace-teksty.txt`, w tym samym zapisie co `spolszczenie.txt`. Gdy niczego nie brakuje, pliku nie ma.

### Nowe teksty
- Napisy końcowe (nazwy działów, podziękowania, gratulacje), ekran ukończenia gry oraz ekrany trybu Stalowej Duszy. Wykrył je nowy mechanizm brakujących tekstów: 121 tekstów arkusza napisów końcowych nie było w tłumaczeniu. Nazwiska zostają bez zmian.

### Poprawki tekstów
Cały plik został przeczytany i porównany z oryginałem. Najważniejsze zmiany, z powodami (pełna historia jest w opisach commitów):

| Było | Jest | Dlaczego |
|---|---|---|
| „Szkoda ich na taką starą nikogo jak ja." | „Szkoda ich na taką nic nieznaczącą staruszkę jak ja." | kalka z „an old nobody like me" |
| „robaki w woalach", „zawoalowane robaki" | „zasłonięte robaki", a przy pierwszej wzmiance „robaki o twarzach zasłoniętych welonami" | „woal" jest rzadki, a „the veiled bugs" to w grze stałe przezwisko sług Cytadeli, więc potrzebna była krótka nazwa zamiast powtarzanego opisu |
| „Zasłaniają się woalami w służbie wiary" | „Zasłaniają się w służbie wiary" | bez trzeciego powtórzenia w jednej rozmowie |
| „trzymaj broń w pogotowiu" (3 miejsca) | „trzymaj broń w gotowości" | brzmi naturalniej |
| „ostry robaku" (15 miejsc) | „szpiczasty robaku" | w oryginale „pointy bug", czyli szpiczasty, a nie ostry |
| „nasze drżące członki" | „nasze drżące kończyny" | „członki" brzmią dziś niezręcznie, a w oryginale są ogólne „limbs" |
| „zrobiłaś coś ciepłego" | „to był serdeczny gest" | kalka z „a warm thing you did" |
| „ostrych niebezpieczeństw" | „ostrych, poszarpanych krawędzi" | kalka z „jagged dangers", a mowa o jaskiniach z kości |
| „Nasze życzenia idą z tobą" | „Życzymy ci powodzenia" | kalka z „our wishes go with you" |
| „twoje brutalne pomoce" | „twoje brutalne narzędzia" | „pomoce" w tym znaczeniu nie istnieją |
| „Obawiam się, że z całym szacunkiem, ale przegrywasz" | „Obawiam się, z całym szacunkiem, że przegrywasz" | pomieszany szyk zdania |
| „Zarobku na nas z tego nie masz" | „Nie zebrałaś dość paciorków, żeby na nas zarobić" | niezrozumiały skrót |
| „kradniesz zdobyczy życie" | „kradniesz życie ofiarom" | zły szyk, opis herbu |
| „igłowa" (16 miejsc, Szpilmistrzyni do Hornet) | „igiełko" | w oryginale „needle bug", „igłowa" brzmiało sztucznie |
| „robaki podróżowały nimi" | „robaki nimi jeździły" | sztywna kalka |
| „Daj gulasz!" | „Damy gulasz!" | druid daje, a nie prosi („Grant the stew!") |
| cudzysłowy “…” (37 miejsc) | „…” | polska typografia |
| „nieczystości depczą nam po piętach" | „nieczyste siły depczą nam po piętach" | „nieczystości" to po polsku ścieki, a chodzi o „impurities" w sensie religijnym |
| „cierpimy i tak nas osądzają" | „cierpimy i po tym się nas sądzi" | „i tak" czytało się jako „mimo wszystko" |
| „zostaniesz mocno w miejscu" | „ustoisz pewnie w miejscu" | kalka z „remain firmly in place" |
| „przez skalę twojej walki", „dąż do spokojniejszych zakończeń" | „przez to, jak wielką walkę rozpętałaś", „postaraj się o spokojniejszy finał" | sztywne kalki |
| „Bliżej, niż sama śmiałabym się dokopać" (2 miejsca) | „Bliżej sedna, niż sama śmiałabym się dokopać" | zdanie urywało się bez dopełnienia; oryginał ma „closer", więc „bliżej" zostaje |
| „może się wydawać sama radość i urok" | „samą radością i urokiem" | błąd przypadka |
| „Chyba, ale to chyba nie sądzisz" | „Chyba, och, chyba nie sądzisz" | pomieszane zdanie („Surely, oh surely") |
| pasożyt „trochę się rozwiązał" | „został… po części rozplątany" | scena po operacji: „has been unbound somewhat" to strona bierna i odwrócenie wcześniejszego „Cała oplątana" („all bound up") |
| „strachliwą gonitwą" | „pełną strachu gonitwą" | strachliwy bywa ktoś, nie gonitwa |
| „Biedactwo był tak roztrzęsiony" | „Biedak był tak roztrzęsiony" | niezgodny rodzaj |
| „Jakimże cudem jesteś, że wciąż..." | „Cóż z ciebie za cud, że wciąż..." | czytało się jako „jakim cudem", a chodzi o „what a marvel you are" |
| „twoje szpony wodzą te przeklęte nici" | „kierują tymi przeklętymi nićmi" | zły czasownik |
| „Tylko ja jeden, jaki żyje, umiem" | „Tylko ja jeden z żyjących umiem" | niezgrabna składnia |
| „To małe ciepło prawie już zapomniałam" | „O tym małym cieple prawie już zapomniałam" | błąd składni |
| „Na ile byś nie została" | „Na jak długo byś nie została" | błąd składni |
| „idzie z tobą cała nasza wiara i nasze życzenia" | „towarzyszy ci cała nasza wiara i nasze dobre życzenia" | kalka z „go with you" |
| „Ale kto to tak rzadko dba o cudzą skorupę?" | „Ale kto to taki rzadki, co dba o cudzą skorupę?" | odwrócony sens: w oryginale „who is this rare carer", czyli rzadki jest ten, kto dba |
| „Dajcie mi czas na badania, a odkryję, dlaczego" | „Z czasem, dzięki badaniom, odkryję dlaczego" | w oryginale „With time and study", nikt nikogo o czas nie prosi |
| „I niech cię to zasmuci, ale to moja igła zadała jej koniec" (2 miejsca) | „I muszę ci ze smutkiem powiedzieć, że to moja igła położyła jej kres" | zły tryb („you may sadly know") i kalka „zadać koniec" |
| „Trudno to wyjaśnić po prostu" (2 miejsca) | „Trudno to prosto wyjaśnić" | szyk |
| „Dobrze ci poszło, że dotarłeś aż tutaj" | „Dobrze się spisałeś, skoro dotarłeś aż tutaj" | kalka z „you've done well to make it" |
| „Jakby zła jesteś, Starsza" | „Wyglądasz na niezadowoloną, Starsza" | niezgrabne, oryginał „You seem displeased" |
| „Niech zabiją, zaciekle i po raz ostatni" (2 miejsca) | „Spraw, by biły, zaciekle i po raz ostatni" | chodzi o bicie serc („Make'em beat"), a „niech zabiją" czytało się jak zabijanie |
| „idą z tobą nasze najserdeczniejsze życzenia" (Pchli Mistrz) | „niech ci towarzyszą nasze najserdeczniejsze życzenia" | kalka z „go with you", jak wcześniej u Pavo |
| „opowiadają o jego uczynkach w samą porę" | „opowiadają, jak rycerz zjawiał się w samą porę" | kalka z „timely deeds" |
| „Ofiaruj swoją najpobożniejszą osobę" | „Ofiaruj swe najpobożniejsze ja" | „osoba" w tym znaczeniu zgrzyta („your most devout self") |
| „my tu nie prowadzimy jałmużny" | „my jałmużny nie rozdajemy" | jałmużny się nie prowadzi („we can't be offerin' charity") |
| „I mimo to chętnie tego pragnę" | „I mimo to tego pragnę, z radością" | „chętnie pragnąć" zgrzyta („And still I seek it, gladly") |
| dodatek: „Shakro", „Dziecię Dzierżące Igłę", „mojego mistrza" | „Shakra", „Dziecię z Igłą", „mojej mistrzyni" | niespójność z podstawką, gdzie mistrzyni Shakry jest kobietą, a zwrot brzmi „Dziecię z Igłą" |
| dodatek: „Mistrzu pcheł" (2 miejsca) | „Pchli Mistrzu" | niespójność z podstawką („Fleamaster") |
| dodatek: Nuu mówi „duża panienko" | „panno dorosła" | niespójność z podstawką („miss grown-up") |
| dodatek: „Zango" nieodmieniane (3 miejsca) | „Zanga", „z Zangiem" | w podstawce imię jest odmieniane |
| dodatek: badacz Plazmium mówi „Asystencie… Wróciłeś nareszcie, przyjacielu?" (4 formy męskie) | „Asystentko… Wróciłaś nareszcie, przyjaciółko?" | niespójność z podstawką; z kontekstu wynika, że mówi do Hornet, a nie do dawnego asystenta |
| „jak każą duszę", „które każą wszystko wokół" | „spustoszenia, jakie sieją w duszy", „które zatruwają wszystko wokół" | forma od „kazić" jest poprawna, ale czyta się jak „kazać" (EN „corruption", „corrupting") |
| dziennik: „unosi się od koralowej przeszłości", „któremu słucha się koralowa skorupa", „wyhodowana na wielką", „unosi się w wodzie" | „dryfujące stworzenie z koralowej przeszłości", „któremu posłuszna jest…", „wyhodowana do wielkich rozmiarów", „dryfujące stworzenie" | niezgrabne konstrukcje; „w wodzie" nie ma w oryginale („drifter") |
| „Uczta z Lęgu" | „Uczta dla Lęgu" | Łowczyni karmi swój lęg, nie zjada go („Broodfeast") |
| tabliczka w Memorium: „Wyciąć zewnętrzne… Zastój… Szpikowych Krain" | „Odciąć zewnętrzne… Stazis… krain Szpiku" | ten sam tekst był przetłumaczony inaczej niż w opisie relikwii |
| „Siostry, pająki" (zapis Tkaczy) | „Siostry, pajęczyce" | spójność z resztą tekstów Tkaczy |
| „z Śpiewnej Ostoi" (4 miejsca), „z Skorupiego Boru" (2 miejsca) | „ze Śpiewnej Ostoi", „ze Skorupiego Boru" | przyimek przed zbitką spółgłosek; przy oryginalnych nazwach zostaje „z Songclave" |
| osiągnięcia: „Jedwabne Umiejętności", „życzenie Zwiastuna", „Potrójna Pieśń" | „Umiejętności Jedwabiu", „życzenie Herolda", „Potrójna Melodia" | te same rzeczy nazywały się w osiągnięciach inaczej niż w grze |
| pieśni: „Ta pajęczasta pajęczyna", „Uciekajcie, wstrętne zwierzę!" | „Ta pajęcza pajęczyca", „Zmykaj stąd, ty wstrętne zwierzę!" | „spiderling" to pajęczyca, nie sieć; liczba mnoga nie zgadzała się z rzeczownikiem |
| „tkane po mistrzowsku, ale już z widocznym wiekiem" | „…ale widać już po nim wiek" | kalka z „showing signs of age" |
| pieśni bez rymu albo z rymem wymuszonym: Pan Grzyb, Nuu, Szpilmistrzyni, Szwaczka, handlarze pyłu, przewoźniczka z zatoki | zrymowane tak jak w oryginale (np. „pogadać wypada / rdza zjada / w pył się rozpada / radę da") | oryginał rymuje, u nas był przekład dosłowny |
| piosenki Shermy: „Druha mojego strzeż, blasku słoń-ca!", „Pływać mi pozwoliła", „radę jutru" | „Mą przyjaciółkę, proszę, zacho-owaj!", „Do pływania zaprasza nas", „troski porzucić" | Sherma nazywał Hornet „druhem"; wypełniacze dla rymu, których nie ma w oryginale |
| zagadka Pana Grzyba: „ten grzyb świadkiem przeszłości" | „By wiek mógł przeminąć w tego grzyba obecności" | grzyb ma być świadkiem przemijania wieku, nie przeszłości; wskazówki do miejsc bez zmian |

## 2.1.0 (2026-12-26)
- Aktualizacja jednym kliknięciem: `Aktualizuj.bat` w folderze moda pobiera nowe wydanie (ze sprawdzeniem sumy kontrolnej), a na życzenie najświeższe teksty z repozytorium.
- Zmiana opcji w zakładce Mody od razu odświeża mapę i pozostałe napisy.
- Szybkie przełączanie: klawisz F3 w każdej chwili przełącza polski i oryginalny tekst, także w otwartym dialogu.

Poprawki po porównaniu tekst po tekście z innym fanowskim spolszczeniem (NO DEER ALLOWED 1.3.1).
- Skorupa zamiast muszli wszędzie tam, gdzie chodzi o pancerz robaka: „Odłamki Skorup", „Skorupi Bór", „Skorupi Grób", „Skorupia Torba", „Znacznik Skorupy".
- Nowe polskie nazwy: Dzwonny Gród (Bellhart), Szare Moczary, Kamienna Płyta, Podwarsztaty, Śpiewna Ostoja, Czerwie Korytarze, Gromogniazdo, Gospoda w Pół Drogi, Organy Spalinowe, Szepczące Archiwa, Pierwsza Kaplica i Dzwonna Kaplica.
- Waluta to teraz paciorki, a nawleczony sznur to różaniec. Plazmium zamiast Plasmium, „zębaty" zamiast „trybikowy", Blade Ostrza, Igłolina (Needolin), Petardka, Szczudlak, Dźgołap, Pąklak, Pyłkownica.
- Polskie wykrzykniki zamiast angielskich („Ach", „Och", „Phi", „Uch").
- Drobne poprawki stylu w dialogach Garmonda i Grindle'a oraz w opisie latarni ogników.

## 2.0.1 (2026-12-26)
- Zakładka z ustawieniami nazywa się po polsku „Mody" (przy wyłączonym spolszczeniu „Mods").
- Poprawiona piosenka Shermy pod kościaną bramą.
- Pełna instrukcja instalacji i nowe zrzuty ekranu w README.

## 2.0.0 (2026-12-26)
- Cała podstawowa część gry po polsku, razem z menu, ekwipunkiem, dziennikiem i osiągnięciami (łącznie ponad 6200 tekstów).
- Mods także w menu głównym.
- Polskie litery w drobnych opisach w menu wyglądają jak reszta tekstu.

## 1.0.0 (2026-12-26)
- Polskie teksty całego dodatku Sea of Sorrow (770).
- Zakładka Mods w opcjach gry: włączanie spolszczenia i wybór polskich albo oryginalnych nazw własnych.
- Brakujące polskie litery w foncie dialogów.
- Instalator dla wersji Steam i GOG.
