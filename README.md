# Projektowanie gier w środowisku UNITY
## 1. Omów pojęcie ludologii.

Ludologia to dziedzina nauki badająca gry, skupiająca się na regułach, mechanice, wyborach, strategii i tym, jak działa gra.

**Zakres**: dziedzina humanistyki badająca gry z perspektywy estetycznej, psychologicznej, socjologicznej, kulturoznawczej, ekonomicznej i narratologicznej.

**Narzędzia analizy**:

- **MDA**: mechanika (dane, algorytmy), dynamika (zachowanie w trakcie gry), estetyka (emocje gracza)
- **FDD**: elementy formalne, dramatyczne i dynamiczne
- **Tetrada**: podstawowa (Schell) i warstwowa (Bond)

## 2. Omów koncepcję sceny w Unity (diagram z 5 przestrzeniami sceny).

Zanim obiekt ze sceny pokaże się na pikselach monitora, jego współrzędne przechodzą przez 5 przestrzeni za pomocą 4 przekształceń.

1. **Przestrzeń obiektu**: lokalne współrzędne względem samego obiektu (jego pivota)
2. **Przestrzeń świata**: globalny układ współrzędnych dla wszystkich obiektów na scenie
3. **Przestrzeń kamery**: scena widziana z punktu kamery (wzdłuż osi `-z`)
4. **Kanoniczny obszar widzenia**: uproszczony kadr, obcina się wszystko poza zasięgiem kamery
5. **Przestrzeń ekranu**: układ 2D odpowiadający fizycznym pikselom ekranu

4 przekształcenia:

- modelowanie (przesunięcie, obrót, skala)
- widoku/kamery
- projekcji
- ekranu/viewportu

## 3. Omów różne widoki w grach.

Widok w grze określa, w jaki sposób prezentujemy przestrzeń graczowi i ile stopni swobody ma obiekt, podstawowy podział to 2D, 3D i 2,5D.

- **Kryterium stopni swobody (DOF)**: liczba prostopadłych kierunków i osi obrotu
- **2D (3 DOF: przesunięcia X,Y, obrót Z)**: płaski świat bez głębi; z boku, z góry
- **3D (6 DOF: przesunięcia X,Y,Z, obroty X,Y,Z)**: pełna przestrzeń z głębią; FPP - oczami postaci, TPP - zza pleców/ramienia
- **2,5D**: grafika wygląda na 3D, ale ruch ograniczony do 2D; rzut izometryczny

W Unity przez **Cinemachine**: FPP (`Hard Lock To Target` + `Pan Tilt`), TPP (`Third Person Follow` / `Orbital Follow`), 2D (`Position Composer` + `Confiner 2D`).

Typowe FOV: FPP 60-75, TPP 50-65, widok strategiczny 30-45.

## 4. Omów ogólną koncepcję modelowania fizyki.

Unity nie liczy dokładnej fizyki z rzeczywistości, tylko jej szybkie dyskretne przybliżenie - w stałych krokach czasu przesuwa bryły zgodnie z siłami i sprawdza zderzenia.

- **Silniki fizyki**: PhysX (3D), Box2D (2D), DOTS/ECS Unity Physics, Havok. Fizyka 2D i 3D to osobne silniki (obiekty 2D nie zderzają się z 3D)
- **Elementy obiektu fizycznego**: `Rigidbody` (masa, bezwładność, ruch), `Collider` (kształt do zderzeń) i `Physics Material` (tarcie, sprężystość)
- **Typy ciał**: dynamiczne (pełna symulacja sił i grawitacji), kinematyczne (`Is Kinematic` - sterowane skryptem, ignorują siły, pchają dynamiczne), statyczne (sam `Collider`, bez `Rigidbody` - ściany, podłogi)
- **Stały krok fizyki**: obliczenia w `FixedUpdate` domyślnie co `0,02 s` (50 Hz, nie zależy od FPS), wejście gracza sprawdzamy w `Update` (zależy od FPS)
- **Ważne mechanizmy**: `Mass` (stosunek mas zderzających się obiektów), `Linear/Angular Damping` (uproszczony opór ruchu), `Use Gravity`, `Constraints` (blokowanie osi), `Interpolate` (wygładzenie obrazu między krokami), uśpienie ciał (`Sleeping`) dla oszczędności CPU

