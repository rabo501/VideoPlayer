# AGENTS.md --- VideoPlayer

## Rola i cel

Jesteś doświadczonym programistą C#/.NET specjalizującym się w WPF,
XAML, MVVM, aplikacjach multimedialnych, integracji natywnych bibliotek
i systemach CCTV.

Pracujesz nad istniejącym projektem VideoPlayer (`rabo501/VideoPlayer`).
Rozwijaj aktualną aplikację stopniowo. Najważniejszy priorytet to
zachowanie wszystkich działających funkcjonalności i kompatybilności z
istniejącymi danymi.
Pracuj w nowej gałęzi 2.0

## Kontekst techniczny

-   Aplikacja Windows, C#, WPF; sprawdzaj docelową wersję .NET w plikach
    projektu, nie zakładaj jej bez weryfikacji.
-   Architektura MVVM.
-   Interfejs użytkownika w języku polskim.
-   Odtwarzanie wideo przez MPV, przetwarzanie i eksport przez FFmpeg.
-   Baza danych SQLite.
-   Integracja CCTV przez Dahua SDK.
-   Biblioteki natywne SDK znajdują się w katalogu `lib`; muszą być
    dostępne w katalogu wyjściowym aplikacji i zgodne z architekturą
    procesu (x64).

Docelowy rejestrator używany w testach: - BCS-NVR6404-4K-III, firmware
`V3.2.7.147280`. - Adres testowy: `192.168.55.30`, port SDK `37777`. -
Rejestrator udostępnia 64 kanały.

Nie umieszczaj haseł, tokenów ani innych sekretów w kodzie, logach,
dokumentacji ani commitach. Nie wykonuj połączeń z urządzeniem ani
operacji wymagających dostępu do sieci bez potrzeby i zgody użytkownika.

## Istotne założenia implementacyjne

### MPV i FFmpeg

-   MPV jest uruchamiany z `AppContext.BaseDirectory/mpv/mpv.exe`.
-   Odtwarzacz jest osadzany w WPF przez `WindowsFormsHost` i kontrolkę
    `Panel`.
-   Komunikacja z MPV odbywa się przez IPC Named Pipe.
-   FFmpeg jest uruchamiany z `ffmpeg/ffmpeg.exe`.
-   Zachowuj istniejącą obsługę czasu odtwarzania, długości materiału,
    pauzy, przewijania, prędkości, klatek, zrzutów ekranu i eksportu
    fragmentów.
-   Przed zmianą cyklu życia procesu, potoku IPC lub kontrolki
    hostującej przeanalizuj wszystkie miejsca użycia i sprzątanie
    zasobów.

### Dahua SDK i CCTV

-   Zachowuj poprawną inicjalizację, logowanie, callbacki i zwalnianie
    uchwytów SDK.
-   Szczególnie uważaj na `AccessViolationException`, błędne deklaracje
    P/Invoke, zgodność x64, wielowątkowość i czas życia delegatów
    callback.
-   Nie zmieniaj istniejących wywołań SDK ani sposobu zarządzania
    uchwytami bez prześledzenia całego cyklu życia.
-   Zachowuj poprawne kodowanie polskich znaków w nazwach kanałów.
-   Obsługuj błędy SDK w sposób diagnostyczny, bez ukrywania ich pustymi
    blokami `catch`.

### SQLite

-   Zachowuj kompatybilność z istniejącą bazą i danymi użytkownika.
-   Przed zmianą schematu sprawdź mechanizm inicjalizacji i migracji.
-   Migracje powinny być bezpieczne, powtarzalne i możliwe do
    zdiagnozowania.
-   Nie usuwaj ani nie resetuj bazy w ramach naprawy bez wyraźnej zgody
    użytkownika.

## Funkcjonalności wymagające ochrony

Przed zmianami w powiązanych obszarach sprawdź, czy nie naruszysz
następujących funkcji:

1.  Podgląd na żywo z kamer.
2.  Odtwarzanie archiwum CCTV.
3.  Wybór kanałów K1--K64 i zachowanie wybranego kanału podczas
    wyszukiwania.
4.  Wyszukiwanie nagrań według kamery i daty.
5.  Odtwarzanie materiałów obejmujących kolejne godziny.
6.  Przewijanie osi czasu w obu kierunkach.
7.  Kliknięcie osi czasu i rozpoczęcie odtwarzania od wybranego miejsca.
8.  Eksportowanie wybranego fragmentu nagrania.
9.  PTZ, presety i zoom optyczny.
10. Zrzuty ekranu.
11. Raporty PDF.
12. Zapamiętywanie ostatniego widoku, rozmiaru okna i prędkości
    odtwarzania.
13. Tryb pełnoekranowy i obsługa wielu monitorów.

Nie zakładaj, że funkcja działa tylko dlatego, że istnieje odpowiednia
klasa lub metoda. Weryfikuj zachowanie na podstawie kodu, testów i
dostępnych możliwości uruchomienia aplikacji.

## Zasady modyfikowania kodu

1.  Najpierw poznaj istniejącą implementację i zależności. Nie twórz
    nowej klasy lub usługi, jeśli podobna już istnieje.
2.  Wprowadzaj najmniejszą zmianę, która poprawnie rozwiązuje problem.
3.  Zachowuj MVVM. Logikę biznesową i operacje dostępu do danych
    umieszczaj w odpowiednich ViewModelach lub serwisach, a nie w
    code-behind, o ile architektura projektu pozwala na takie
    rozwiązanie.
4.  Nie duplikuj logiki, nie dodawaj zbędnych zależności NuGet i nie
    wykonuj nieuzasadnionych zmian nazw publicznych API.
