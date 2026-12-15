# VideoPlayer 1.9.0 — lista kontrolna publikacji

## Wersja i kompilacja

- [ ] `Version`, `InformationalVersion`: `1.9.0`; `AssemblyVersion`, `FileVersion`: `1.9.0.0`.
- [ ] Konfiguracja Release i platforma x64.
- [ ] `dotnet test VideoPlayer.slnx -c Release` zakończony powodzeniem.
- [ ] Czysta kompilacja i uruchomienie na docelowym Windows z wymaganym .NET 8 Desktop Runtime.
- [ ] Wykonano kopię bazy i zweryfikowano aktualizację na jej kopii.

## Zawartość paczki

- [ ] `mpv/mpv.exe` i komplet plików towarzyszących.
- [ ] `ffmpeg/ffmpeg.exe` i wymagane biblioteki FFmpeg.
- [ ] Natywne Dahua SDK x64 w katalogu `lib` zgodnie z konfiguracją projektu.
- [ ] Biblioteki Tesseract/Leptonica x64, `Tesseract.dll`, `tessdata/eng.traineddata` i wymagany Microsoft Visual C++ Redistributable.
- [ ] `scripts/review.lua`, ikona i pliki licencji.
- [ ] Paczka nie zawiera danych testowych, haseł, nagrań prywatnych ani bazy deweloperskiej.

## Testy funkcjonalne i interfejsu

- [ ] MPV: otwarcie, pauza, przewijanie, klatki, prędkość, proporcje obrazu, zrzut, pełny ekran i przywracanie okna.
- [ ] Panel: zmiana szerokości/widoczności, zapamiętanie i przywrócenie ustawień oraz praca na różnych rozdzielczościach/monitorach.
- [ ] Dostępność: nawigacja klawiaturą, widoczny fokus, czytelność stanów wyłączonych, odczyt statusów i postępu przez technologię asystującą.
- [ ] Eksport FFmpeg: pojedynczy zakres, lista zakresów, film bez wycięcia, postęp, anulowanie i integralność oryginału.
- [ ] OCR, wyszukiwanie tablic, detekcja ruchu, zdarzenia, archiwum spraw, raporty CSV/PDF i miniatury.
- [ ] Dahua: logowanie, Live 1/4/9/16, PTZ/zoom/presety, kanały K1–K64, polskie znaki w nazwach.
- [ ] Archiwum NVR: niezależny wybór kamery wyszukiwania, zakres wielogodzinny i przez północ, lista wyników, odtworzenie rekordu i pobranie zakresu.
- [ ] Oś Dahua: kliknięcie/seek, przeciąganie przez sąsiadujące rekordy, odmowa zakresu z przerwą, zoom przyciskami i kółkiem, reset, odczyt hover, pauza/stop/prędkość i anulowanie pobierania.
- [ ] Odtwarzanie synchroniczne: różne układy, częściowy błąd kanału i zachowanie osi czasu.
- [ ] Weryfikację sprzętową zapisano dla konkretnego modelu NVR, firmware i wersji SDK.

## Decyzja o publikacji

- [ ] Załączono instrukcję 1.9.0, informacje o wydaniu i checklistę.
- [ ] Potwierdzono poprawny numer wersji w tytule i oknie informacji.
- [ ] Osoba odpowiedzialna zatwierdziła wyniki testów ręcznych oraz sprzętowych.