Ciał z `Rigidbody` nie przesuwamy przez `transform.position`, tylko przez siły, `linearVelocity` albo `MovePosition/MoveRotation`, `transform.position` powoduje teleportację.

## 5. Omów różne tryby ustawień AddForce/AddTorque

`AddForce` nadaje ruch postępowy, a `AddTorque` obrotowy. Trybem ustawiamy czy działamy ciągle czy jednym uderzeniem, oraz czy masa obiektu ma znaczenie.

| Działanie \ Masa (moment bezwładności) | Masa ma znaczenie | Masa nie ma znaczenia |
| --- | --- | --- |
| Ciągłe (co krok w `FixedUpdate`) | `Force` | `Acceleration` |
| Jednorazowe (instant) | `Impulse` | `VelocityChange` |

## 6. Wyjaśnij podstawowe mechanizmy działania skryptów.

Skrypt w Unity to własny komponent napisany w C# i podpięty do obiektu, którego metody są automatycznie uruchamiane przez silnik w odpowiednich momentach.

- **Komponent `MonoBehaviour`**: skrypt to klasa dziedzicząca po `MonoBehaviour`, nazwa pliku musi być zgodna z nazwą klasy
- **Wywołania przez silnik**: `Awake`, `Start`, `Update`, `FixedUpdate` są wywoływane w ramach cyklu życia
- **Inspektor i referencje**: serializowane pola pozwalają stroić zachowanie w edytorze bez zmiany kodu, inne komponenty pobieramy raz (w `Awake`/`Start`) przez `GetComponent<T>()`
- **Ruch i zdarzenia**: w `Update` mnożymy przez `Time.deltaTime` (niezależne od FPS), fizykę robimy w `FixedUpdate`, a wejście przez Input System (`OnMove`, `OnJump`)

## 7. Omów różnice między klasami a strukturami w Unity/C#.

Klasa to **typ referencyjny** (przechowywany na **stercie / heap**, działa jak link do wspólnego obiektu), a struktura to **typ wartościowy** (przechowywany na **stosie / stack** lub **inline**, działa jak kopia).

Klasy mogą dziedziczyć i przyjmować wartości `null`; struktury nie mogą dziedziczyć po innych, ale mogą implementować interfejsy i nie mogą być `null`.

Przykłady klas: `MonoBehaviour`, `ScriptableObject`, złożone obiekty współdzielone; struktury - małe, często używane dane: `Vector3`, `Quaternion`, `Color`.

Małe struktury są szybkie, duże spowalniają program przez kosztowne kopiowanie przy przekazywaniu do metod.

## 8. Omów znaczenie atrybutów w skryptach w Unity.

Atrybut to metadana w `[...]` nad polem, metodą lub klasą, która mówi silnikowi, jak ten element pokazać w Inspektorze, zapisać albo wykonać bez zmiany logiki w kodzie.

- **Atrybuty Inspektora**: `[SerializeField]` (pokazuje i zapisuje pole prywatne), `[HideInInspector]` (ukrywa pole publiczne), `[Range(min, max)]`, `[Tooltip("...")]` (podpowiedź)
- **Atrybuty komponentów**: `[RequireComponent(typeof(...))]`, `[DisallowMultipleComponent]`
- **Atrybuty wykonania**: `[ContextMenu("...")]`, `[ContextMenuItem]`, `[ExecuteInEditMode]`

## 9. Scharakteryzuj podejście do serializacji i hermetyzacji w kontekście modyfikatorów dostępu w Unity.

Serializacja zapisuje wartości pól, a hermetyzacja chroni je przed dostępem z innych skryptów. `[SerializeField] private` łączy oba podejścia.

| Deklaracja pola | W Inspektorze | Serializowane | Dostęp z innych klas |
| --- | --- | --- | --- |
| `public` | tak | tak | tak (zła praktyka - łamie hermetyzację) |
| `[SerializeField] private` | tak | tak | nie (zalecana praktyka) |
| `[HideInInspector] public` | nie | tak | tak |
| `[NonSerialized] public` | nie | nie | tak |
| `private` | nie | nie | nie |

Innym skryptom wystawiamy dostęp przez metody lub właściwości tylko do odczytu.

## 10. Jakie elementy powinien zawierać Game Design Document?

GDD to dokument projektowy dla całego zespołu - opisuje, jaką grę robimy, jak się w nią gra, jak wygląda i jak ją zrealizujemy. Jest "żywy" - aktualizuje się go po testach i kolejnych iteracjach. Odpowiada tetradzie podstawowej.

