# VideoPlayer 1.9.0 — informacje o wydaniu

**Linia interfejsu:** `1.9-GUI`  
**Metadane projektu:** `1.9.0`  
**Status:** dokumentacja opisuje bieżący kod źródłowy; publikacja binarna wymaga odrębnej walidacji.

## Zmiany interfejsu

- Uporządkowano główne okno, panel narzędzi, pasek transportu, status i obszary kategorii.
- Widok Dahua grupuje status SDK oraz operację, a zakładki Live/PTZ, Archiwum NVR i Urządzenia mają spójniejsze karty i etykiety.
- W Archiwum NVR wybór kamery wyszukiwania jest oddzielony od wyboru kanałów do zsynchronizowanego odtwarzania.
- Wyniki archiwum prezentują kanał, początek, czas trwania i rozmiar. Odtwarzanie zaznaczonego wyniku oraz pobranie zakresu mają osobne, opisowe akcje.
- Oś czasu Dahua oferuje przyciski zoomu i resetu, skalę godzin oraz odczyt czasu/kanału/rekordu pod kursorem. Kliknięcie i przeciągnięcie zachowują dotychczasowe funkcje odtwarzania i eksportu.
- Zwiększono cele kliknięcia i dodano wyraźny fokus klawiatury. Statusy operacji i postępu otrzymały opisy dla technologii asystujących.
- Ustawienia głównego okna, panelu, aktywnej zakładki, prędkości i skali są zapamiętywane w profilu użytkownika.

## Zachowane obszary funkcjonalne

Lokalne odtwarzanie MPV, eksport FFmpeg, OCR, analiza ruchu, znaczniki zdarzeń, archiwum spraw, raporty CSV/PDF, historia SQLite, Dahua Live, archiwum NVR, PTZ, presety i zrzuty pozostają częścią aplikacji. Zmiany widoków zachowują istniejące bindingi i akcje operacyjne.

## Weryfikacja

Ostatnia weryfikacja kodu opisana dla tego stanu: kompilacja Release bez ostrzeżeń i 70/70 testów automatycznych. Testy automatyczne nie zastępują ręcznej kontroli układu WPF, dostępności z czytnikiem ekranu ani prób na docelowym rejestratorze. Nie traktuj niniejszych informacji jako potwierdzenia publikacji lub pełnej walidacji sprzętowej.
