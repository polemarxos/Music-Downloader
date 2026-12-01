# Music Downloader

A Windows app (VB.NET, .NET 10, WinForms) that downloads music as audio files from YouTube, SoundCloud,
Bandcamp and the other sites [yt-dlp](https://github.com/yt-dlp/yt-dlp) supports.

## Features
- Paste links or plain song names (one per line), drag & drop links or `.txt` files
- **Search** YouTube inside the app (thumbnails, channel, length) and tick the songs you want
- **Playlist preview**: see the songs of a playlist first and untick the ones you don't want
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
1. Download `MusicDownloader-win-x64.zip` from [Releases](https://github.com/polemarxos/Music-Downloader/releases/latest),
   unzip it to a folder you can write to (e.g. `D:\Apps\Music Downloader`) and run `Music Downloader.exe`.
   It is a single file with .NET included – nothing else to install.
2. On first start the app downloads yt-dlp, ffmpeg and Deno by itself.

Everything the app creates is kept next to `Music Downloader.exe`: `settings.json`, `download-archive.txt`
(songs already downloaded), `error.log`, the `tools` folder (yt-dlp, ffmpeg, Deno) and `update` (self-update downloads).
If the app folder is read-only (e.g. inside Program Files), all of it goes to `%LocalAppData%\MusicDownloader` instead.

## Publishing a new version (self-update)
1. Raise `<Version>` in `Music Downloader/Music Downloader.vbproj` (e.g. `2.0.1`) and push.
2. On GitHub open **Actions → Build & Release → Run workflow**.
   It builds the app, zips it as **`MusicDownloader-win-x64.zip`** and creates release **`v2.0.1`**.

Running copies find the new release (at start-up and every 6 hours), download it and install it when the app is closed
(or right away if the user chooses "Restart now").

## Build
Open `Music Downloader/Music Downloader.slnx` in Visual Studio 2026 (or run `dotnet build`). See `CHANGES.md` for the change history.
