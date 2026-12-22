# Music Downloader 2.7.3

- **Installer**: `MusicDownloader-Setup-2.7.3.exe` puts the app in its own folder (only for you, no administrator needed), with a Start menu entry and an uninstaller. The single exe is still there; both update themselves.

# Music Downloader 2.7.2

- Back to the previous app icon.

# Music Downloader 2.7.1

- **New app icon**: headphones with a download arrow – in the window, the taskbar and the tray.

# Music Downloader 2.7.0

- **Cleaner look** (same colours): icons on the buttons, the top buttons look like a toolbar, and the
  download options are grouped in one panel.
- **Auto-update** moved to Settings ("Update the app and its tools automatically"). "Check for updates"
  stays on the main window.
- Removed the **Import .txt** button – you can still drag a .txt file onto the links box.
- Fixed: when a download failed, the batch sometimes never finished, so **Retry failed** stayed greyed
  out until you pressed Cancel.

# Music Downloader 2.6.2

- **Check for updates**: when a new Music Downloader version is found, you now only see the
  "update ready" window – no more "all tools are up to date" message on top of it. When there is no
  new version, one message shows both the app's and the tools' versions.

# Music Downloader 2.6.1

- **Songs start faster when you listen before downloading** (especially Spotify songs):
  - the first two songs of a playlist are prepared as soon as the list opens
  - selecting a song also prepares the next one, so playing the list in order starts almost at once
  - the song you press Play on no longer waits behind songs being prepared in the background
  - a Spotify song found by search is saved as that one song, so playing it starts sooner

# Music Downloader 2.6.0

- **Spotify playlists, albums and songs**: paste a Spotify link – the app reads the song list, finds
  each song on YouTube and names and tags it with Spotify's artist and title. Playlists go into a folder
  with the playlist's name. (Spotify shows the first 100 songs of a playlist.)
- **Lyrics**: songs get their lyrics from LRCLIB, time-synced when available, so phones and players
  can show them as the song plays. Optionally also as a `.lrc` file next to the song (Settings).
- **Album info and sharp covers**: album, year, track number and genre from iTunes (or MusicBrainz),
  plus the real album cover in high quality instead of the video's thumbnail. The year is now the year
  the song came out, not the day the video was uploaded.
- **Tag editor**: new **Find album info & lyrics online** button and a lyrics box.
- **Duplicates**: new button that finds songs you have more than once in your music folder (e.g. an
  mp3 and an m4a) and moves the extra copies to the Recycle Bin – the best copy is kept.
- **Light theme**: Settings → Theme: like Windows, Light or Dark.
- **What's new**: after the app updates itself it shows what changed, and the "update ready" message
  lists what's new before you restart. Also in Settings → What's new.
- Fixed: a song typed by name went into a folder named after the search when "Playlist folders" was on.

# Music Downloader 2.5.1

- **Deleted songs can be downloaded again**: "Skip songs downloaded before" no longer skips a song
  whose file you deleted – before each download the app checks the History and forgets songs whose files
  are gone. Songs skipped for this reason now say "Skipped – downloaded before", and right-click → error
  explains how to get them anyway.

# Music Downloader 2.5.0

- **Add links while it downloads**: while downloads are running, the Download button becomes
  **＋ Add to queue** – the new links join the running downloads. "Download now" in Search does the same.
- **Skip songs I already have** (Settings, on by default): a song whose artist and title are already in the
  Save-to folder (any sub folder, any format) is not downloaded again. "(Official Video)", "feat. …" and
  similar are ignored when comparing, but remix / live / acoustic versions count as different songs.
  Search results and the playlist preview grey these songs out ("· in your folder") and untick them.
- **Cut non-music parts** (Settings, on by default): intros, skits and outros of music videos are removed
  using SponsorBlock's "non-music" segments.
- **Split chapters** (new tick box): full albums and mixes that have chapters become one file per track,
  in a folder named after the video, with track numbers, titles and the cover. Lossless, no re-encoding.
