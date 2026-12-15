# Archiwum Dahua — obsługa osi czasu i pobieranie

Instrukcja dotyczy interfejsu linii `1.9-GUI` (metadane projektu 1.9.0). Eksport korzysta z lokalnego Dahua NetSDK i FFmpeg; test na urządzeniu jest wymagany przed wdrożeniem.

## Wyszukanie materiału

1. W trybie **Rejestrator** otwórz **Archiwum NVR**.
2. Wybierz kamerę w polu **Kamera do wyszukania**. To pole steruje zapytaniem i osią czasu; nie jest zmieniane przez wybór Live ani przez checklistę odtwarzania synchronicznego.
3. Ustaw datę i godzinę początku oraz końca, następnie wybierz **Wyszukaj nagrania**.
4. Sprawdź komunikat operacji, licznik i wyniki. Zaznaczony wiersz wskazuje pojedynczy rekord do odtworzenia lub pobrania.

## Oś czasu

- Zielone pasy przedstawiają wyszukane nagrania dla wybranego kanału i dnia.
- Najedź kursorem, aby odczytać datę, czas, kanał oraz granice rekordu.
- Kliknięcie zielonego odcinka rozpoczyna odtwarzanie od tego czasu. Podczas aktywnego odtwarzania kliknięcie przewija do wskazanej pozycji.
- Przeciągnięcie po zielonych odcinkach zaznacza zakres. Zakres może przejść przez granicę kolejnych plików, jeżeli nagranie jest ciągłe. Przerwa bez pokrycia zostanie odrzucona i wyświetli komunikat.
- Użyj przycisków **− / +** lub kółka myszy, by zmienić powiększenie. **Reset** albo prawy przycisk myszy pokazuje całą dobę.
- **Odtwórz zaznaczony fragment** odtwarza zakres zaznaczenia; bez zaznaczenia rozpoczyna od ustawionego czasu, jeżeli w tym miejscu jest nagranie.
- **Eksportuj zaznaczony fragment** uruchamia pobieranie zakresu. Wybierz miejsce i format w oknie zapisu.

## Odtworzenie lub pobranie wyniku z tabeli

- **Odtwórz zaznaczone** odtwarza wybrany rekord z NVR.
- **Pobierz zaznaczone i otwórz** pobiera wybrany rekord i wczytuje plik lokalnie do głównego odtwarzacza.
- Gdy tabela nie ma zaznaczonego wiersza, **Pobierz zakres i otwórz** korzysta z przedziału daty i czasu w formularzu.
- Odtwarzanie synchroniczne dla wielu kamer konfiguruje się niezależnie w rozwijanej sekcji Archiwum NVR.

## Formaty, postęp i anulowanie

- **DAV** zapisuje kontener pobrany z rejestratora.
- **MP4** powstaje przez konwersję lokalnym FFmpeg. DAV jest plikiem pośrednim i jest usuwany po zakończeniu konwersji.
- Interfejs pokazuje wskaźnik aktywności i komunikat wyszukiwania/pobierania. Dostępny przycisk **Anuluj pobieranie** przerywa bieżącą operację; po anulowaniu lub błędzie niekompletny plik tymczasowy jest sprzątany przez implementację pobierania.
- Postęp może być nieokreślony, gdy SDK nie raportuje wiarygodnego rozmiaru lub liczby bajtów.

## Kontrola przed użyciem operacyjnym

Na docelowym rejestratorze sprawdź kanał i datę, wyszukiwanie przez kilka godzin i przez północ, seek, wybór i eksport zakresu, zakres przez sąsiednie segmenty, odrzucenie przerwy, anulowanie, MP4/DAV oraz odtwarzanie wielokanałowe. Zapisz model NVR, firmware i wynik. Sam opis procedury nie oznacza, że test sprzętowy został wykonany.