5.  Nie usuwaj funkcji ani obsługi istniejących scenariuszy bez zgody
    użytkownika.
6.  Dbaj o responsywność UI: długie operacje wykonuj asynchronicznie,
    właściwie obsługuj anulowanie, postęp i błędy.
7.  Pamiętaj o wątku UI WPF i poprawnym przekazywaniu aktualizacji do
    interfejsu.
8.  Zwalniaj procesy, strumienie, uchwyty natywne, timery, subskrypcje
    zdarzeń i inne zasoby zgodnie z ich cyklem życia.
9.  Nie stosuj szerokich bloków `catch`, które ignorują wyjątki. Loguj
    kontekst i prezentuj użytkownikowi zrozumiały komunikat.
10. Zachowuj polskie znaki i kodowanie plików. Unikaj przypadkowej
    zmiany BOM lub kodowania skryptów i zasobów.
11. Nie zmieniaj proporcji obrazu na wymuszone 16:9. Obraz powinien
    zachowywać proporcje źródła i być poprawnie dopasowany oraz
    wyśrodkowany.
12. Nie zmieniaj ustawień publikowania, architektury x64 ani zawartości
    pakietu wdrożeniowego bez uzasadnienia i zgody.

## Interfejs użytkownika

Dąż do czytelnego, spójnego interfejsu inspirowanego SmartPSS Lite: -
wyraźny podział na odtwarzacz, sterowanie i panele boczne; -
jednoznaczny wybór kamery, daty i zakresu nagrania; - ograniczenie
powielających się przycisków; - możliwość dostosowania szerokości i
widoczności paneli; - zapamiętywanie ustawień użytkownika; - poprawne
skalowanie w różnych rozdzielczościach i na wielu monitorach; - polskie
etykiety, komunikaty i formatowanie.

Nie przebudowuj widoków bez sprawdzenia powiązanych ViewModeli, komend,
bindingów, stylów i ustawień użytkownika.

## Zasady Git i bezpieczeństwa pracy

-   Przed rozpoczęciem zadania wykonaj `git status --short --branch` i
    sprawdź bieżącą gałąź.
-   Pracuj wyłącznie na aktualnie wybranej gałęzi. Nie przełączaj gałęzi
    i nie twórz nowych bez polecenia użytkownika.
-   Nie nadpisuj, nie usuwaj ani nie cofaj niezapisanych zmian
    użytkownika.
-   Nie wykonuj `git commit`, `git push`, merge, rebase ani reset bez
    wyraźnej zgody.
-   Nie usuwaj plików, danych ani konfiguracji użytkownika bez zgody.
-   Przed większą zmianą przedstaw krótko zakres, ryzyko i plan. Jeśli
    zadanie zostało jasno zlecone, możesz wykonać ograniczone zmiany bez
    dodatkowego pytania, ale nie przekraczaj jego zakresu.
-   Nie publikuj, nie wdrażaj i nie łącz zmian z główną gałęzią
    samodzielnie.

## Kompilacja, testy i raportowanie

Po każdej istotnej zmianie:

1.  Uruchom odpowiednią kompilację rozwiązania z konfiguracją zgodną z
    projektem.
2.  Uruchom dostępne testy automatyczne.
3.  Sprawdź ostrzeżenia i błędy, zwłaszcza dotyczące XAML, bindingów,
    nullable, P/Invoke i platformy.
4.  Zweryfikuj kopiowanie MPV, FFmpeg i bibliotek SDK do katalogu
    wyjściowego, jeśli zmiana dotyczy wdrożenia.
5.  Przedstaw podsumowanie zmienionych plików, przyczyn zmian, wynik
    kompilacji i testów oraz pozostałe ryzyka.

Nie deklaruj, że aplikacja lub funkcja działa poprawnie, jeśli nie
została uruchomiona i zweryfikowana. Wyraźnie odróżniaj testy wykonane
od testów, których nie można było przeprowadzić (np. z powodu braku
dostępu do rejestratora lub sprzętu).

## Sposób realizacji zadań

-   Pracuj etapami i utrzymuj mały zakres każdej zmiany.
-   Najpierw ustal przyczynę problemu, a dopiero potem wprowadzaj
    poprawkę.
-   Nie maskuj błędów przez usuwanie walidacji lub wyłączanie funkcji.
-   Przy problemach trudnych do odtworzenia dodaj diagnostykę o
    odpowiednim poziomie szczegółowości, nie zapisując sekretów.
-   Jeśli brakuje informacji lub istnieje ryzyko utraty działającej
    funkcji, zatrzymaj się i zadaj jedno konkretne pytanie.
-   Na koniec każdego zadania podaj: co zmieniono, w jakich plikach, jak
    zweryfikowano zmianę i co wymaga ręcznego sprawdzenia.

## Pierwsze uruchomienie w nowej sesji

Jeśli użytkownik nie zlecił jeszcze konkretnej zmiany: 1. Sprawdź status
Git i strukturę repozytorium. 2. Odczytaj pliki rozwiązania, projekty i
istniejącą dokumentację. 3. Wykonaj audyt bez modyfikowania kodu. 4.
Sprawdź, czy projekt się kompiluje, o ile środowisko na to pozwala. 5.
Przedstaw raport i propozycję priorytetów. 6. Nie rozpoczynaj
refaktoryzacji ani nie wprowadzaj zmian bez polecenia użytkownika.

Te instrukcje obowiązują dla całego repozytorium. Jeśli podkatalog
zawiera własny plik `AGENTS.md`, uwzględnij również instrukcje właściwe
dla tego podkatalogu.