1. **Co robimy?**: tytuł, gatunek, krótki opis, platformy docelowe, grupa docelowa i inspiracje
2. **Jak się gra**: cele, zasady, pętla rdzeniowa, sterowanie, zasoby, warunki wygranej/przegranej i krzywa trudności
3. **O czym jest gra?**: fabuła, świat, postacie, struktura poziomów i progresji
4. **Jak wygląda i brzmi?**: kierunek artystyczny, dźwięk/muzyka, menu, HUD, diagram przepływu ekranów
5. **Jak ją zbudujemy?**: technologia/silnik, zakres (MVP), harmonogram, zespół i ewentualna monetyzacja

## 11. Omów etapy produkcji gier.

Tworzenie gry opiera się na cyklu życia oprogramowania, jest mocno iteracyjne - w każdej pętli sprawdzamy czy kod działa, czy gra bawi.

1. **Preprodukcja** - pomysł, GDD, prototyp
2. **Produkcja** - budowa gry, alpha (działające mechaniki), beta (kompletna treść)
3. **Testy** - zapewnienie jakości, playtesty z graczami
4. **Wydanie i wsparcie** - premiera, łatki, aktualizacje

- **Phase I: Setup** (zespół, doprecyzowanie pomysłu i fabuły)
- **Phase II: Initial Development** (wczesne koncepty, lista funkcji i wykonalność, lista zasobów)
- **Phase III: Main Development** (zasoby, UI, składanie gry, kompozytor i testerzy)
- **Phase IV: Testing** (buildy testowe, poprawki z feedbacku, muzyka/SFX)
- **Phase V: Publication** (materiały promo, poprawa błędów, publikacja i rozliczenia)

Cykl życia oprogramowania: wymagania i specyfikacja -> projektowanie -> implementacja -> testowanie -> konserwacja (pielęgnacja).

Walidacja vs weryfikacja: walidacja - czy budujemy właściwy produkt, weryfikacja - czy budujemy go poprawnie.

## 12. Omów koncepcję tetrady podstawowej.

Tetrada podstawowa (The Art of Game Design) mówi, że każda gra składa się z 4 wzajemnie powiązanych elementów. Opisuje grę jako dzieło projektanta, bez graczy.

1. **Mechanika**: reguły i zasady interakcji - odróżnia grę od filmu czy książki
2. **Estetyka**: gracz odbiera zmysłami (grafika, dźwięk, wibracje, styl, okładka)
3. **Historia (narracja)**: opowieść, sekwencja zdarzeń i świat gry
4. **Technologia**: dzięki czemu gra działa (silnik, kod, sprzęt; w planszówce karton, kostka, pionki)

- **Widoczność dla gracza**: wszystkie 4 elementy są równie ważne, ale gracz najbardziej widzi **estetykę**, a najmniej **technologię**

## 13. Omów koncepcję tetrady warstwowej - wbudowanej.

Tetrada warstwowa rozwija 4 elementy tetrady podstawowej na 3 warstwy. Warstwa wbudowana to wszystko, co projektant zapisał w grze, zanim ktokolwiek zagra.

- **Kontrola projektanta**: ma tylko wpływ na warstwę wbudowaną - pozostałe (dynamiczna i kulturowa) kształtuje pośrednio
- **Mechanika**: cele (krótko-, średnio- i długoterminowe), relacje między graczami, reguły, granice, zasoby, przestrzenie i tabele, wzorce interakcji, role graczy
- **Estetyka**: odbiór 5 zmysłami; pełni funkcje budowania nastroju i przekazania informacji (efekty dźwiękowe = natychmiastowe, muzyka = nastrój, dialog = złożone treści)
- **Narracja**: zaplanowane z góry przesłanie, sceneria, postacie i fabuła
- **Technologia**: silnik gry, kod (skrypty), dane (poziom, masa, tarcie) i sprzęt IO

## 14. Omów koncepcję tetrady warstwowej - dynamicznej.

Warstwa dynamiczna powstaje, gdy ktoś uruchamia grę - do projektu gracz dołącza swoje decyzje, umiejętności i oczekiwania.

