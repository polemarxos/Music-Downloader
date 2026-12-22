# Music Downloader

[![Build](https://github.com/polemarxos/Music-Downloader/actions/workflows/build.yml/badge.svg)](https://github.com/polemarxos/Music-Downloader/actions/workflows/build.yml)
[![Latest release](https://img.shields.io/github/v/release/polemarxos/Music-Downloader)](https://github.com/polemarxos/Music-Downloader/releases/latest)

A Windows app that downloads music as audio files from YouTube, SoundCloud, Bandcamp and the many other
sites [yt-dlp](https://github.com/yt-dlp/yt-dlp) supports. Search, listen first, pick what you want, and get
clean, tagged files with cover art – with a dark or light look that follows Windows.

![Main window](docs/screenshots/main-window.png)

## Features

**Find music**
- Paste links or just song names (one per line), drag & drop links or `.txt` files
- **Spotify playlists, albums and songs** – each song is found on YouTube and tagged with Spotify's details
- **Search YouTube inside the app** – thumbnails, channel and length for *all* results
- **Listen before you download** – double-click a song to hear it; click the progress bar to jump
- **Playlist preview** – see (and listen to) the songs of a playlist and untick the ones you don't want
- **Followed playlists / channels** – new songs are downloaded automatically every few hours

![Search with the built-in player](docs/screenshots/search.png)

**Download**
- Formats: mp3, m4a, opus, flac, wav, or "best" (original audio, no re-encoding)
- Download queue with progress, speed and time left; 1–4 links at the same time
- **Add more links while it downloads** – the button becomes *Add to queue*
- Playlists go into their own folder; songs downloaded before are skipped
- **Skips songs you already have** in the Save-to folder (same artist and title, any format) – search and playlist preview grey them out
- **Split by chapters** – a full album or mix becomes one file per track
- Retry failed downloads; right-click a row to play the file, show it in its folder or see the error
- Login from your browser or a cookies.txt file (personalized SoundCloud mixes, private or age-restricted videos)

**Clean files**
- Cover art (cropped to a square) and tags embedded
- **Album info & sharp covers**: album, year, track number and genre from iTunes / MusicBrainz, with the real album cover
- **Lyrics** from LRCLIB, time-synced when available (also as `.lrc` files if you like)
- **Clean tags**: "Artist - Song (Official Video)" becomes artist *Artist*, title *Song*
- **Trim silence** at the start and end of songs – lossless, no re-encoding
- **Cuts the non-music parts** of music videos (intros, skits, outros) using SponsorBlock
- **Tag editor**: title, artist, album, year, track, genre, lyrics and cover – or fill them in online with one click
- **Find duplicates** in your music folder and move the extra copies to the Recycle Bin

**Everyday**
- **History** of everything you downloaded: search, play, edit tags, download again
- Tray icon and Windows notifications when downloads finish
- Dark or light theme (or like Windows)
- **Updates itself** from this repository's Releases and shows what's new, and keeps yt-dlp, ffmpeg and Deno up to date

## Install
1. Open [Releases](https://github.com/polemarxos/Music-Downloader/releases/latest) and download **one** file:
   - `MusicDownloader-Setup-x.y.z.exe` – installer (recommended): own folder, Start menu entry, uninstall from Windows Settings, no administrator needed
   - `MusicDownloader-standalone.exe` – runs on any Windows 10/11 PC (x64), nothing else to install; put it in a folder of its own
   - `MusicDownloader.exe` – much smaller, needs the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
2. Put it in a folder you can write to (e.g. `D:\Apps\Music Downloader`) and run it.
3. On first start the app downloads yt-dlp, ffmpeg and Deno by itself ("Preparing tools…").

## Quick start
1. Paste one or more links (or song names) into the big box – or click **Search…** (Ctrl+F).
2. Choose the format, quality and folder.
3. Press **Download** (Ctrl+Enter). Finished songs can be played straight from the list.

## Where the app keeps its files
Everything the app creates is kept next to the exe: `settings.json`, `history.json`, `followed.json`,
`download-archive.txt` (songs already downloaded), `error.log`, and the `tools` and `update` folders.
If that folder is read-only (e.g. inside Program Files), they go to `%LocalAppData%\MusicDownloader` instead.

## Build, test & release
- Open `Music Downloader/Music Downloader.slnx` in Visual Studio 2026, or run
  `dotnet build "Music Downloader/Music Downloader.vbproj"` (VB.NET, .NET 10, WinForms).
- Tests: `dotnet test tests/MusicDownloader.Tests/MusicDownloader.Tests.vbproj`
- GitHub Actions (`.github/workflows/build.yml`, Windows):
  - every push to `main`: build + tests
  - a tag `v1.2.3`, or **Actions → Build → Run workflow** (create_release ticked): build + tests + release
    with `MusicDownloader.exe`, `MusicDownloader-standalone.exe` and `MusicDownloader-Setup-x.y.z.exe` – a failing test stops the release
  - a release published on github.com gets the exes attached
- New version: raise `<Version>` in `Music Downloader/Music Downloader.vbproj` (patch = fix, minor = feature),
  run the tests, push, then start the release. Installed copies update themselves within a few hours.

See [`CHANGES.md`](Music%20Downloader/CHANGES.md) for the change history.

## Built with
[yt-dlp](https://github.com/yt-dlp/yt-dlp) · [FFmpeg](https://ffmpeg.org) ([gyan.dev](https://www.gyan.dev/ffmpeg/builds/) builds) ·
[Deno](https://deno.com) · [TagLibSharp](https://github.com/mono/taglib-sharp) ·
[LRCLIB](https://lrclib.net) (lyrics) · [iTunes Search](https://performance-partners.apple.com/search-api) and [MusicBrainz](https://musicbrainz.org) / [Cover Art Archive](https://coverartarchive.org) (album info and covers)

Please download only content you have the right to, and respect the terms of the sites you use.
