# Indeks dokumentacji VideoPlayer — 1.9-GUI

**Stan:** 15.12.2026  
**Gałąź źródłowa:** `1.9-GUI`  
**Metadane projektu:** `1.9.0`

To jest punkt wejścia do dokumentacji bieżącego interfejsu. Numer metadanych nie oznacza sam w sobie opublikowanego wydania ani zakończonych testów na urządzeniu.

## Dokumenty bieżące

| Dokument | Przeznaczenie |
|---|---|
| [VideoPlayer-1.9.0-Dokumentacja.md](VideoPlayer-1.9.0-Dokumentacja.md) | Instrukcja użytkownika i uruchomienia dla aktualnego układu |
| [VideoPlayer-1.9.0-Informacje-o-wydaniu.md](VideoPlayer-1.9.0-Informacje-o-wydaniu.md) | Podsumowanie zmian interfejsu i statusu weryfikacji |
| [VideoPlayer-1.9.0-Lista-publikacyjna.md](VideoPlayer-1.9.0-Lista-publikacyjna.md) | Testy i wymagania przed publikacją |
| [Przebudowa-okna-glownego-1.9.md](Przebudowa-okna-glownego-1.9.md) | Historia i stan zmian GUI 1.9 |
| [Przebudowa-Archiwum-Dahua.md](Przebudowa-Archiwum-Dahua.md) | Techniczny opis NetSDK, sesji, kanałów, archiwum i PTZ |
| [Pobieranie-fragmentu-z-osi-czasu.md](Pobieranie-fragmentu-z-osi-czasu.md) | Instrukcja osi czasu, wyboru zakresu i eksportu Dahua |
| [Ochrona-danych-logowania-Dahua.md](Ochrona-danych-logowania-Dahua.md) | DPAPI, migracja i ograniczenia danych logowania |
| [Dahua-NetSDK-Instrukcja.md](Dahua-NetSDK-Instrukcja.md) | Skrót do aktualnych zasad integracji Dahua |
| [MVVM-Podsumowanie-Etapow-11-13.md](MVVM-Podsumowanie-Etapow-11-13.md) | Opis granic architektury MVVM i integracji z natywnymi widokami |

## Dokumenty historyczne

Pliki `VideoPlayer-1.8.0-*`, `VideoPlayer-1.7.0-*`, indeksy 1.7/1.8 oraz kroniki rozwoju zachowują informacje właściwe dla tych wersji. Nie są aktualną instrukcją obsługi. Dokumenty `MVVM-Etap-*` i starsze materiały etapowe opisują przebieg prac, a nie zawsze bieżący interfejs.

`Kod-projektu-31b87b1be61441aeb88ce54ad1c3301f.txt` jest migawką tekstową, a nie źródłem do edycji ani normatywnym opisem. Weryfikuj zachowanie w plikach projektu i źródłach C#.

## Zasada rozstrzygania rozbieżności

W sprawach interfejsu pierwszeństwo ma aktualny `MainWindow.xaml` i powiązane pliki `MainWindow.*.cs`. W sprawach wersji/target framework pierwszeństwo ma `VideoPlayer.csproj`. W razie niezgodności historyczny opis nie zastępuje weryfikacji kodu. Instrukcje dotyczące wydania należy traktować jako checklistę, dopóki testy i publikacja nie zostaną jawnie potwierdzone.