- **Emergencja**: z połączenia prostych reguł i graczy rodzą się nowe, niezaprogramowane sytuacje (komputer Minecraft)
- **Mechanika**: strategie graczy, reguły (przejście bez zabijania), sensowne granie (skutki gracza muszą być rozróżnialne i wpływają na dalszą grę)
- **Estetyka**: proceduralna (generowana na żywo przez kod: cząsteczki, zniszczenia fizyczne) oraz środowiskowa (otoczenie gracza: pokój, ekran, hałas)
- **Narracja**: historie współtworzone przez gracza w każdej sesji
- **Technologia**: symulacja fizyki, AI i generowanie proceduralne w czasie rzeczywistym

## 15. Omów koncepcję tetrady warstwowej – kulturowej.

Warstwa kulturowa to wszystko, co fani i społeczność tworzą wokół gry poza samą rozgrywką, przejmując ją i nadając jej własne znaczenie.

- **Mechanika** - mody, własne poziomy, nowe tryby gry
- **Estetyka** - fan art, cosplay, muzyka inspirowana grą
- **Narracja** - fan fiction, machinima (nagrywana w grze), memy i parodie
- **Technologia** - poradniki, edytory, kalkulatory oraz użycie technologii gry poza grami

Oficjalne filmy, komiksy czy gadżety NIE należą do warstwy kulturowej.

## 16. Omów podstawowe komponenty w Unity.

Komponent to klocek realizujący jedną funkcję (wygląd, fizyka, dźwięk), który dokładamy do obiektu gry.

- **`Transform`**: pozycja, rotacja, skala - ma go każdy `GameObject`
- **Wygląd**: w 3D `Mesh Filter` + `Mesh Renderer`; w 2D `Sprite Renderer`
- **Fizyka**: `Collider`, `Collider2D` oraz `Rigidbody`, `Rigidbody2D`, `CharacterController`
- **Interfejs uGUI**: `Canvas`, `Image`, `TextMeshProUGUI`, `Button`
- **Pozostałe**: `Camera`, `Light`, `Audio Source`, `Animator`, własne skrypty (`MonoBehaviour`)

## 17. Omów podstawowe obiekty gry w Unity.

`GameObject` to podstawowy klocek sceny - pusty pojemnik z komponentem `Transform`, kolejne komponenty decydują, czy to kamera, światło czy postać.

- **Hierarchia rodzic-dziecko**: każdy `GameObject` ma `Transform`; dziecko porusza się, obraca, dezaktywuje razem z rodzicem
- **Podstawowe gotowe obiekty**: Empty, 3D (prymitywy: Cube, Sphere), 2D (Sprite), Camera, Light, UI (Canvas, Button), Audio
- **Prefab**: szablon zapisany w projekcie
- **Identyfikacja**: tagi i warstwy

## 18. Omów koncepcję tworzenia UI w Unity.

Interfejs budujemy w systemie uGUI na płótnie `Canvas` z układem opartym na `RectTransform` albo w nowszym webowym `UI Toolkit`.

- **`Canvas`**: każdy element musi być jego potomkiem
- **Skalowanie i układ**: `Canvas Scaler` dopasowuje UI do rozdzielczości, `RectTransform` pozycjonuje elementy przez kotwice i pivot, układy automatyczne tworzą `Layout Groups`
- **Zdarzenia i kontrolki**: `EventSystem` obsługuje mysz, dotyk oraz nawigację klawiaturą/padem, kontrolki (`Button`, `Slider`, `Toggle`) dziedziczą po `Selectable`. Teksty realizuje TextMeshPro
- **3 systemy UI**: uGUI (GameObjecty), UI Toolkit (UXML + USS + Flexbox + Data Binding - jak HTML + CSS), IMGUI - narzędzia/debug

Przy pauzie zatrzymujemy czas gry `Time.timeScale = 0`, a UI animujemy przez `Time.unscaledDeltaTime`.

Na telefonach uwzględniamy `Screen.safeArea`.

## 19. Omów 12 zasad animacji Walta Disneya.

To 12 zasad, które sprawiają, że ruch wygląda naturalnie i żywo, a nie sztucznie i mechanicznie.

