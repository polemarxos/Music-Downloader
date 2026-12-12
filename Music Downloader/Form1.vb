Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Threading
Imports Microsoft.Win32

Public Class Form1

    Private _settings As AppSettings
    Private ReadOnly _tools As New ToolsManager()
    Private WithEvents _service As DownloadService
    Private ReadOnly _logBuffer As New List(Of (Text As String, Kind As LogKind))
    Private WithEvents _logTimer As New System.Windows.Forms.Timer With {.Interval = 150}
    Private WithEvents _updateTimer As New System.Windows.Forms.Timer With {.Interval = 6 * 60 * 60 * 1000} ' every 6 h
    Private _palette As ThemePalette = Theme.Light
    Private _toolsBusy As Boolean
    Private _toolsReady As Boolean
    Private _updateCheckPending As Boolean
    Private _closeWhenIdle As Boolean
    Private _rowHeightImages As ImageList
    Private ReadOnly _appUpdater As New AppUpdater()
    Private _stagedUpdate As String = ""        ' downloaded new exe, installed when the app closes
    Private _stagedVersion As String = ""
    Private _restartAfterUpdate As Boolean

    Private _history As HistoryStore
    Private _followed As FollowedStore
    Private WithEvents _followTimer As New System.Windows.Forms.Timer With {.Interval = 5 * 60 * 1000} ' looks every 5 min if a check is due
    Private _followedCheckPending As Boolean
    Private _reallyExit As Boolean
    Private _trayHintShown As Boolean
    Private _runningFollowedCheck As Boolean
    Private _settingsExisted As Boolean

    Private Shared ReadOnly CookieSources As String() = {"None", "Firefox", "Chrome", "Edge", "Brave", "Opera", "Vivaldi", "cookies.txt file…"}
    Private Const CookiesFileChoice As String = "cookies.txt file…"
    Private _lastCookieIndex As Integer = 0
    Private Shared ReadOnly QualityNames As String() = {"Best", "High (192 kbps)", "Medium (128 kbps)", "Low (64 kbps)"}
    Private Const MaxLogLines As Integer = 4000

    ' =====================================================================
    '  Start-up / shutdown
    ' =====================================================================
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _service = New DownloadService()
        _settingsExisted = File.Exists(AppSettings.SettingsFile)
        _settings = AppSettings.Load()
        Theme.Mode = _settings.Theme
        _history = New HistoryStore()
        _followed = New FollowedStore()
        AppUpdater.CleanUp()
        Text = $"Music Downloader {AppUpdater.CurrentVersion}"

        cboFormat.Items.AddRange(DownloadService.Formats)
        cboQuality.Items.AddRange(QualityNames)
        cboTemplate.Items.AddRange(DownloadService.Templates)
        cboCookies.Items.AddRange(CookieSources)

        ' Settings -> UI
        txtOutputDir.Text = If(String.IsNullOrWhiteSpace(_settings.OutputDirectory),
                               Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "MusicDownloader"),
                               _settings.OutputDirectory)
        txtUrls.Text = _settings.LastUrls
        cboFormat.SelectedItem = If(DownloadService.Formats.Contains(_settings.AudioFormat), _settings.AudioFormat, "m4a")
        cboQuality.SelectedIndex = Math.Max(0, Array.IndexOf(DownloadService.Qualities, _settings.AudioQuality))
        cboTemplate.SelectedItem = If(DownloadService.Templates.Contains(_settings.FileNameTemplate), _settings.FileNameTemplate, "Title")
        cboParallel.SelectedIndex = Math.Max(0, Math.Min(3, _settings.ParallelDownloads - 1))
        chkEmbedThumb.Checked = _settings.EmbedThumbnail
        chkAddMetadata.Checked = _settings.AddMetadata
        chkPlaylistFolder.Checked = _settings.PlaylistSubfolder
        chkSkipDownloaded.Checked = _settings.SkipAlreadyDownloaded
        chkAutoUpdate.Checked = _settings.AutoUpdateTools
        chkTrimSilence.Checked = _settings.TrimSilence
        chkSplitChapters.Checked = _settings.SplitChapters
        chkPreviewPlaylists.Checked = _settings.PreviewPlaylists
        Dim ci = Array.IndexOf(CookieSources, _settings.CookiesSource)
        If ci = CookieSources.Length - 1 AndAlso Not File.Exists(_settings.CookiesFile) Then ci = 0
        _lastCookieIndex = Math.Max(0, ci)
        cboCookies.SelectedIndex = _lastCookieIndex
        UpdateCookiesTooltip()

        ' Taller rows in the queue
        _rowHeightImages = New ImageList With {.ImageSize = New Size(1, LogicalToDeviceUnits(30))}
        lvQueue.SmallImageList = _rowHeightImages
        lvQueue.AllowDrop = True

        niTray.Icon = Icon
        niTray.Visible = True

        RestoreWindow()
        SetLogVisible(_settings.ShowLog)
        ApplyTheme()
        AddHandler SystemEvents.UserPreferenceChanged, AddressOf OnUserPreferenceChanged
        UpdateEmptyState()
        UpdateButtons()
        _logTimer.Start()

        Await PrepareToolsAsync(checkOnline:=_settings.AutoUpdateTools, manual:=False)
        _updateTimer.Start()
        _followTimer.Start()
        Await CheckFollowedIfDueAsync()
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        ApplyTheme() ' child handles exist now -> dark scrollbars apply
        lvQueue.FitColumns()
        txtUrls.Focus()
        txtUrls.SelectionStart = txtUrls.TextLength
        BeginInvoke(Sub() ShowWhatsNewIfUpdated())
    End Sub

    ''' <summary>Once after the app updated itself: what changed since the version that ran before.</summary>
    Private Sub ShowWhatsNewIfUpdated()
        Dim last = _settings.LastRunVersion
        Dim show = Changelog.ShouldShowAfterUpdate(last, AppUpdater.CurrentVersion, _settingsExisted)
        _settings.LastRunVersion = AppUpdater.CurrentVersion
        _settings.Save()
        If Not show Then Return
        ' Older versions didn't remember the last version: show just this one
        Dim from = If(last <> "", last, "")
        Dim md = Changelog.Embedded()
        Dim sections = Changelog.Between(md, from, AppUpdater.CurrentVersion)
        If last = "" Then sections = sections.Take(1).ToList()
        If sections.Count = 0 Then Return
        Using dlg As New WhatsNewForm($"Updated to {AppUpdater.CurrentVersion}", "Here's what's new:", sections)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' "Close to tray": the X button only hides the window
        If _settings IsNot Nothing AndAlso _settings.CloseToTray AndAlso Not _reallyExit AndAlso
           e.CloseReason = CloseReason.UserClosing AndAlso Not _closeWhenIdle AndAlso Not _restartAfterUpdate Then
            e.Cancel = True
            HideToTray()
            Return
        End If
        If _service IsNot Nothing AndAlso _service.IsRunning Then
            e.Cancel = True
            If _closeWhenIdle Then Return ' already stopping
            Dim r = MessageBox.Show(Me, "Downloads are still running." & vbCrLf & "Stop them and exit?",
                                    "Music Downloader", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If r = DialogResult.Yes Then
                _closeWhenIdle = True
                SetStatus("Stopping downloads…")
                _service.Cancel()
            Else
                _reallyExit = False
            End If
            Return
        End If
        SaveSettingsFromUi()
        SaveWindow()
        _settings.Save()
        If _stagedUpdate <> "" Then
            Try
                AppUpdater.ScheduleInstall(_stagedUpdate, _restartAfterUpdate)
            Catch ex As Exception
                MessageBox.Show(Me, "Could not install the update: " & ex.Message, "Music Downloader", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        RemoveHandler SystemEvents.UserPreferenceChanged, AddressOf OnUserPreferenceChanged
        _logTimer.Stop()
        _updateTimer.Stop()
        _followTimer.Stop()
        niTray.Visible = False ' no ghost icon in the tray
        niTray.Dispose()
    End Sub

    ' =====================================================================
    '  Tools: install missing + automatic updates
    ' =====================================================================
    Private Async Function PrepareToolsAsync(checkOnline As Boolean, manual As Boolean) As Task
        If _toolsBusy Then Return
        If _service.IsRunning Then
            ' Never replace yt-dlp/ffmpeg while they are in use; do it when the batch ends
            _updateCheckPending = True
            Return
        End If

        _toolsBusy = True
        UpdateButtons()
        Dim progress As New Progress(Of ToolProgress)(AddressOf ShowToolProgress)
        Dim toolsSummary = ""
        Dim toolsFailed = False
        Try
            _tools.MigrateOldTools()
            If AppSettings.UsingFallbackFolder OrElse _tools.UsingFallbackFolder Then
                Log($"The app folder is read-only, so the app's files are kept in {AppSettings.LocalDataFolder}", LogKind.Info)
            End If

            ' 1) Install anything that is missing
            For Each kind In {ToolKind.YtDlp, ToolKind.Ffmpeg, ToolKind.Deno}
                If _tools.IsPresent(kind) Then Continue For
                Dim name = ToolsManager.DisplayName(kind)
                Log($"{name} not found – downloading it…", LogKind.Info)
                Try
                    Await _tools.InstallAsync(kind, progress, CancellationToken.None)
                    Log($"{name} installed.", LogKind.Success)
                Catch ex As Exception
                    Log($"Could not install {name}: {ex.Message}", If(kind = ToolKind.Deno, LogKind.Warning, LogKind.Error))
                End Try
            Next

            ' 2) Check for newer versions and install them
            If checkOnline Then
                SetStatus("Checking for tool updates…")
                Dim infos = Await _tools.CheckAllAsync(True, CancellationToken.None)
                _settings.LastUpdateCheckUtc = DateTime.UtcNow
                Dim updated = 0, failed = 0
                For Each info In infos
                    If info.CheckError <> "" Then
                        Log($"Could not check for {info.Name} updates: {info.CheckError}", LogKind.Warning)
                        failed += 1
                        Continue For
                    End If
                    If Not info.UpdateAvailable Then Continue For
                    Log($"Update available: {info.Name} {info.InstalledVersion} → {info.LatestVersion}", LogKind.Info)
                    Try
                        Await _tools.InstallAsync(info.Kind, progress, CancellationToken.None)
                        Log($"{info.Name} updated to {info.LatestVersion}.", LogKind.Success)
                        updated += 1
                    Catch ex As Exception
                        Log($"{info.Name} update failed: {ex.Message}", LogKind.Error)
                        failed += 1
                    End Try
                Next
                Dim msg = If(updated > 0, $"{updated} tool update(s) installed.",
                          If(failed > 0, "Update check finished with problems (see log).", "All tools are up to date."))
                Log(msg, If(failed > 0, LogKind.Warning, LogKind.Success))
                toolsSummary = msg & vbCrLf & String.Join(vbCrLf, infos.Select(Function(i) $"{i.Name}: {If(i.InstalledVersion = "", "not installed", i.InstalledVersion)}"))
                toolsFailed = failed > 0
            End If

            Await RefreshToolVersionsAsync()
            If checkOnline Then
                ' A new app version shows its own "update ready" window – then no extra message
                Dim appLine = Await CheckAppUpdateAsync(manual)
                If manual AndAlso appLine IsNot Nothing Then
                    MessageBox.Show(Me, appLine & vbCrLf & vbCrLf & toolsSummary, "Check for updates", MessageBoxButtons.OK,
                                    If(toolsFailed, MessageBoxIcon.Warning, MessageBoxIcon.Information))
                End If
            End If
        Catch ex As Exception
            Log("Tool check failed: " & ex.Message, LogKind.Error)
        End Try

        _toolsBusy = False
        _toolsReady = _tools.IsPresent(ToolKind.YtDlp) AndAlso _tools.IsPresent(ToolKind.Ffmpeg)
        If Not _service.IsRunning Then prgOverall.Value = 0
        UpdateButtons()
        SetStatus(If(_toolsReady, "Ready.", "yt-dlp or ffmpeg is missing – check your internet connection and click 'Check for updates'."))
    End Function

    ''' <summary>Self-update: download a newer release from GitHub, install it when the app closes (or restart now).</summary>
    ''' <summary>Returns a line for the "Check for updates" message, or Nothing when a new version was found
    ''' (then the "update ready" window has been shown instead).</summary>
    Private Async Function CheckAppUpdateAsync(manual As Boolean) As Task(Of String)
        If _stagedUpdate <> "" Then Return $"Music Downloader {_stagedVersion} is downloaded – it installs when you close the app."
        Dim tag As String
        Try
            tag = Await _appUpdater.GetLatestTagAsync(CancellationToken.None)
        Catch ex As Exception
            Log("Could not check for a new Music Downloader version: " & ex.Message, LogKind.Detail)
            Return "Could not check for a new Music Downloader version (see log)."
        End Try
        If Not AppUpdater.IsNewer(tag) Then
            If manual Then Log($"Music Downloader {AppUpdater.CurrentVersion} is the latest version.", LogKind.Success)
            Return $"Music Downloader {AppUpdater.CurrentVersion} is the latest version."
        End If
        Dim version = tag.TrimStart("v"c, "V"c)
        If Not AppUpdater.CanWriteAppFolder() Then
            Log($"Music Downloader {version} is available, but the install folder is read-only. Download it from {AppUpdater.ReleasesPage}", LogKind.Warning)
            Return $"Music Downloader {version} is available, but the app's folder is read-only – download it from the Releases page."
        End If

        Log($"New Music Downloader version {version} found – downloading…", LogKind.Info)
        Try
            Dim progress As New Progress(Of ToolProgress)(AddressOf ShowToolProgress)
            _stagedUpdate = Await _appUpdater.DownloadAndStageAsync(tag, progress, CancellationToken.None)
            _stagedVersion = version
        Catch ex As Exception
            Log($"App update download failed: {ex.Message}", LogKind.Warning)
            Return $"Music Downloader {version} is available, but downloading it failed (see log)."
        End Try

        Log($"Music Downloader {version} is ready and will be installed when you close the app.", LogKind.Success)
        SetStatus($"Update {version} ready – it installs when you close the app.")
        If _service.IsRunning Then Return Nothing ' don't interrupt downloads; installs on exit
        Dim restartNow As Boolean
        Dim sections = Changelog.Between(Await Changelog.DownloadAsync(tag, CancellationToken.None), AppUpdater.CurrentVersion, version)
        If sections.Count > 0 Then
            Using dlg As New WhatsNewForm($"Music Downloader {version} is ready",
                                          "Restart now to finish updating – or it installs when you close the app. What's new:",
                                          sections, okText:="Restart now", secondaryText:="Later")
                restartNow = dlg.ShowDialog(Me) = DialogResult.OK
            End Using
        Else
            restartNow = MessageBox.Show(Me, $"Music Downloader {version} has been downloaded." & vbCrLf & vbCrLf &
                                         "Restart now to finish updating?" & vbCrLf & "(No = it installs when you close the app)",
                                         "Update ready", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes
        End If
        If restartNow Then
            _restartAfterUpdate = True
            BeginInvoke(Sub() Close())
        End If
        Return Nothing
    End Function

    Private Sub ShowToolProgress(p As ToolProgress)
        SetStatus(p.Message)
        If Not _service.IsRunning Then prgOverall.Value = Math.Max(0, p.Percent)
    End Sub

    Private Async Function RefreshToolVersionsAsync() As Task
        Dim infos = Await _tools.CheckAllAsync(False, CancellationToken.None)
        lblTools.Text = $"v{AppUpdater.CurrentVersion}  ·  " & String.Join("  ·  ", infos.Select(Function(i) If(i.IsInstalled, $"{i.Name} {i.InstalledVersion}", $"{i.Name} missing")))
        Dim last = If(_settings.LastUpdateCheckUtc = DateTime.MinValue, "never", _settings.LastUpdateCheckUtc.ToLocalTime().ToString("g"))
        lblTools.ToolTipText = $"Tools folder: {_tools.ToolsFolder}{vbCrLf}Last update check: {last}"
    End Function

    Private Async Sub _updateTimer_Tick(sender As Object, e As EventArgs) Handles _updateTimer.Tick
        If _settings.AutoUpdateTools Then Await PrepareToolsAsync(checkOnline:=True, manual:=False)
    End Sub

    Private Async Sub btnUpdateTools_Click(sender As Object, e As EventArgs) Handles btnUpdateTools.Click
        Await PrepareToolsAsync(checkOnline:=True, manual:=True)
    End Sub

    ' =====================================================================
    '  Downloading
    ' =====================================================================
    Private Async Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        If _toolsBusy Then Return
        If _service.IsRunning Then
            Await AddToRunningAsync()
            Return
        End If
        If Not _toolsReady Then
            MessageBox.Show(Me, "yt-dlp and ffmpeg are not installed yet." & vbCrLf & "Click 'Check for updates' to download them.",
                            "Music Downloader", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim urls = ParseUrls(txtUrls.Text)
        If urls.Count = 0 Then
            SetStatus("Paste at least one link or song name first.")
            txtUrls.Focus()
            Return
        End If
        If Not EnsureOutputFolder() Then Return

        Dim requests = Await BuildRequestsAsync(urls)
        If requests Is Nothing OrElse requests.Count = 0 Then
            UpdateButtons()
            Return
        End If

        lvQueue.Items.Clear()
        rtbLog.Clear()
        Await RunBatchAsync(requests)
    End Sub

    ''' <summary>Download button while downloads run: the new links join the running batch.</summary>
    Private Async Function AddToRunningAsync() As Task
        Dim urls = ParseUrls(txtUrls.Text)
        If urls.Count = 0 Then
            SetStatus("Paste a link or song name, then press 'Add to queue'.")
            txtUrls.Focus()
            Return
        End If
        Dim requests = Await BuildRequestsAsync(urls)
        UpdateButtons()
        If requests Is Nothing OrElse requests.Count = 0 Then Return
        If _service.Enqueue(requests) Then
            txtUrls.Clear()
            SetStatus($"Added {requests.Count} link(s) to the running downloads.")
            UpdateEmptyState()
        Else
            SetStatus("The downloads just finished – press Download to start the new links.")
        End If
    End Function

    ' Playlist preview: lets the user untick songs. Returns Nothing when the user cancels everything.
    Private Async Function BuildRequestsAsync(urls As List(Of String)) As Task(Of List(Of DownloadRequest))
        Dim result As New List(Of DownloadRequest)
        Dim preview = chkPreviewPlaylists.Checked
        If Not preview AndAlso Not urls.Any(AddressOf SpotifyReader.IsSpotifyLink) Then
            result.AddRange(urls.Select(Function(u) New DownloadRequest(u)))
            Return result
        End If
        Dim opts = BuildOptions()
        Dim query As New MediaQuery()
        btnDownload.Enabled = False
        Try
            For i = 0 To urls.Count - 1
                Dim url = urls(i)
                Dim isSpotify = SpotifyReader.IsSpotifyLink(url)
                If Not isSpotify AndAlso (Not preview OrElse Not MediaQuery.LooksLikePlaylist(url)) Then
                    result.Add(New DownloadRequest(url))
                    Continue For
                End If
                SetStatus($"Reading {If(isSpotify, "Spotify ", "")}list {url}…")
                Dim list As MediaList = Nothing
                Try
                    list = If(isSpotify, Await SpotifyReader.GetListAsync(url, CancellationToken.None),
                                         Await query.GetListAsync(url, opts, CancellationToken.None))
                Catch ex As Exception
                    Log($"Could not read {url}: {ex.Message}", LogKind.Warning)
                End Try
                If isSpotify Then
                    ' Spotify can't be downloaded: every song becomes a YouTube search
                    If list Is Nothing OrElse list.Entries.Count = 0 Then Continue For
                    If list.Entries.Count >= SpotifyReader.PlaylistLimit Then
                        Log($"Spotify shows only the first {SpotifyReader.PlaylistLimit} songs of a playlist – '{list.Title}' may have more.", LogKind.Warning)
                    End If
                    Dim chosen = list.Entries
                    If preview AndAlso list.Entries.Count > 1 Then
                        Using dlg As New PlaylistPreviewForm(list, url, urls.Count - 1 - i, opts, _tools.FfplayPath)
                            dlg.ShowDialog(Me)
                            Select Case dlg.Choice
                                Case PreviewChoice.DownloadSelected : chosen = dlg.ChosenEntries.ToList()
                                Case PreviewChoice.SkipLink : Continue For
                                Case Else
                                    SetStatus("Cancelled.")
                                    Return Nothing
                            End Select
                        End Using
                    End If
                    Dim folder = If(list.IsPlaylist, list.Title, "")
                    result.AddRange(chosen.Select(Function(e) New DownloadRequest(e.Url) With {.Known = SpotifyReader.ToKnown(e), .Folder = folder}))
                    Log($"Spotify: {chosen.Count} song(s) from '{list.Title}' will be found on YouTube.", LogKind.Info)
                    Continue For
                End If
                If list Is Nothing OrElse Not list.IsPlaylist OrElse list.Entries.Count <= 1 Then
                    result.Add(New DownloadRequest(url))
                    Continue For
                End If
                Using dlg As New PlaylistPreviewForm(list, url, urls.Count - 1 - i, opts, _tools.FfplayPath)
                    dlg.ShowDialog(Me)
                    Select Case dlg.Choice
                        Case PreviewChoice.DownloadSelected
                            result.Add(New DownloadRequest(url, dlg.PlaylistItems))
                        Case PreviewChoice.SkipLink
                            ' leave it out
                        Case Else
                            SetStatus("Cancelled.")
                            Return Nothing
                    End Select
                End Using
            Next
        Finally
            SetStatus("Ready.")
        End Try
        Return result
    End Function

    Private Async Sub btnRetryFailed_Click(sender As Object, e As EventArgs) Handles btnRetryFailed.Click
        Await RetryAsync(AllQueueItems().Where(Function(i) i.Status = ItemStatus.Failed OrElse i.Status = ItemStatus.Cancelled).ToList())
    End Sub

    Private Async Function RetryAsync(items As List(Of QueueItem)) As Task
        If items.Count = 0 OrElse _service.IsRunning OrElse _toolsBusy OrElse Not _toolsReady Then Return
        If Not EnsureOutputFolder() Then Return
        ' Failed song -> retry that song. Cancelled -> rerun the original link (finished songs are skipped).
        Dim urls = items.Select(Function(i) If(i.Status = ItemStatus.Cancelled OrElse i.Url = "", i.SourceUrl, i.Url)).
                         Where(Function(u) u <> "").Distinct().ToList()
        For Each it In items
            Dim lvi = TryCast(it.Tag, ListViewItem)
            If lvi IsNot Nothing Then lvQueue.Items.Remove(lvi)
        Next
        Renumber()
        Await RunBatchAsync(urls.Select(Function(u) New DownloadRequest(u)).ToList())
    End Function

    Private Async Function RunBatchAsync(requests As List(Of DownloadRequest), Optional forceArchive As Boolean = False) As Task(Of BatchSummary)
        SaveSettingsFromUi()
        _settings.Save()
        Dim opts = BuildOptions()   ' read all UI values here, on the UI thread
        If forceArchive Then
            opts.UseArchive = True
        ElseIf opts.UseArchive Then
            ' Files deleted since they were downloaded may be downloaded again
            Dim freed = _history.ForgetDeletedFiles()
            If freed > 0 Then Log($"{freed} song(s) you deleted from disk can be downloaded again.", LogKind.Info)
        End If
        Dim urls = requests.Select(Function(r) r.Url).ToList()

        Dim work = _service.RunAsync(requests, opts)
        UpdateButtons()
        UpdateEmptyState()
        lblOverall.Text = "Starting…"
        SetStatus($"Downloading {urls.Count} link(s)…")

        Dim summary As BatchSummary = Nothing
        Try
            summary = Await work
        Catch ex As Exception
            Log("Unexpected error: " & ex.Message, LogKind.Error)
        End Try

        UpdateButtons()
        If summary IsNot Nothing Then
            Dim parts As New List(Of String) From {$"{summary.Done} downloaded"}
            If summary.Skipped > 0 Then parts.Add($"{summary.Skipped} skipped")
            If summary.Failed > 0 Then parts.Add($"{summary.Failed} failed")
            If summary.Cancelled > 0 Then parts.Add($"{summary.Cancelled} cancelled")
            Dim text = If(summary.WasCancelled, "Stopped – ", "Finished – ") & String.Join(", ", parts)
            lblOverall.Text = text
            If summary.Failed > 0 Then text &= ". Right-click a failed row to see why, or press 'Retry failed'."
            SetStatus(text)
            Log(text, If(summary.Failed > 0, LogKind.Warning, LogKind.Success))
            If Not summary.WasCancelled Then prgOverall.Value = 100
            If Not _runningFollowedCheck Then NotifyDone("Downloads finished", text)
        End If
        FlashIfInactive()

        If _closeWhenIdle Then
            _reallyExit = True
            Close()
            Return summary
        End If
        If _updateCheckPending Then
            _updateCheckPending = False
            Await PrepareToolsAsync(checkOnline:=True, manual:=False)
        End If
        If _followedCheckPending AndAlso Not _runningFollowedCheck Then
            _followedCheckPending = False
            Await CheckFollowedAsync(manual:=False)
        End If
        Return summary
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If Not _service.IsRunning Then Return
        btnCancel.Enabled = False
        SetStatus("Stopping…")
        _service.Cancel()
    End Sub

    Private Function BuildOptions() As DownloadOptions
        Return New DownloadOptions With {
            .OutputDirectory = txtOutputDir.Text.Trim(),
            .AudioFormat = CStr(cboFormat.SelectedItem),
            .AudioQuality = DownloadService.Qualities(Math.Max(0, cboQuality.SelectedIndex)),
            .FileNameTemplate = CStr(cboTemplate.SelectedItem),
            .EmbedThumbnail = chkEmbedThumb.Checked AndAlso chkEmbedThumb.Enabled,
            .AddMetadata = chkAddMetadata.Checked,
            .PlaylistSubfolder = chkPlaylistFolder.Checked,
            .UseArchive = chkSkipDownloaded.Checked,
            .ArchivePath = AppSettings.ArchiveFile,
            .ParallelDownloads = cboParallel.SelectedIndex + 1,
            .YtDlpPath = _tools.YtDlpPath,
            .FfmpegPath = _tools.FfmpegPath,
            .DenoPath = _tools.DenoPath,
            .CookiesBrowser = If(cboCookies.SelectedIndex > 0 AndAlso CStr(cboCookies.SelectedItem) <> CookiesFileChoice, CStr(cboCookies.SelectedItem), ""),
            .CookiesFile = If(CStr(cboCookies.SelectedItem) = CookiesFileChoice, _settings.CookiesFile, ""),
            .TrimSilence = chkTrimSilence.Checked,
            .SquareCover = _settings.SquareCover,
            .SponsorBlock = _settings.SponsorBlock,
            .SplitChapters = chkSplitChapters.Checked,
            .SkipOwned = _settings.SkipOwned,
            .OnlineTags = _settings.OnlineTags,
            .Lyrics = _settings.Lyrics,
            .LrcFile = _settings.LrcFile}
    End Function

    ''' <summary>One entry per line. Lines that aren't links become a YouTube search (first result).</summary>
    Private Shared Function ParseUrls(text As String) As List(Of String)
        Dim result As New List(Of String)
        For Each raw In text.Split({vbCrLf, vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            Dim line = raw.Trim()
            If line = "" OrElse line.StartsWith("#") Then Continue For
            If Not line.Contains("://") AndAlso Not SpotifyReader.IsSpotifyLink(line) AndAlso Not line.StartsWith("ytsearch", StringComparison.OrdinalIgnoreCase) Then
                line = "ytsearch1:" & line
            End If
            If Not result.Contains(line) Then result.Add(line)
        Next
        Return result
    End Function

    Private Function EnsureOutputFolder() As Boolean
        Try
            If String.IsNullOrWhiteSpace(txtOutputDir.Text) Then Throw New ArgumentException("No folder selected.")
            Directory.CreateDirectory(txtOutputDir.Text.Trim())
            Return True
        Catch ex As Exception
            MessageBox.Show(Me, "Can't use this folder:" & vbCrLf & ex.Message, "Music Downloader",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOutputDir.Focus()
            Return False
        End Try
    End Function

    ' =====================================================================
    '  Queue list
    ' =====================================================================
    Private Sub _service_ItemAdded(item As QueueItem) Handles _service.ItemAdded
        Dim lvi As New ListViewItem((lvQueue.Items.Count + 1).ToString())
        For i = 1 To 5
            lvi.SubItems.Add("")
        Next
        lvi.Tag = item
        item.Tag = lvi
        lvQueue.Items.Add(lvi)
        UpdateRow(item)
        UpdateEmptyState()
    End Sub

    Private Sub _service_ItemChanged(item As QueueItem) Handles _service.ItemChanged
        UpdateRow(item)
        ' Keep the active song in view unless the user is selecting things
        If item.Status = ItemStatus.Downloading AndAlso lvQueue.SelectedItems.Count = 0 Then
            Dim lvi = TryCast(item.Tag, ListViewItem)
            If lvi IsNot Nothing AndAlso lvi.ListView IsNot Nothing Then lvi.EnsureVisible()
        End If
    End Sub

    Private Sub _service_OverallProgress(percent As Double, finished As Integer, expected As Integer) Handles _service.OverallProgress
        If Not _service.IsRunning Then Return
        prgOverall.Value = percent
        lblOverall.Text = $"{finished} of {expected} done  ·  {percent:0}%"
    End Sub

    Private Sub UpdateRow(item As QueueItem)
        Dim lvi = TryCast(item.Tag, ListViewItem)
        If lvi Is Nothing OrElse lvi.ListView Is Nothing Then Return
        SetSub(lvi, QueueListView.ColTitle, item.Title)
        SetSub(lvi, QueueListView.ColStatus, item.StatusText)
        SetSub(lvi, QueueListView.ColProgress, $"{item.Percent:0.0}|{item.Status}")
        SetSub(lvi, QueueListView.ColSpeed, item.SpeedText)
        SetSub(lvi, QueueListView.ColEta, item.EtaText)
        lvi.ToolTipText = If(item.ErrorText <> "", item.ErrorText, If(item.FilePath <> "", item.FilePath, item.Url))
    End Sub

    Private Shared Sub SetSub(lvi As ListViewItem, index As Integer, value As String)
        value = If(value, "")
        If lvi.SubItems(index).Text <> value Then lvi.SubItems(index).Text = value
    End Sub

    Private Sub Renumber()
        For i = 0 To lvQueue.Items.Count - 1
            lvQueue.Items(i).Text = (i + 1).ToString()
        Next
        UpdateEmptyState()
        UpdateButtons()
    End Sub

    Private Function AllQueueItems() As List(Of QueueItem)
        Return lvQueue.Items.Cast(Of ListViewItem)().Select(Function(l) TryCast(l.Tag, QueueItem)).Where(Function(q) q IsNot Nothing).ToList()
    End Function

    Private Function SelectedQueueItems() As List(Of QueueItem)
        Return lvQueue.SelectedItems.Cast(Of ListViewItem)().Select(Function(l) TryCast(l.Tag, QueueItem)).Where(Function(q) q IsNot Nothing).ToList()
    End Function

    Private Sub UpdateEmptyState()
        Dim empty = lvQueue.Items.Count = 0
        lblEmpty.Visible = empty
        If empty Then lblEmpty.BringToFront() Else lvQueue.BringToFront()
    End Sub

    Private Sub btnClearList_Click(sender As Object, e As EventArgs) Handles btnClearList.Click
        If _service.IsRunning Then Return
        lvQueue.Items.Clear()
        prgOverall.Value = 0
        lblOverall.Text = "Nothing downloading"
        Renumber()
    End Sub

    Private Sub lvQueue_DoubleClick(sender As Object, e As EventArgs) Handles lvQueue.DoubleClick
        Dim it = SelectedQueueItems().FirstOrDefault()
        If it Is Nothing Then Return
        If it.Status = ItemStatus.Done AndAlso File.Exists(it.FilePath) Then
            ProcessRunner.OpenFile(it.FilePath)
        ElseIf it.Status = ItemStatus.Failed Then
            ShowError(it)
        End If
    End Sub

    Private Sub lvQueue_KeyDown(sender As Object, e As KeyEventArgs) Handles lvQueue.KeyDown
        If e.KeyCode = Keys.Delete Then
            miRemoveItem.PerformClick()
            e.Handled = True
        ElseIf e.Control AndAlso e.KeyCode = Keys.A Then
            For Each lvi As ListViewItem In lvQueue.Items
                lvi.Selected = True
            Next
            e.Handled = True
        ElseIf e.Control AndAlso e.KeyCode = Keys.C Then
            miCopyLink.PerformClick()
            e.Handled = True
        End If
    End Sub

    Private Sub cmsQueue_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmsQueue.Opening
        Dim sel = SelectedQueueItems()
        If sel.Count = 0 Then
            e.Cancel = True
            Return
        End If
        Dim one = If(sel.Count = 1, sel(0), Nothing)
        Dim running = _service.IsRunning
        miOpenFile.Enabled = one IsNot Nothing AndAlso File.Exists(one.FilePath)
        miShowInFolder.Enabled = one IsNot Nothing AndAlso File.Exists(one.FilePath)
        miEditTags.Enabled = one IsNot Nothing AndAlso File.Exists(one.FilePath) AndAlso Not running
        miShowError.Visible = one IsNot Nothing AndAlso one.Status = ItemStatus.Failed
        miCopyLink.Enabled = sel.Any(Function(i) i.Url <> "")
        miRetryItem.Enabled = Not running AndAlso _toolsReady AndAlso
                              sel.Any(Function(i) i.Status = ItemStatus.Failed OrElse i.Status = ItemStatus.Cancelled)
        miRemoveItem.Enabled = Not running
    End Sub

    Private Sub miOpenFile_Click(sender As Object, e As EventArgs) Handles miOpenFile.Click
        Dim it = SelectedQueueItems().FirstOrDefault()
        If it IsNot Nothing Then ProcessRunner.OpenFile(it.FilePath)
    End Sub

    Private Sub miShowInFolder_Click(sender As Object, e As EventArgs) Handles miShowInFolder.Click
        Dim it = SelectedQueueItems().FirstOrDefault()
        If it IsNot Nothing Then ProcessRunner.OpenInExplorer(it.FilePath, selectFile:=True)
    End Sub

    Private Sub miCopyLink_Click(sender As Object, e As EventArgs) Handles miCopyLink.Click
        Dim links = SelectedQueueItems().Select(Function(i) i.Url).Where(Function(u) u <> "").ToList()
        If links.Count > 0 Then
            Try
                Clipboard.SetText(String.Join(vbCrLf, links))
                SetStatus($"Copied {links.Count} link(s).")
            Catch
            End Try
        End If
    End Sub

    Private Sub miShowError_Click(sender As Object, e As EventArgs) Handles miShowError.Click
        Dim it = SelectedQueueItems().FirstOrDefault()
        If it IsNot Nothing Then ShowError(it)
    End Sub

    Private Async Sub miRetryItem_Click(sender As Object, e As EventArgs) Handles miRetryItem.Click
        Await RetryAsync(SelectedQueueItems().Where(Function(i) i.Status = ItemStatus.Failed OrElse i.Status = ItemStatus.Cancelled).ToList())
    End Sub

    Private Sub miRemoveItem_Click(sender As Object, e As EventArgs) Handles miRemoveItem.Click
        If _service.IsRunning Then Return
        For Each lvi In lvQueue.SelectedItems.Cast(Of ListViewItem)().ToList()
            lvQueue.Items.Remove(lvi)
        Next
        Renumber()
    End Sub

    Private Sub ShowError(it As QueueItem)
        Dim msg = If(it.ErrorText <> "", it.ErrorText, "No details available.")
        MessageBox.Show(Me, msg & vbCrLf & vbCrLf & it.Url, it.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' =====================================================================
    '  Links box: paste / import / clear / drag & drop / Ctrl+Enter
    ' =====================================================================
    Private Sub btnPaste_Click(sender As Object, e As EventArgs) Handles btnPaste.Click
        Try
            If Clipboard.ContainsText() Then AppendLinks(Clipboard.GetText())
        Catch
        End Try
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        Using ofd As New OpenFileDialog With {.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*", .Title = "Import links"}
            If ofd.ShowDialog(Me) = DialogResult.OK Then
                Try
                    AppendLinks(File.ReadAllText(ofd.FileName))
                Catch ex As Exception
                    MessageBox.Show(Me, ex.Message, "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If
        End Using
    End Sub

    Private Sub btnClearUrls_Click(sender As Object, e As EventArgs) Handles btnClearUrls.Click
        txtUrls.Clear()
        txtUrls.Focus()
    End Sub

    Private Sub AppendLinks(text As String)
        If String.IsNullOrWhiteSpace(text) Then Return
        Dim clean = String.Join(vbCrLf, text.Split({vbCrLf, vbCr, vbLf}, StringSplitOptions.None).
                                         Select(Function(l) l.Trim()).Where(Function(l) l <> ""))
        If clean = "" Then Return
        If txtUrls.TextLength > 0 AndAlso Not txtUrls.Text.EndsWith(vbLf) Then txtUrls.AppendText(vbCrLf)
        txtUrls.AppendText(clean & vbCrLf)
        txtUrls.Focus()
    End Sub

    Private Sub Links_DragEnter(sender As Object, e As DragEventArgs) Handles Me.DragEnter, txtUrls.DragEnter, lvQueue.DragEnter
        If e.Data IsNot Nothing AndAlso (e.Data.GetDataPresent(DataFormats.FileDrop) OrElse
                                         e.Data.GetDataPresent(DataFormats.UnicodeText) OrElse
                                         e.Data.GetDataPresent(DataFormats.Text)) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub Links_DragDrop(sender As Object, e As DragEventArgs) Handles Me.DragDrop, txtUrls.DragDrop, lvQueue.DragDrop
        Try
            If e.Data.GetDataPresent(DataFormats.FileDrop) Then
                For Each f In DirectCast(e.Data.GetData(DataFormats.FileDrop), String())
                    Select Case Path.GetExtension(f).ToLowerInvariant()
                        Case ".txt"
                            AppendLinks(File.ReadAllText(f))
                        Case ".url" ' Internet shortcut
                            Dim urlLine = File.ReadAllLines(f).FirstOrDefault(Function(l) l.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))
                            If urlLine IsNot Nothing Then AppendLinks(urlLine.Substring(4))
                    End Select
                Next
            Else
                Dim t = TryCast(e.Data.GetData(DataFormats.UnicodeText), String)
                If t Is Nothing Then t = TryCast(e.Data.GetData(DataFormats.Text), String)
                AppendLinks(t)
            End If
        Catch ex As Exception
            SetStatus("Could not read the dropped item: " & ex.Message)
        End Try
    End Sub

    Private Sub Form1_KeyDown_Shortcuts(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.F Then
            e.SuppressKeyPress = True
            btnSearch.PerformClick()
        ElseIf e.Control AndAlso e.KeyCode = Keys.H Then
            e.SuppressKeyPress = True
            btnHistory.PerformClick()
        End If
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If btnDownload.Enabled Then btnDownload.PerformClick()
        End If
    End Sub

    ' =====================================================================
    '  Options / folder
    ' =====================================================================
    Private Sub cboFormat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFormat.SelectedIndexChanged
        UpdateFormatDependentControls()
    End Sub

    Private Sub UpdateFormatDependentControls()
        Dim fmt = CStr(cboFormat.SelectedItem)
        Dim running = _service IsNot Nothing AndAlso _service.IsRunning
        Dim lossless = DownloadService.LosslessFormats.Contains(fmt) OrElse fmt = "best"
        cboQuality.Enabled = Not running AndAlso Not lossless
        tipMain.SetToolTip(cboQuality, If(lossless, "Not used for lossless formats or 'best' (no re-encoding)", "Bitrate of the converted file"))
        chkEmbedThumb.Enabled = Not running AndAlso fmt <> "wav"
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using fbd As New FolderBrowserDialog With {
            .Description = "Choose where to save your music",
            .UseDescriptionForTitle = True,
            .SelectedPath = txtOutputDir.Text}
            If fbd.ShowDialog(Me) = DialogResult.OK Then
                txtOutputDir.Text = fbd.SelectedPath
                SaveSettingsFromUi()
                _settings.Save()
            End If
        End Using
    End Sub

    Private Sub btnOpenFolder_Click(sender As Object, e As EventArgs) Handles btnOpenFolder.Click
        If EnsureOutputFolder() Then ProcessRunner.OpenInExplorer(txtOutputDir.Text.Trim())
    End Sub

    Private Sub cboCookies_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCookies.SelectionChangeCommitted
        Dim choice = CStr(cboCookies.SelectedItem)
        If choice = CookiesFileChoice Then
            Using ofd As New OpenFileDialog With {
                .Title = "Choose a cookies.txt file (Netscape format)",
                .Filter = "Cookies file (*.txt)|*.txt|All files (*.*)|*.*"}
                If ofd.ShowDialog(Me) = DialogResult.OK Then
                    _settings.CookiesFile = ofd.FileName
                Else
                    cboCookies.SelectedIndex = _lastCookieIndex ' cancelled -> keep previous choice
                End If
            End Using
        ElseIf New String() {"Chrome", "Edge", "Brave", "Opera", "Vivaldi"}.Contains(choice) Then
            SetStatus($"Tip: close {choice} completely before downloading. If it still fails, use Firefox or a cookies.txt file.")
        End If
        _lastCookieIndex = cboCookies.SelectedIndex
        UpdateCookiesTooltip()
    End Sub

    Private Sub UpdateCookiesTooltip()
        Dim txt = If(CStr(cboCookies.SelectedItem) = CookiesFileChoice AndAlso _settings IsNot Nothing, _settings.CookiesFile, "")
        tipMain.SetToolTip(lblCookies, txt)
    End Sub

    Private Sub chkAutoUpdate_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoUpdate.CheckedChanged
        If _settings IsNot Nothing Then _settings.AutoUpdateTools = chkAutoUpdate.Checked
    End Sub

    Private Sub UpdateButtons()
        Dim running = _service IsNot Nothing AndAlso _service.IsRunning
        Dim idle = Not running AndAlso Not _toolsBusy
        btnDownload.Enabled = Not _toolsBusy AndAlso Not _runningFollowedCheck
        btnDownload.Text = If(_toolsBusy, "Preparing tools…", If(running, "＋  Add to queue", "⬇  Download"))
        tipMain.SetToolTip(btnDownload, If(running, "Add these links to the downloads that are running now", "Start downloading (Ctrl+Enter)"))
        btnCancel.Enabled = running
        btnClearList.Enabled = Not running AndAlso lvQueue.Items.Count > 0
        btnUpdateTools.Enabled = idle
        btnRetryFailed.Enabled = idle AndAlso _toolsReady AndAlso
            AllQueueItems().Any(Function(i) i.Status = ItemStatus.Failed OrElse i.Status = ItemStatus.Cancelled)
        btnFollowed.Enabled = Not _runningFollowedCheck
        miTrayCheck.Enabled = idle AndAlso _toolsReady
        For Each c As Control In New Control() {chkTrimSilence, chkSplitChapters, chkPreviewPlaylists, cboFormat, cboTemplate, cboParallel, chkAddMetadata, chkPlaylistFolder,
                                                chkSkipDownloaded, txtOutputDir, btnBrowse, cboCookies}
            c.Enabled = Not running
        Next
        UpdateFormatDependentControls()
    End Sub

    ' =====================================================================
    '  Log
    ' =====================================================================
    Private Sub _service_LogMessage(text As String, kind As LogKind) Handles _service.LogMessage
        Log(text, kind)
    End Sub

    Private Sub Log(text As String, kind As LogKind)
        _logBuffer.Add((text, kind))
    End Sub

    Private Sub _logTimer_Tick(sender As Object, e As EventArgs) Handles _logTimer.Tick
        If _logBuffer.Count = 0 Then Return
        Dim batch = _logBuffer.ToList()
        _logBuffer.Clear()
        rtbLog.SuspendLayout()
        For Each entry In batch
            rtbLog.SelectionStart = rtbLog.TextLength
            rtbLog.SelectionLength = 0
            rtbLog.SelectionColor = _palette.SubText
            rtbLog.AppendText(DateTime.Now.ToString("HH:mm:ss") & "  ")
            rtbLog.SelectionColor = LogColor(entry.Kind)
            rtbLog.AppendText(entry.Text & vbLf)
        Next
        If rtbLog.Lines.Length > MaxLogLines Then
            rtbLog.SelectionStart = 0
            rtbLog.SelectionLength = rtbLog.GetFirstCharIndexFromLine(rtbLog.Lines.Length - MaxLogLines + 500)
            rtbLog.ReadOnly = False
            rtbLog.SelectedText = ""
            rtbLog.ReadOnly = True
        End If
        rtbLog.SelectionStart = rtbLog.TextLength
        rtbLog.ScrollToCaret()
        rtbLog.ResumeLayout()
    End Sub

    Private Function LogColor(kind As LogKind) As Color
        Select Case kind
            Case LogKind.Success : Return _palette.Success
            Case LogKind.Warning : Return _palette.Warning
            Case LogKind.Error : Return _palette.Danger
            Case LogKind.Detail : Return _palette.SubText
            Case Else : Return _palette.Text
        End Select
    End Function

    Private Sub lnkToggleLog_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkToggleLog.LinkClicked
        SetLogVisible(Not rtbLog.Visible)
    End Sub

    Private Sub SetLogVisible(visible As Boolean)
        rtbLog.Visible = visible
        tlpRoot.RowStyles(9).Height = If(visible, Font.Height * 11, 0)
        lnkToggleLog.Text = If(visible, "Hide log ▴", "Show log ▾")
        If _settings IsNot Nothing Then _settings.ShowLog = visible
    End Sub

    Private Sub SetStatus(text As String)
        lblStatus.Text = text
    End Sub

    ' =====================================================================
    '  Theme
    ' =====================================================================
    Private Sub ApplyTheme()
        _palette = Theme.Current()
        SuspendLayout()
        Theme.Apply(Me, _palette)
        pnlQueue.BackColor = _palette.Input
        lblEmpty.BackColor = _palette.Input
        rtbLog.BackColor = _palette.Input
        cmsQueue.Renderer = New ThemedRenderer(_palette)
        cmsTray.Renderer = New ThemedRenderer(_palette)
        cmsTray.BackColor = _palette.Surface
        cmsTray.ForeColor = _palette.Text
        cmsQueue.BackColor = _palette.Surface
        cmsQueue.ForeColor = _palette.Text
        Theme.SetTitleBar(Me, _palette.IsDark)
        ResumeLayout()
        Invalidate(True)
    End Sub

    Private Sub OnUserPreferenceChanged(sender As Object, e As UserPreferenceChangedEventArgs)
        If e.Category = UserPreferenceCategory.General AndAlso IsHandleCreated Then
            BeginInvoke(Sub()
                            If Theme.Current().IsDark <> _palette.IsDark Then ApplyTheme()
                        End Sub)
        End If
    End Sub

    ' =====================================================================
    '  Settings & window placement
    ' =====================================================================
    Private Sub SaveSettingsFromUi()
        _settings.OutputDirectory = txtOutputDir.Text.Trim()
        _settings.AudioFormat = If(CStr(cboFormat.SelectedItem), "m4a")
        _settings.AudioQuality = DownloadService.Qualities(Math.Max(0, cboQuality.SelectedIndex))
        _settings.FileNameTemplate = If(CStr(cboTemplate.SelectedItem), "Title")
        _settings.ParallelDownloads = cboParallel.SelectedIndex + 1
        _settings.LastUrls = txtUrls.Text
        _settings.EmbedThumbnail = chkEmbedThumb.Checked
        _settings.AddMetadata = chkAddMetadata.Checked
        _settings.PlaylistSubfolder = chkPlaylistFolder.Checked
        _settings.SkipAlreadyDownloaded = chkSkipDownloaded.Checked
        _settings.AutoUpdateTools = chkAutoUpdate.Checked
        _settings.TrimSilence = chkTrimSilence.Checked
        _settings.SplitChapters = chkSplitChapters.Checked
        _settings.PreviewPlaylists = chkPreviewPlaylists.Checked
        _settings.CookiesSource = If(CStr(cboCookies.SelectedItem), "None")
        _settings.ShowLog = rtbLog.Visible
    End Sub

    Private Sub RestoreWindow()
        If _settings.WindowWidth <= 0 OrElse _settings.WindowHeight <= 0 Then Return
        Dim r As New Rectangle(_settings.WindowX, _settings.WindowY, _settings.WindowWidth, _settings.WindowHeight)
        If Screen.AllScreens.Any(Function(s) s.WorkingArea.IntersectsWith(r)) Then
            StartPosition = FormStartPosition.Manual
            Bounds = r
        End If
        If _settings.WindowMaximized Then WindowState = FormWindowState.Maximized
    End Sub

    Private Sub SaveWindow()
        Dim r = If(WindowState = FormWindowState.Normal, Bounds, RestoreBounds)
        _settings.WindowX = r.X
        _settings.WindowY = r.Y
        _settings.WindowWidth = r.Width
        _settings.WindowHeight = r.Height
        _settings.WindowMaximized = WindowState = FormWindowState.Maximized
    End Sub

    ' =====================================================================
    '  Taskbar flash when a batch ends and the window isn't focused
    ' =====================================================================
    <StructLayout(LayoutKind.Sequential)>
    Private Structure FLASHWINFO
        Public cbSize As UInteger
        Public hwnd As IntPtr
        Public dwFlags As UInteger
        Public uCount As UInteger
        Public dwTimeout As UInteger
    End Structure

    <DllImport("user32.dll")>
    Private Shared Function FlashWindowEx(ByRef pwfi As FLASHWINFO) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    Private Sub FlashIfInactive()
        If Form.ActiveForm Is Me Then Return
        Try
            Dim fi As New FLASHWINFO With {
                .cbSize = CUInt(Marshal.SizeOf(Of FLASHWINFO)()),
                .hwnd = Handle,
                .dwFlags = 3UI Or 12UI, ' FLASHW_ALL | FLASHW_TIMERNOFG
                .uCount = 5}
            FlashWindowEx(fi)
        Catch
        End Try
    End Sub

    ' =====================================================================
    '  History
    ' =====================================================================
    Private Sub _service_ItemCompleted(item As QueueItem) Handles _service.ItemCompleted
        If item.SplitFiles.Count > 0 Then
            ' One entry per track of a split album
            For Each f In item.SplitFiles
                _history.Add(New HistoryEntry With {
                    .Title = Path.GetFileNameWithoutExtension(f), .Artist = item.Artist, .Url = item.Url, .FilePath = f,
                    .VideoId = item.VideoId, .ExtractorKey = item.ExtractorKey, .SourceUrl = item.SourceUrl})
            Next
            Return
        End If
        _history.Add(New HistoryEntry With {
            .Title = item.Title, .Artist = item.Artist, .Url = item.Url, .FilePath = item.FilePath,
            .VideoId = item.VideoId, .ExtractorKey = item.ExtractorKey, .SourceUrl = item.SourceUrl})
    End Sub

    Private Sub btnHistory_Click(sender As Object, e As EventArgs) Handles btnHistory.Click
        Using dlg As New HistoryForm(_history, _tools.FfmpegPath)
            If dlg.ShowDialog(Me) = DialogResult.OK AndAlso dlg.RedownloadUrls.Count > 0 Then
                AppendLinks(String.Join(vbCrLf, dlg.RedownloadUrls))
                SetStatus($"Added {dlg.RedownloadUrls.Count} link(s) – press Download.")
            End If
        End Using
    End Sub

    Private Sub miEditTags_Click(sender As Object, e As EventArgs) Handles miEditTags.Click
        Dim it = SelectedQueueItems().FirstOrDefault()
        If it Is Nothing OrElse Not File.Exists(it.FilePath) Then Return
        Using dlg As New TagEditorForm(it.FilePath, _tools.FfmpegPath)
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim display = If(dlg.SavedArtist <> "", $"{dlg.SavedArtist} - {dlg.SavedTitle}", dlg.SavedTitle)
            If dlg.SavedTitle <> "" Then it.Title = display
            it.Artist = dlg.SavedArtist
            UpdateRow(it)
            Dim h = _history.Entries.FirstOrDefault(Function(x) String.Equals(x.FilePath, it.FilePath, StringComparison.OrdinalIgnoreCase))
            If h IsNot Nothing Then
                If dlg.SavedTitle <> "" Then h.Title = display
                h.Artist = dlg.SavedArtist
                _history.Save()
            End If
        End Using
    End Sub

    ' =====================================================================
    '  Search / Settings
    ' =====================================================================
    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If Not _toolsReady Then
            MessageBox.Show(Me, "yt-dlp is not installed yet – wait a moment or click 'Check for updates'.", "Search",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim urls As List(Of String)
        Dim startNow As Boolean
        Using dlg As New SearchForm(BuildOptions(), _settings, _tools.FfplayPath)
            If dlg.ShowDialog(Me) <> DialogResult.OK OrElse dlg.SelectedUrls.Count = 0 Then Return
            urls = dlg.SelectedUrls.ToList()
            startNow = dlg.DownloadNow
        End Using
        If startNow AndAlso _service.IsRunning AndAlso _service.Enqueue(urls.Select(Function(u) New DownloadRequest(u)).ToList()) Then
            SetStatus($"Added {urls.Count} song(s) to the running downloads.")
        ElseIf startNow AndAlso Not _service.IsRunning AndAlso Not _toolsBusy AndAlso EnsureOutputFolder() Then
            lvQueue.Items.Clear()
            rtbLog.Clear()
            Await RunBatchAsync(urls.Select(Function(u) New DownloadRequest(u)).ToList())
        Else
            AppendLinks(String.Join(vbCrLf, urls))
            SetStatus($"Added {urls.Count} song(s) to the list" & If(_service.IsRunning, " – press 'Add to queue' to download them now.", " – press Download."))
        End If
    End Sub

    Private Sub btnDuplicates_Click(sender As Object, e As EventArgs) Handles btnDuplicates.Click
        Dim folder = txtOutputDir.Text.Trim()
        If folder = "" OrElse Not Directory.Exists(folder) Then
            MessageBox.Show(Me, "The Save-to folder doesn't exist yet.", "Duplicates", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using dlg As New DuplicatesForm(folder)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Using dlg As New SettingsForm(_settings)
            AddHandler dlg.ThemeChanged, Sub() ApplyTheme()
            dlg.ShowDialog(Me)
        End Using
    End Sub

    ' =====================================================================
    '  Followed playlists
    ' =====================================================================
    Private Async Sub btnFollowed_Click(sender As Object, e As EventArgs) Handles btnFollowed.Click
        Dim checkNow As Boolean
        Using dlg As New FollowedForm(_followed, BuildOptions(), _settings.FollowedIntervalHours, _toolsReady)
            dlg.ShowDialog(Me)
            checkNow = dlg.CheckNowRequested
        End Using
        If checkNow Then Await CheckFollowedAsync(manual:=True)
    End Sub

    Private Async Sub _followTimer_Tick(sender As Object, e As EventArgs) Handles _followTimer.Tick
        Await CheckFollowedIfDueAsync()
    End Sub

    Private Async Sub miTrayCheck_Click(sender As Object, e As EventArgs) Handles miTrayCheck.Click
        Await CheckFollowedAsync(manual:=True)
    End Sub

    Private Async Function CheckFollowedIfDueAsync() As Task
        If _followed Is Nothing OrElse Not _followed.Items.Any(Function(f) f.Enabled) Then Return
        Dim interval = TimeSpan.FromHours(Math.Max(1, _settings.FollowedIntervalHours))
        If DateTime.UtcNow - _settings.LastFollowedCheckUtc < interval Then Return
        Await CheckFollowedAsync(manual:=False)
    End Function

    ' Downloads only the new songs of every followed playlist (download history is always used here).
    Private Async Function CheckFollowedAsync(manual As Boolean) As Task
        Dim items = _followed.Items.Where(Function(f) f.Enabled).ToList()
        If items.Count = 0 Then
            If manual Then MessageBox.Show(Me, "You don't follow any playlists yet. Click 'Followed' to add one.", "Followed playlists",
                                           MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If _runningFollowedCheck Then Return
        If _service.IsRunning OrElse _toolsBusy Then
            _followedCheckPending = True
            If manual Then SetStatus("Followed playlists will be checked when the current downloads finish.")
            Return
        End If
        If Not _toolsReady OrElse Not EnsureOutputFolder() Then Return

        _runningFollowedCheck = True
        Dim before = New HashSet(Of QueueItem)(AllQueueItems())
        Log($"Checking {items.Count} followed playlist(s) for new songs…", LogKind.Info)
        Try
            Await RunBatchAsync(items.Select(Function(f) New DownloadRequest(f.Url)).ToList(), forceArchive:=True)
        Finally
            _runningFollowedCheck = False
        End Try

        Dim fresh = AllQueueItems().Where(Function(q) Not before.Contains(q) AndAlso q.Status = ItemStatus.Done).ToList()
        Dim lines As New List(Of String)
        For Each f In items
            Dim n = fresh.Where(Function(q) q.SourceUrl = f.Url).Count()
            f.LastNewCount = n
            f.TotalDownloaded += n
            f.LastCheckedUtc = DateTime.UtcNow
            If n > 0 Then lines.Add($"{f.Title}: {n}")
        Next
        _followed.Save()
        _settings.LastFollowedCheckUtc = DateTime.UtcNow
        _settings.Save()
        UpdateButtons()

        If fresh.Count > 0 Then
            NotifyDone("New songs downloaded", $"{fresh.Count} new song(s)" & vbCrLf & String.Join(vbCrLf, lines.Take(4)), force:=True)
        Else
            SetStatus("No new songs in your followed playlists.")
        End If
    End Function

    ' =====================================================================
    '  Tray icon & notifications
    ' =====================================================================
    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If WindowState = FormWindowState.Minimized AndAlso _settings IsNot Nothing AndAlso _settings.MinimizeToTray Then HideToTray()
    End Sub

    Private Sub HideToTray()
        Hide()
        If Not _trayHintShown Then
            _trayHintShown = True
            niTray.ShowBalloonTip(3000, "Music Downloader", "Still running here. Click the icon to open it again.", ToolTipIcon.Info)
        End If
    End Sub

    Private Sub RestoreFromTray()
        Show()
        If WindowState = FormWindowState.Minimized Then WindowState = FormWindowState.Normal
        Activate()
        BringToFront()
    End Sub

    Private Sub niTray_MouseClick(sender As Object, e As MouseEventArgs) Handles niTray.MouseClick
        If e.Button = MouseButtons.Left Then RestoreFromTray()
    End Sub

    Private Sub niTray_BalloonTipClicked(sender As Object, e As EventArgs) Handles niTray.BalloonTipClicked
        RestoreFromTray()
    End Sub

    Private Sub miTrayShow_Click(sender As Object, e As EventArgs) Handles miTrayShow.Click
        RestoreFromTray()
    End Sub

    Private Sub miTrayExit_Click(sender As Object, e As EventArgs) Handles miTrayExit.Click
        _reallyExit = True
        If _service.IsRunning Then RestoreFromTray() ' so the "stop downloads?" question is visible
        Close()
    End Sub

    ' Windows notification when the window isn't in front (or always when force = True).
    Private Sub NotifyDone(title As String, text As String, Optional force As Boolean = False)
        If _settings Is Nothing OrElse Not _settings.Notifications Then Return
        If Not force AndAlso Visible AndAlso Form.ActiveForm Is Me Then Return
        Try
            niTray.ShowBalloonTip(5000, title, text, ToolTipIcon.Info)
        Catch
        End Try
    End Sub
End Class
