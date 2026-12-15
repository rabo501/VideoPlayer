# Moduł Dahua NetSDK – informacja o aktualnej dokumentacji

Stan dla kodu `1.9-GUI` (metadane projektu 1.9.0). Ten plik jest skrótem; bieżący układ Archiwum NVR i procedurę operatora opisuje [instrukcja osi czasu](Pobieranie-fragmentu-z-osi-czasu.md), a szczegóły SDK — dokument techniczny poniżej.

Ta instrukcja opisywała wcześniejszą wersję modułu. Część opisanych w niej zachowań (w szczególności fikcyjne presety, automatyczne nazwy kanałów i pobieranie zakresu przez niezweryfikowany adres RTSP) nie odpowiada aktualnej implementacji.

**Aktualna dokumentacja wdrożenia, migracji konfiguracji, połączeń i archiwum znajduje się w pliku:**

[Przebudowa-Archiwum-Dahua.md](Przebudowa-Archiwum-Dahua.md)

Najważniejsze aktualne zasady:
- nazwa operatora (`Name`) jest odrębna od adresu sieciowego (`IpAddress`);
- wszystkie połączenia NetSDK korzystają z `ConnectionAddress`, nigdy z nazwy wyświetlanej;
- starsza konfiguracja jest migrowana z kopią oryginału;
- lista archiwum pochodzi z `CLIENT_QueryRecordFile`;
- odtwarzanie zaznaczonego nagrania wykorzystuje `CLIENT_PlayBackByTimeEx`;
- eksport do głównego MPV pobiera plik DAV przez NetSDK i konwertuje go do MP4 przez lokalny FFmpeg;
- nie jest używany niepotwierdzony adres RTSP `/cam/playback` jako fallback.

Przed wdrożeniem wymagane są testy na docelowym rejestratorze Dahua/BCS oraz kompilacja x64 w środowisku Windows z .NET 8 Desktop SDK. Metadane 1.9.0 nie potwierdzają wykonania testów sprzętowych ani publikacji.