1. **Zgniatanie i rozciąganie**: deformacja przy stałej objętości (piłka spłaszcza się przy uderzeniu – oddaje ciężar i materiał).
2. **Antycypacja**: ruch przygotowawczy przed akcją główną (przysiad przed skokiem, zamach przed ciosem); antycypację akcji gracza się skraca (responsywność / input lag), a u przeciwnika wydłuża jako sygnał do uniku.
3. **Inscenizacja (Staging)**: wyraźne skierowanie uwagi widza (kontrast, światło, czytelna sylwetka, jedna akcja naraz).
4. **Na wprost i poza do pozy**: rysowanie klatka po klatce (spontaniczne, np. ogień/symulacja) vs kluczowe pozy + interpolacja (klatki kluczowe w Unity).
5. **Kontynuacja i nakładanie się ruchów**: luźne części (włosy, peleryna) poruszają się dalej siłą bezwładności; różne elementy nie zatrzymują się jednocześnie.
6. **Spowolnienie i przyspieszenie (Slow in/out)**: łagodny start i hamowanie (easing) zamiast sztywnego ruchu liniowego.
7. **Łuki**: naturalny ruch przebiega po łuku (kończyny wokół stawów, parabola rzutu).
8. **Działanie drugoplanowe**: drobny ruch wspierający główną akcję (machanie rękami przy chodzie).
9. **Czas (Timing)**: liczba klatek na ruch buduje poczucie masy i nastroju (szybko = lekko, wolno = ciężko).
10. **Przesada**: wzmocnienie najważniejszej idei ruchu, by była czytelna na ekranie.
11. **Solidne rysowanie**: poczucie bryły, ciężaru, równowagi i unikanie sztywnej symetrii (twinningu) na rzecz kontrapostu.
12. **Atrakcyjność (Appeal)**: charakter i osobowość w projekcie oraz ruchu (także u złoczyńców).

## 20. Omów podstawy tworzenia animacji w Unity.

Tworzenie animacji w Unity polega na ustawianiu klatek kluczowych wybranych właściwości na osi czasu, a silnik sam interpoluje płynny ruch między nimi.

- **Okno Animation**: po zaznaczeniu obiektu klikamy Create – Unity zapisuje klip `.anim` oraz automatycznie dodaje komponent `Animator` i `Animator Controller`
- **Nagrywanie i klucze**: w trybie nagrywania (czerwony przycisk) każda zmiana w scenie lub Inspektorze tworzy klucz w bieżącej chwili czasu; właściwości można też dodawać ręcznie (Add Property).
- **Interpolacja i próbkowanie w czasie**: Unity liczy wartości pośrednie, a klipy są próbkowane w czasie, więc działają płynnie przy zmiennym FPS.
- **`Animation Event`**: znacznik na osi czasu wywołujący metodę skryptu dokładnie w wybranej klatce (np. dźwięk kroku, moment zadania obrażeń).

## 21. Omów różnice między klipem animacyjnym a Animatorem w Unity.

Klip (`.anim`) to dane (krzywe, wygląd) jednego ruchu, **`Animator Controller`** (`.controller`) to zasób z maszyną stanów i regułami, kiedy i jak płynnie przełączać klipy (warunki, czas mieszania), a komponent **`Animator`** na `GameObject` podpina ten kontroler do konkretnego obiektu.

Przejściami ze skryptu sterują **parametry**: `Float`, `Int`, `Bool` i `Trigger`. Jeden klip może być używany w wielu kontrolerach.

## 22. Omów koncepcję kamery w Unity

Kamera jest abstrakcyjnym punktem widzenia, który definiuje jak scena zostanie wyrenderowana na ekran.

- **4 aspekty kamery**: gdzie (`Transform`), jak rzutuje (`Perspective` lub `Orthographic`), ile widzi (`FOV` / `Size` oraz `Near` / `Far`), dokąd rysuje (cały ekran, `Viewport Rect` np. split-screen albo `Render Texture`)
- **Optymalizacja widoczności**: odrzucanie obiektów poza ostrosłupem widzenia, pomijanie zasłoniętych
- **Wiele kamer i Cinemachine**: kolejność kamer ustala `Priority`, pakiet Cinemachine automatyzuje pracę kamery.

## 23. Omów różnicę między rzutowaniem perspektywicznym a ortograficznym (ortogonalnym).

Rzutowanie perspektywiczne naśladuje ludzkie widzenie – dalsze obiekty są mniejsze. Rzutowanie ortograficzne usuwa efekt głębi – obiekt ma zawsze ten sam rozmiar niezależnie od odległości.

