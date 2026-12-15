# VideoPlayer 1.9.0 — gałąź `1.9-GUI`

Aplikacja desktopowa dla systemu Windows (WPF, .NET 8, x64) do przeglądania i analizowania nagrań wideo.

## Najważniejsze funkcje

- Odtwarzanie lokalnych nagrań za pomocą mpv.
- Nawigacja klatka po klatce, oś czasu, zakresy klipów, zrzuty klatek i eksport z użyciem FFmpeg.
- Znaczniki zdarzeń, lokalne archiwum spraw obejmujące wiele nagrań oraz lokalna historia i dane sesji w SQLite.
- Lokalny OCR tablic rejestracyjnych za pomocą Tesseracta (jedna współdzielona instancja `TesseractEngine` na sesję, przetwarzanie surowych pikseli BGRA bez plików pośrednich na dysku ani obrazów PNG) oraz równoległe wyszukiwanie tablic w wielu klatkach nagrania (`ffmpeg -> stdout` i `System.Threading.Channels`). Operator weryfikuje i zatwierdza proponowany numer.
- Wykrywanie ruchu z wybieranym obszarem analizy (ROI), regulowaną czułością i czasem trwania zdarzenia, zapisem zakresów czasu i podglądem obszaru ruchu.
- Raporty zdarzeń i spraw w formatach PDF i CSV oraz równoległe pobieranie miniatur do raportów PDF.
- Podgląd na żywo z rejestratora Dahua, wielokanałowe odtwarzanie archiwum i pobieranie DAV do MP4 przez `DahuaSessionService`.
- Ulepszony polski interfejs operatora: osobny wybór kamery do wyszukiwania archiwum i kanałów do odtwarzania synchronicznego, czytelniejsze wyniki NVR, powiększana oś nagrań z odczytem czasu pod kursorem, widoczny fokus klawiatury i komunikaty operacyjne.
- Modułowa architektura MVVM (`CommunityToolkit.Mvvm`), wyspecjalizowane ViewModele, wydzielone serwisy i zestaw testów xUnit `VideoPlayer.Tests`.

## Dokumentacja

- [Aktualny indeks dokumentacji — 1.9-GUI](Dokumentacja/INDEKS-DOKUMENTACJI-1.9-GUI.md)
- [Instrukcja użytkownika i uruchomienia — 1.9.0](Dokumentacja/VideoPlayer-1.9.0-Dokumentacja.md)
- [Informacje o wydaniu 1.9.0](Dokumentacja/VideoPlayer-1.9.0-Informacje-o-wydaniu.md)
- [Lista kontrolna publikacji 1.9.0](Dokumentacja/VideoPlayer-1.9.0-Lista-publikacyjna.md)
- [Przebudowa głównego okna i GUI — 1.9](Dokumentacja/Przebudowa-okna-glownego-1.9.md)
- [Dokumentacja techniczna archiwum Dahua](Dokumentacja/Przebudowa-Archiwum-Dahua.md)
- [Instrukcja osi czasu i pobierania nagrań Dahua](Dokumentacja/Pobieranie-fragmentu-z-osi-czasu.md)
- [Ochrona danych logowania Dahua (DPAPI)](Dokumentacja/Ochrona-danych-logowania-Dahua.md)

Dokumenty oznaczone wersją 1.8.0, 1.7.0 lub starszą są materiałami historycznymi, a nie aktualną instrukcją obsługi. Znajdują się w katalogu [Dokumentacja/Archiwum](Dokumentacja/Archiwum/).

## Wymagania kompilacji i testowania

- System Windows oraz Visual Studio (lub .NET 8 SDK) z obsługą aplikacji desktopowych WPF.
- Docelowa platforma x64.
- Katalogi uruchomieniowe mpv i FFmpeg w katalogu projektu.
- Pliki lokalnego OCR: biblioteka Tesseract, natywne biblioteki Tesseract/Leptonica x64, angielski plik danych `eng.traineddata` oraz Microsoft Visual C++ Redistributable 2015–2022 (x64).

Polecenia kompilacji i testowania:

```bat
dotnet test VideoPlayer.slnx -c Release
dotnet build VideoPlayer.csproj -c Release -p:Platform=x64
```

Pełny układ plików uruchomieniowych oraz testy przed wydaniem opisują instrukcja uruchomienia i lista kontrolna publikacji.

## Dane i prywatność

OCR działa lokalnie — wybrana klatka lub jej wycinek są przetwarzane przez lokalny silnik Tesseract. Historia aplikacji, znaczniki, powiązania spraw i dane sesji są przechowywane w lokalnym pliku `VideoPlayer.db` obok aplikacji. Przed aktualizacją wykonaj kopię zapasową tej bazy.

## Wersja i stan weryfikacji

Metadane projektu wskazują wersję **1.9.0**, a bieżąca gałąź źródłowa to `1.9-GUI`. Sam numer wersji nie oznacza, że opublikowano paczkę. Przed dystrybucją wykonaj listę kontrolną publikacji 1.9, w tym testy na docelowym komputerze i rejestratorze.
