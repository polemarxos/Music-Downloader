# Music Downloader

A Windows app (VB.NET, .NET 10, WinForms) that downloads music as audio files from YouTube, SoundCloud,
Bandcamp and the other sites [yt-dlp](https://github.com/yt-dlp/yt-dlp) supports.

## Features
- Paste links or plain song names (one per line), drag & drop links or `.txt` files
- **Search** YouTube inside the app (thumbnails, channel, length, all results), **listen before downloading**, and tick the songs you want
- **Playlist preview**: see (and listen to) the songs of a playlist first and untick the ones you don't want
- **Followed playlists / channels**: new songs are downloaded automatically every few hours
- **History** of everything downloaded: search, play, show in folder, edit tags, download again
- **Tag editor** (title, artist, album, year, track, genre, cover) and **clean tags**:
  "Artist - Song (Official Video)" becomes artist *Artist*, title *Song*
- **Square cover art** and **trim silence** at the start/end of songs (lossless)
- **Tray icon** and Windows notifications
- Formats: mp3, m4a, opus, flac, wav, or "best" (original audio, no re-encoding)
- Download queue with progress, speed and time left; download 1–4 links at once
- Playlists go into their own folder, songs downloaded before are skipped
- Cover art and tags (title, artist…) embedded
- Retry failed downloads, right-click a row to play the file / show the error
- Login from your browser or a cookies.txt file (personalized SoundCloud mixes, private or age-restricted videos)
- Dark / light theme that follows Windows
- **Automatic updates** – of the app itself (from this repo's Releases) and of yt-dlp, ffmpeg and Deno

## Install
1. Open [Releases](https://github.com/polemarxos/Music-Downloader/releases/latest) and download **one** file:
   - `MusicDownloader-standalone.exe` – runs on any Windows 10/11 PC (x64), nothing else to install
   - `MusicDownloader.exe` – smaller, needs the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
2. Put it in a folder you can write to (e.g. `D:\Apps\Music Downloader`) and run it.
3. On first start the app downloads yt-dlp, ffmpeg and Deno by itself. It updates itself (and the tools) automatically.

## Build, test & release (GitHub Actions)
`.github/workflows/build.yml` runs on Windows:
- every push to `main`: build + tests
- a tag `v1.2.3`, or **Actions → Build → Run workflow** (create_release ticked): build + tests + release
  with `MusicDownloader.exe` and `MusicDownloader-standalone.exe` (a failing test stops the release)
- a release published on github.com gets the exes attached

New version: raise `<Version>` in `Music Downloader/Music Downloader.vbproj` (patch = fix, minor = feature),
run `dotnet test tests/MusicDownloader.Tests/MusicDownloader.Tests.vbproj`, push, then start the release.
Installed copies find it within 6 hours (or at their next start) and update themselves.

## Build
Open `Music Downloader/Music Downloader.slnx` in Visual Studio 2026 (or run `dotnet build`). Tests: `dotnet test tests/MusicDownloader.Tests/MusicDownloader.Tests.vbproj`. See `CHANGES.md` for the change history.