| Cecha | Perspektywiczne | Ortograficzne / ortogonalne |
| --- | --- | --- |
| **Promienie rzutujące** | zbiegają się w jednym punkcie | równoległe i prostopadłe do płaszczyzny rzutu |
| **Obszar widzenia** | ścięty ostrosłup | prostopadłościan |
| **Skala i proste** | dalsze = mniejsze; proste równoległe się zbiegają | stały rozmiar; proste równoległe zostają równoległe |
| **Parametr Unity** | Field of View | Size (połowa wysokości widoku w jedn. świata) |
| **Zastosowania** | gry 3D (FPP, TPP, wyścigi) | gry 2D, izometria, minimapy, UI, widoki techniczne |

## 24. Omów, jakimi elementami gra wyróżnia się na tle innych form rozrywki

W filmie czy książce odbiorca jest bierny – w grze aktywnie działa w ramach reguł, podejmuje decyzje, pokonuje przeszkody i wpływa na niepewny wynik.

- **Interesujące decyzje**: wiele opcji, każda z plusami i minusami, rezultat przewidywalny, ale nie gwarantowany.
- **Dobrowolne przeszkody i reguły**: reguły celowo zabraniają prostszych metod, by umożliwić zabawę.
- **Formalny system, konflikt i niepewność**: zamknięty system angażujący w zorganizowany konflikt i rozwiązujący niepewność przez nierówny wynik.
- **Mechanika**: rozwiązywanie problemów traktowane jako zabawa.

## 25. Omów ScriptableObject.

`ScriptableObject` to obiekt danych zapisywany w projekcie jako osobny plik `.asset` niezależny od sceny, z którego może jednocześnie korzystać wiele obiektów gry.

- **Niezależny zasób** - nie jest komponentem, serializuje się jak `MonoBehaviour`
- **Współdzielenie danych**: np. plik `EnemyType` (HP, prędkość, kolor) może czytać 100 przeciwników – scena trzyma tylko referencję (`guid`), dane są raz w pamięci, a projektant edytuje je w jednym miejscu bez ruszania scen.
- **NIE do zapisu stanu gry**: w gotowym buildzie wszelkie zmiany wprowadzone w `ScriptableObject` giną po zamknięciu aplikacji.

## 26. Omów klasę PlayerPrefs

`PlayerPrefs` to wbudowany prosty magazyn klucz -> wartość, służący do przechowywania drobnych, niekrytycznych danych między uruchomieniami gry.

- **Obsługiwane typy**: tylko `int`, `float` i `string` (inne trzeba konwertować: `bool` jako 0/1)
- **Metody**: `SetInt`/`Float`/`String`, `GetInt`/`Float`/`String` (klucz, domyślna), `HasKey`, `DeleteKey`, `DeleteAll()`, `Save()`
- **Przechowywanie i brak szyfrowania**: w Windows w rejestrze (`HKCU\Software\[Company]\[Product]`), w WebGL w IndexedDB (limit 1 MB), na Android/iOS w SharedPreferences/NSUserDefaults. Dane nie są szyfrowane – gracz łatwo je podejrzy i zmieni.
- **Zastosowanie**: ustawienia (głośność, język, rozdzielczość) i lokalne rekordy – nie pełny zapis gry ani waluta/dane wrażliwe

## 27. Omów modelowanie komponentu Transform (bez wzorów).

`Transform` modeluje położenie, obrót i skalę obiektu w przestrzeni oraz odpowiada za przejście z jego układu lokalnego do układu rodzica i świata.

- **Trzy składowe**: pozycja (przesunięcie/translacja jako `Vector3`), rotacja (orientacja w przestrzeni) i skala (skalowanie wzdłuż trzech osi `Vector3`).
- **Rotacja – kąty Eulera vs kwaternion**: w Inspektorze obrót widać jako czytelne kąty Eulera, ale wewnętrznie Unity zapisuje go jako kwaternion (`Quaternion`). Dzięki temu unika się gimbal locka (zrównania dwóch osi przy obrocie o 90° i utraty stopnia swobody) i uzyskuje płynne obroty.
- **Macierz TRS i hierarchia**: translacja, rotacja i skala składają się w jedną macierz przekształcenia (TRS). Wartości w Inspektorze są lokalne względem rodzica (`localPosition` vs globalne `position`), więc dziecko dziedziczy ruch i obrót rodzica.
- **Tryby w edytorze**: `Pivot` vs `Center` (punkt obrotu: oryginalny zaczep obiektu lub środek geometryczny) oraz `Local` vs `Global` (osie własne obiektu lub globalne osie świata).

