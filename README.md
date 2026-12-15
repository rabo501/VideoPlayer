# VideoPlayer 1.9.0 — branch `1.9-GUI`

Windows desktop application (WPF, .NET 8, x64) for reviewing and analyzing video recordings.

## Main features

- Local video playback using mpv.
- Frame navigation, timeline, clip ranges, screenshots and export through FFmpeg.
- Event markers, local case archive (multi-recording cases) and local SQLite history/session storage.
- Local license-plate OCR using Tesseract (single shared `TesseractEngine` per session, raw BGRA pixel pipeline without intermediate disk/PNG files) and parallel multi-frame video plate search (`ffmpeg -> stdout` + `System.Threading.Channels`); the operator verifies and confirms the suggested plate.
- Motion detection with a selectable region of interest (ROI), configurable sensitivity and event duration, saved time ranges and motion-area preview.
- PDF and CSV event/case reports with parallel PDF thumbnail extraction.
- Dahua recorder live view, multi-channel archive playback and DAV-to-MP4 download via `DahuaSessionService`.
- Updated Polish operator interface: separate archive search camera and synchronized playback selection, clearer NVR results, zoomable recording timeline with pointer time details, keyboard focus cues and operation announcements.
- Modular MVVM architecture (`CommunityToolkit.Mvvm` ViewModels + isolated services + `VideoPlayer.Tests` xUnit suite).

## Documentation

- [Current documentation index — 1.9-GUI](Dokumentacja/INDEKS-DOKUMENTACJI-1.9-GUI.md)
- [User and startup manual — 1.9.0](Dokumentacja/VideoPlayer-1.9.0-Dokumentacja.md)
- [1.9.0 release notes](Dokumentacja/VideoPlayer-1.9.0-Informacje-o-wydaniu.md)
- [1.9.0 publication checklist](Dokumentacja/VideoPlayer-1.9.0-Lista-publikacyjna.md)
- [Main window and GUI changes — 1.9](Dokumentacja/Przebudowa-okna-glownego-1.9.md)
- [Dahua archive technical documentation](Dokumentacja/Przebudowa-Archiwum-Dahua.md)
- [Dahua timeline download guide](Dokumentacja/Pobieranie-fragmentu-z-osi-czasu.md)
- [Dahua credentials protection (DPAPI)](Dokumentacja/Ochrona-danych-logowania-Dahua.md)

Documents labelled 1.8.0, 1.7.0 or earlier are historical references, not current operating instructions.

## Build and test requirements

- Windows and Visual Studio (or .NET 8 SDK) with .NET 8 desktop/WPF support.
- x64 target platform.
- mpv and FFmpeg runtime folders in the project directory.
- Local OCR runtime files: Tesseract wrapper, native x64 Tesseract/Leptonica libraries, English trained data and Microsoft Visual C++ Redistributable 2015–2022 (x64).

Build and test commands:

```bat
dotnet test VideoPlayer.slnx -c Release
dotnet build VideoPlayer.csproj -c Release -p:Platform=x64
```

See the deployment manual and publication checklist for the complete runtime layout and pre-release tests.

## Data and privacy

OCR runs locally; the selected frame/crop is processed by the local Tesseract engine. Application history, markers, case links and session data are stored in the local `VideoPlayer.db` file next to the application. Keep a backup of this database when upgrading.

## Version and validation status

Project metadata is set to **1.9.0**. The current source branch is `1.9-GUI`. The version metadata does not by itself mean that a release package has been published. Complete the 1.9 publication checklist, including target-machine and recorder tests, before distribution.