- Releases no longer include the old `MusicDownloader-win-x64.zip` (it was only for version 2.0.0, which
  can't update itself any more – download the exe once by hand).

# Music Downloader 2.4.0

- **Songs start faster in Search and Playlist preview**:
  - selecting a song already looks it up in the background (the slow part), so double-click / Play
    starts much sooner; the top search result is prepared right away
  - a song looked up once starts at once the next time (kept 2 hours), and jumping on the progress bar
    no longer repeats the look-up
- **yt-dlp starts faster everywhere** (search, listening, downloads): the app now uses yt-dlp's unpackaged
  Windows build (`tools\yt-dlp\`) instead of the self-extracting yt-dlp.exe, which unpacked itself on
  every start. It is downloaded once at the next start.

# Music Downloader 2.3.1

- Fixed: listening to songs failed with "Can't play this one: https://…googlevideo.com…".
  YouTube refuses its audio addresses to plain players, so yt-dlp now fetches the audio itself and
  pipes it straight into ffplay. Jumping on the progress bar still works.
- Clearer messages when a song can't be played (e.g. "Video unavailable" instead of a long address).

# Music Downloader 2.3.0

- **Listen before you download**: in Search and in Playlist preview, double-click a song (or select it and
  press Play / Enter). A player bar shows what's playing, the time, and a progress bar you can click to
  jump. Uses ffplay (part of ffmpeg); the app downloads the ffmpeg package once more to get it.
- Double-click in Search now plays a song; ticking stays on the box or Space.

# Music Downloader 2.2.0

- **Search shows everything**: the first 50 results appear after ~2 seconds, then all other results
  YouTube has (usually a few hundred) are added in the background. "Stop" ends the loading.
  The "10/20/30/50 results" box is gone.
- Thumbnails in Search and Playlist preview load only for the rows you scroll to, so long lists stay fast.

# Music Downloader 2.1.0

## Release & update
- Two downloads per release: `MusicDownloader-standalone.exe` (.NET included, runs anywhere) and
  `MusicDownloader.exe` (smaller, needs the .NET 10 Desktop Runtime). Each copy updates itself with
  the exe of its own edition.
- Releases are built and tested automatically by GitHub Actions (`.github/workflows/build.yml`);
  a failing test stops the release.
- Automated tests for the core logic (`tests/MusicDownloader.Tests`).

(2.0.1 was never released – its features below are part of 2.1.0.)

## Features (from 2.0.1)

## New
- **Search** button (Ctrl+F): search YouTube inside the app, see thumbnails, channel and length,
  tick songs and add them to the list or download them right away.
- **Playlist preview** (option "Preview playlists"): before a playlist downloads you see all its songs
  and can untick the ones you don't want. Only the ticked songs are downloaded (into the playlist folder).
- **Followed playlists**: follow a playlist, album or channel; new songs are downloaded automatically
  (every 1–24 hours, set in Settings) while the app runs – also when it is hidden in the tray.
  When following you choose whether the songs already in it are downloaded too.
- **History** (Ctrl+H): everything you downloaded – search, play, show in folder, edit tags,
  download again, remove (optionally allowing a song to be downloaded again).
- **Tag editor**: title, artist, album, album artist, year, track, genre and cover
  (change / make square / remove). Right-click a finished song or use History.
- **Clean tags**: "Artist - Song (Official Video)" is tagged as artist "Artist", title "Song";
  "(Official Video)", "(Lyrics)", "[HD]" etc. are removed. "Artist - Title" file names use the clean values.
- **Square cover art** (Settings, on by default): wide YouTube thumbnails are cropped to a square.
- **Trim silence**: removes silence at the start and end of songs – lossless (no re-encoding),
  low memory, works for every format and length.
- **Tray icon**: minimize (or optionally close) to the tray; Windows notifications when downloads
  finish or followed playlists bring new songs.
- **Settings** window.
- **One-file version**: a single Music Downloader.exe with .NET included – nothing to install.

---

# Music Downloader 2.0 – what changed

## New look
- Resizable window (remembers size/position) with a clean, scalable layout; sharp on high-DPI screens.
- Download **queue list**: one row per song with status, progress bar, speed and time left.
- Overall progress bar + "3 of 12 done" counter.
- Full **dark / light theme** that follows Windows (switches live), including a dark title bar.
- Custom-drawn rounded buttons, checkboxes and drop-downs so dark mode has no white boxes,
  white arrows or blue highlights; disabled buttons stay readable.
- Log hidden behind "Show log", coloured (errors red, success green).
- Status bar shows the installed yt-dlp / ffmpeg / Deno versions.

## New features
- **The app updates itself** from GitHub Releases (polemarxos/Music-Downloader): new versions are
  downloaded in the background and installed when you close the app, or right away with "Restart now".
- **Automatic tool updates**: yt-dlp, ffmpeg and Deno are checked at start-up and every 6 hours
  and updated automatically (never while a download is running – it waits until the batch ends).
  Can be turned off with "Auto-update tools"; "Check for updates" does it on demand.
- **Deno** is installed automatically – yt-dlp needs it for full YouTube support since 2025.11.
- Download **2–4 links at the same time** ("At once").
- **Playlists go into their own folder**.
- **Skip songs downloaded before** (download history in %LocalAppData%\MusicDownloader).
- **Retry failed** button + right-click menu: Play file, Show in folder, Copy link, Show error, Retry, Remove.
- File name options: "Title", "Artist - Title", "Number - Title".
- Type a **song name** instead of a link → downloads the first YouTube result.
- Paste / Import .txt buttons, drag & drop of links, .txt and .url files, Ctrl+Enter to start.
- "best" format = keep the original audio without re-encoding.
- Taskbar flashes when a batch finishes in the background.
- **Login from** (browser or cookies.txt): lets yt-dlp use your login – needed for personalized
  SoundCloud mixes (discover/sets/personalized-tracks…), private, age-restricted or members-only videos.
  Errors caused by a missing login now say so and tell you what to do.

## Bugs fixed
- "Arithmetic operation resulted in an overflow" when drawing themed controls (Byte maths in colour blending).
- Crash when a tool download failed (exception thrown inside WebClient's completed event).
- UI controls were read from a background thread during downloads.
- Errors inside the download loop were silently lost (Async Sub); "completed successfully" was shown even when songs failed.
- Cancel killed *every* yt-dlp.exe on the PC and left ffmpeg running – now only our own process tree is stopped.
- Progress counted thumbnails/fragments as songs; overall progress jumped around.
- "Update" button could hang (read output after waiting for exit, never read stderr).
- Everything the app creates is kept in the app's own folder: settings.json, download-archive.txt, error.log,
  update\ and tools\ (yt-dlp, ffmpeg, Deno). If the app folder is read-only (e.g. Program Files) it all goes to
  %LocalAppData%\MusicDownloader instead. Files already in the other location are copied over, not lost or re-downloaded.
- Tool updates are downloaded to a temp file and verified before replacing the old one.
- Quality setting is disabled for lossless formats, cover art for wav (which can't hold it).
- Song files no longer get the upload date as their "modified" date.
- Greek / any non-English titles handled via UTF-8 end to end.
- Unhandled errors show a message and are written to error.log instead of closing the app.
- Removed the unused System.Management package.

## Code structure
- `Core/DownloadService.vb` – runs yt-dlp, turns its output into per-song events (UI-independent).
- `Core/ToolsManager.vb` – install / version-check / update of yt-dlp, ffmpeg, Deno.
- `Core/AppSettings.vb` – JSON settings.
- `Core/Helpers.vb` – formatting and process helpers.
- `UI/Theme.vb`, `UI/Controls.vb`, `UI/ThemedControls.vb` – theme, owner-drawn queue list, slim progress bar.
- `Form1.vb` – only UI logic. The layout is still editable in the Visual Studio designer.