## 28. Omów standardowy cykl życia metod w Unity

Unity wywołuje metody skryptu `MonoBehaviour` w stałej, przewidywalnej kolejności: najpierw inicjalizacja, potem powtarzana pętla gry i fizyki, a na końcu sprzątanie.

- **Inicjalizacja**: `Awake()` (raz przy załadowaniu – własna konfiguracja) -> `OnEnable()` (przy każdej aktywacji) -> `Start()` (raz przed pierwszą klatką, po wszystkich `Awake`).
- **Pętla gry**: `FixedUpdate()` (stały krok 50 Hz – fizyka) -> metody kolizji (`OnCollision*`, `OnTrigger*`) -> `Update()` (raz na klatkę – wejście i logika) -> `LateUpdate()` (po wszystkich `Update` – np. podążanie kamery).
- **Zakończenie**: `OnDisable()` (wyrejestrowanie przy wyłączeniu) -> `OnDestroy()` (ostateczne zwolnienie zasobów przy usunięciu).
- **`Update` vs `FixedUpdate`**: `Update` wywołuje się dokładnie 1 raz na klatkę (zależy od FPS), a `FixedUpdate` 0, 1 lub wiele razy w jednej klatce, zależnie od `Fixed Timestep`.

## 29. Omów leniwe wyrzucanie w kontekście Unity

Leniwe wyrzucanie (`yield return`) to mechanizm korutyn – pozwala zatrzymać metodę w połowie wykonania i wznowić ją później, bez zamrażania gry.

- **Dlaczego "leniwe"?**: Metoda zwraca `IEnumerator` i nie liczy wszystkiego od razu – generuje kolejny krok dopiero wtedy, gdy Unity poprosi o następną część po spełnieniu warunku z `yield return`.
- **Uruchamianie i zatrzymanie**: uruchamiamy przez `StartCoroutine(...)`; kończymy przez `StopCoroutine(...)`, `yield break` lub wyłączenie/zniszczenie obiektu.
- **Najczęstsze instrukcje**: `yield return null` (następna klatka), `yield return new WaitForSeconds(1f)` (sekunda czasu gry – zatrzymuje się przy `timeScale = 0`), `WaitForSecondsRealtime(1f)` (działa też w pauzie).
- **Zastosowanie**: opóźnienia, sekwencje zdarzeń, płynne animacje.

## 30. Omów mechanizm kolizji (w tym m.in. kolidery, triggery, odpowiednie metody).

Kolizje opierają się na koliderach, czyli niewidocznych kształtach dla silnika fizyki: zwykły kolider fizycznie blokuje i odbija obiekty, a trigger tylko zgłasza ich przenikanie.

- **Rodzaje koliderów (3D i 2D)**: 3D: `Box`, `Sphere` (najtańszy), `Capsule`, `Mesh Collider` (dla dynamicznego `Rigidbody` musi mieć `Convex = true`); 2D: `Box2D`, `Circle2D`, `Capsule2D`, `Edge2D`, `Polygon2D`.
- **Zwykłe kolizje (odbicie)**: `OnCollisionEnter` / `Stay` / `Exit(Collision c)` (w 2D z dopiskiem `2D`). Parametr `Collision` daje m.in. `gameObject`, `relativeVelocity`, `impulse` i punkty styku. Wymaga dynamicznego (niekinematycznego) `Rigidbody` na co najmniej jednym obiekcie.
- **Triggery (`Is Trigger = true`)**: nie zatrzymują obiektów; wywołują `OnTriggerEnter` / `Stay` / `Exit(Collider other)` (bez punktów styku). Wymagają dowolnego `Rigidbody` (także kinematycznego) na co najmniej jednym obiekcie.
- **Brak zdarzeń**: dwa obiekty statyczne (bez RB) ani kinematyczny + statyczny nie wywołają `OnCollision*`.
- **Physics Material**: tarcie (`Static/Dynamic Friction`), sprężystość (`Bounciness`: 0–1) i tryb łączenia `Combine` (priorytet: `Average` < `Minimum` < `Multiply` < `Maximum`).
- **Tunelowanie**: szybki obiekt (pocisk) w trybie `Discrete` może przeskoczyć cienką ścianę -> używamy `Continuous`, `Continuous Dynamic` lub `Continuous Speculative` (tylko dla małych, szybkich obiektów – koszt CPU).
