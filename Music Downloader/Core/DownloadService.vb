Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading

Public Enum ItemStatus
    Waiting
    Preparing
    Downloading
    Converting
    Done
    Skipped
    Failed
    Cancelled
End Enum

Public Enum LogKind
    Info
    Success
    Warning
    [Error]
    Detail
End Enum

''' <summary>One row in the queue (one song).</summary>
Public Class QueueItem
    Public Property Title As String = ""
    Public Property Url As String = ""
    Public Property SourceUrl As String = ""
    Public Property VideoId As String = ""
    Public Property PlaylistTitle As String = ""
    Public Property Status As ItemStatus = ItemStatus.Waiting
    Public Property Detail As String = ""
    Public Property Percent As Double
    Public Property SpeedText As String = ""
    Public Property EtaText As String = ""
    Public Property FilePath As String = ""
    ' Tracks made from the chapters of a long video (empty when not split)
    Public Property SplitFiles As New List(Of String)
    Public Property ErrorText As String = ""
    Public Property Artist As String = ""
    Public Property ExtractorKey As String = ""
    Public Property Tag As Object          ' used by the UI (ListViewItem)
    Friend Property LastUiTick As Long

    Public ReadOnly Property IsFinished As Boolean
        Get
            Return Status = ItemStatus.Done OrElse Status = ItemStatus.Skipped OrElse
                   Status = ItemStatus.Failed OrElse Status = ItemStatus.Cancelled
        End Get
    End Property

    Public ReadOnly Property StatusText As String
        Get
            Dim baseText As String
            Select Case Status
                Case ItemStatus.Preparing : baseText = "Getting info…"
                Case ItemStatus.Converting : baseText = "Converting…"
                Case Else : baseText = Status.ToString()
            End Select
            Return If(String.IsNullOrEmpty(Detail), baseText, Detail)
        End Get
    End Property
End Class

Public Class DownloadOptions
    Public Property OutputDirectory As String
    Public Property AudioFormat As String = "m4a"
    Public Property AudioQuality As String = "Best"
    Public Property FileNameTemplate As String = "Title"
    Public Property EmbedThumbnail As Boolean = True
    Public Property AddMetadata As Boolean = True
    Public Property PlaylistSubfolder As Boolean = True
    Public Property UseArchive As Boolean = True
    Public Property ArchivePath As String
    Public Property ParallelDownloads As Integer = 2
    Public Property YtDlpPath As String
    Public Property FfmpegPath As String
    Public Property DenoPath As String
    ''' <summary>Browser to read login cookies from (firefox, chrome, edge…), or empty.</summary>
    Public Property CookiesBrowser As String = ""
    ''' <summary>Netscape cookies.txt file, or empty. Wins over CookiesBrowser.</summary>
    Public Property CookiesFile As String = ""
    ''' <summary>Remove silence at the start/end of each song (lossless, done after download).</summary>
    Public Property TrimSilence As Boolean
    ''' <summary>Crop the embedded cover to a square.</summary>
    Public Property SquareCover As Boolean = True
    ' Remove the non-music parts of music videos (SponsorBlock community data, category music_offtopic)
    Public Property SponsorBlock As Boolean = True
    ' Cut videos with chapters (albums, DJ mixes) into one file per chapter
    Public Property SplitChapters As Boolean
    ' Don't keep a song when the music folder already has it (by artist and title)
    Public Property SkipOwned As Boolean
    ' Songs in the music folder; built at the start of a batch when SkipOwned is on
    Public Property Library As LibraryIndex
    ' Album, year, track number, genre and a sharp cover from iTunes / MusicBrainz
    Public Property OnlineTags As Boolean = True
    ' Lyrics from LRCLIB, stored in the song
    Public Property Lyrics As Boolean = True
    ' Also save time-synced lyrics as a .lrc file next to the song
    Public Property LrcFile As Boolean
End Class

''' <summary>One link to download. PlaylistItems = yt-dlp --playlist-items value ("1,3,5"), empty = everything.</summary>
Public Class DownloadRequest
    Public Property Url As String
    Public Property PlaylistItems As String = ""
    ''' <summary>Song details known in advance (Spotify): used for the file name and the tags.</summary>
    Public Property Known As KnownSong
    ''' <summary>Sub folder for this song when "Playlist folders" is on (e.g. the Spotify playlist name).</summary>
    Public Property Folder As String = ""
    Public Sub New(url As String, Optional playlistItems As String = "")
        Me.Url = url
        Me.PlaylistItems = If(playlistItems, "")
    End Sub
End Class

''' <summary>A song whose details come from somewhere else than the download (Spotify).</summary>
Public Class KnownSong
    Public Property Artist As String = ""
    Public Property Title As String = ""
    Public Property Album As String = ""
    Public Property Track As Integer
    Public Property DurationS As Double
End Class

Public Class BatchSummary
    Public Property Done As Integer
    Public Property Skipped As Integer
    Public Property Failed As Integer
    Public Property Cancelled As Integer
    Public Property WasCancelled As Boolean
End Class

''' <summary>
''' Runs yt-dlp for a list of URLs (several at once if wanted) and turns its output into
''' clean per-song events. All events are raised on the UI thread.
''' </summary>
Public Class DownloadService

    Public Event ItemAdded(item As QueueItem)
    Public Event ItemChanged(item As QueueItem)
    Public Event LogMessage(text As String, kind As LogKind)
    Public Event OverallProgress(percent As Double, finished As Integer, expected As Integer)
    ''' <summary>A song was saved (after post-processing). Raised on the UI thread.</summary>
    Public Event ItemCompleted(item As QueueItem)

    Public Shared ReadOnly Formats As String() = {"mp3", "m4a", "opus", "flac", "wav", "best"}
    Public Shared ReadOnly LosslessFormats As String() = {"flac", "wav"}
    Public Shared ReadOnly Qualities As String() = {"Best", "High", "Medium", "Low"}
    Public Shared ReadOnly Templates As String() = {"Title", "Artist - Title", "Number - Title"}

    Private Shared ReadOnly ArchiveRx As New Regex("^\[download\] (.+?): (?:(.*) )?has already been recorded in the archive", RegexOptions.Compiled)
    Private Shared ReadOnly ErrorWithIdRx As New Regex("^ERROR: \[([^\]]+)\] ([A-Za-z0-9_\-]+): (.*)$", RegexOptions.Compiled)

    Private ReadOnly _ui As SynchronizationContext
    Private ReadOnly _sync As New Object()
    Private ReadOnly _jobs As New List(Of Job)
    Private _cts As CancellationTokenSource
    ' The running batch (so links can be added while it runs)
    Private _gate As SemaphoreSlim
    Private _batchOptions As DownloadOptions
    Private ReadOnly _work As New List(Of Task)

    Private Class Job
        Public SourceUrl As String
        Public PlaylistItems As String = ""
        Public Known As KnownSong
        Public Folder As String = ""
        Public ReadOnly PostTasks As New List(Of Task)
        Public Placeholder As QueueItem
        Public PlaceholderUsed As Boolean
        Public ReadOnly Items As New List(Of QueueItem)
        Public ReadOnly ById As New Dictionary(Of String, QueueItem)
        Public Current As QueueItem
        Public Expected As Integer = 1
        Public LastError As String = ""
    End Class

    ''' <summary>Create on the UI thread.</summary>
    Public Sub New()
        _ui = If(SynchronizationContext.Current, New SynchronizationContext())
    End Sub

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _cts IsNot Nothing
        End Get
    End Property

    Public Sub Cancel()
        Try
            _cts?.Cancel()
        Catch ex As ObjectDisposedException
        End Try
    End Sub

    ' =====================================================================
    '  Batch
    ' =====================================================================
    ''' <summary>Call from the UI thread.</summary>
    Public Function RunAsync(urls As IList(Of String), opts As DownloadOptions) As Task(Of BatchSummary)
        Return RunAsync(urls.Select(Function(u) New DownloadRequest(u)).ToList(), opts)
    End Function

    ''' <summary>Call from the UI thread.</summary>
    Public Async Function RunAsync(requests As IList(Of DownloadRequest), opts As DownloadOptions) As Task(Of BatchSummary)
        If IsRunning Then Throw New InvalidOperationException("A download is already running.")
        _cts = New CancellationTokenSource()
        Dim ct = _cts.Token
        Try
            Try
                Directory.CreateDirectory(opts.OutputDirectory)
            Catch
            End Try
            If opts.SkipOwned AndAlso opts.Library Is Nothing Then
                PostLog("Reading the songs in your music folder…", LogKind.Detail)
                opts.Library = Await Task.Run(Function() LibraryIndex.Build(opts.OutputDirectory))
            End If

            SyncLock _sync
                _jobs.Clear()
                _work.Clear()
            End SyncLock
            _batchOptions = opts
            _gate = New SemaphoreSlim(Math.Max(1, Math.Min(4, opts.ParallelDownloads)))
            AddJobs(requests)

            ' Wait for everything – including links added while the batch runs (Enqueue)
            Do
                Dim snapshot As Task()
                SyncLock _sync
                    snapshot = _work.ToArray()
                End SyncLock
                Await Task.WhenAll(snapshot)
                Dim more As Boolean
                SyncLock _sync
                    more = _work.Count > snapshot.Length
                End SyncLock
                If Not more Then Exit Do
            Loop
            _gate.Dispose()
            _gate = Nothing

            ' Anything still open is cancelled (or failed if we weren't cancelled)
            Dim summary As New BatchSummary With {.WasCancelled = ct.IsCancellationRequested}
            Dim allItems As List(Of QueueItem)
            SyncLock _sync
                For Each j In _jobs
                    For Each it In j.Items
                        If Not it.IsFinished Then
                            it.Status = If(summary.WasCancelled, ItemStatus.Cancelled, ItemStatus.Failed)
                            it.Detail = If(summary.WasCancelled, "Cancelled", "Failed")
                            it.SpeedText = "" : it.EtaText = ""
                        End If
                    Next
                Next
                allItems = _jobs.SelectMany(Function(j) j.Items).ToList()
            End SyncLock
            For Each it In allItems
                RaiseEvent ItemChanged(it)
                Select Case it.Status
                    Case ItemStatus.Done : summary.Done += 1
                    Case ItemStatus.Skipped : summary.Skipped += 1
                    Case ItemStatus.Failed : summary.Failed += 1
                    Case ItemStatus.Cancelled : summary.Cancelled += 1
                End Select
            Next
            ReportOverall()
            Return summary
        Finally
            _cts.Dispose()
            _cts = Nothing
        End Try
    End Function

    ''' <summary>
    ''' Adds links to the batch that is running (same settings as the batch). Call from the UI thread.
    ''' Returns False when nothing is running – start a new batch with RunAsync then.
    ''' </summary>
    Public Function Enqueue(requests As IList(Of DownloadRequest)) As Boolean
        If Not IsRunning OrElse _gate Is Nothing OrElse requests.Count = 0 Then Return False
        AddJobs(requests)
        PostLog($"Added {requests.Count} link(s) to the running downloads.", LogKind.Info)
        Return True
    End Function

    ''' <summary>Creates the rows and starts the jobs (they wait for a free slot). UI thread.</summary>
    Private Sub AddJobs(requests As IList(Of DownloadRequest))
        Dim ct = _cts.Token
        Dim opts = _batchOptions
        Dim gate = _gate
        Dim fresh As New List(Of Job)
        SyncLock _sync
            For Each r In requests
                Dim u = r.Url
                Dim shown = If(r.Known IsNot Nothing AndAlso r.Known.Title <> "",
                               If(r.Known.Artist <> "", r.Known.Artist & " - ", "") & r.Known.Title, u)
                Dim ph As New QueueItem With {.Title = shown, .Url = u, .SourceUrl = u}
                Dim j As New Job With {.SourceUrl = u, .Placeholder = ph, .PlaylistItems = r.PlaylistItems, .Known = r.Known, .Folder = If(r.Folder, "")}
                j.Items.Add(ph)
                _jobs.Add(j)
                fresh.Add(j)
            Next
        End SyncLock
        For Each j In fresh
            RaiseEvent ItemAdded(j.Placeholder)
        Next
        For Each j In fresh
            Dim job = j
            Dim t = Task.Run(Async Function()
                                 Try
                                     Await gate.WaitAsync(ct)
                                 Catch ex As OperationCanceledException
                                     Return
                                 End Try
                                 Try
                                     Await RunJobAsync(job, opts, ct)
                                 Catch ex As Exception
                                     FailJob(job, ex.Message)
                                 Finally
                                     gate.Release()
                                 End Try
                             End Function)
            SyncLock _sync
                _work.Add(t)
            End SyncLock
        Next
        ReportOverall()
    End Sub

    ' =====================================================================
    '  One URL = one yt-dlp process
    ' =====================================================================
    Private Async Function RunJobAsync(j As Job, o As DownloadOptions, ct As CancellationToken) As Task
        If ct.IsCancellationRequested Then Return

        SyncLock _sync
            j.Placeholder.Status = ItemStatus.Preparing
        End SyncLock
        PostChanged(j.Placeholder)

        Dim psi = BuildStartInfo(j, o)
        PostLog($"Starting: {j.SourceUrl}", LogKind.Info)
        PostLog("yt-dlp " & String.Join(" ", psi.ArgumentList.Select(AddressOf QuoteArg)), LogKind.Detail)

        Dim exitCode As Integer = -1
        Using p As New Process With {.StartInfo = psi}
            AddHandler p.OutputDataReceived, Sub(s, e) If e.Data IsNot Nothing Then HandleLine(j, e.Data, o, ct)
            AddHandler p.ErrorDataReceived, Sub(s, e) If e.Data IsNot Nothing Then HandleLine(j, e.Data, o, ct)

            ' Wait for yt-dlp itself to end – not for its output pipes: a helper it started (ffmpeg, Deno)
            ' can keep them open after yt-dlp has finished, and then the batch never ended.
            Dim exited As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            p.EnableRaisingEvents = True
            AddHandler p.Exited, Sub(s, e) exited.TrySetResult(True)
            Try
                p.Start()
            Catch ex As Exception
                FailJob(j, "Could not start yt-dlp: " & ex.Message)
                Return
            End Try
            p.BeginOutputReadLine()
            p.BeginErrorReadLine()

            Try
                Await exited.Task.WaitAsync(ct)
                ' Let the last lines arrive, but don't hang on a helper that still holds the pipes
                Await Task.WhenAny(p.WaitForExitAsync(), Task.Delay(3000))
                exitCode = p.ExitCode
            Catch ex As OperationCanceledException
                ' Kill yt-dlp *and* the ffmpeg/deno processes it started
                Try
                    p.Kill(entireProcessTree:=True)
                    p.WaitForExit(5000)
                Catch
                End Try
            End Try
        End Using

        ' Wait for trimming / cover work of the songs of this link
        Dim pending As Task()
        SyncLock _sync
            pending = j.PostTasks.ToArray()
        End SyncLock
        Await Task.WhenAll(pending)

        If ct.IsCancellationRequested Then Return
        FinishJob(j, exitCode)
    End Function

    ''' <summary>Login + JavaScript runtime options, shared with MediaQuery.</summary>
    Public Shared Sub AddCommonArgs(a As System.Collections.ObjectModel.Collection(Of String), o As DownloadOptions)
        ' JavaScript runtime for YouTube (yt-dlp 2025.11+)
        If Not String.IsNullOrEmpty(o.DenoPath) AndAlso File.Exists(o.DenoPath) Then AddArgs(a, "--js-runtimes", "deno:" & o.DenoPath)
        ' Login (personalized SoundCloud mixes, private / age-restricted / members-only videos…)
        If Not String.IsNullOrEmpty(o.CookiesFile) AndAlso File.Exists(o.CookiesFile) Then
            AddArgs(a, "--cookies", o.CookiesFile)
        ElseIf Not String.IsNullOrEmpty(o.CookiesBrowser) Then
            AddArgs(a, "--cookies-from-browser", o.CookiesBrowser.ToLowerInvariant())
        End If
    End Sub

    ' "Artist - Title (Official Video)" -> artist / title tags, and strip the video-ish suffixes
    Private Const ArtistTitleRegex As String = "title:(?P<meta_artist>.+?) - (?P<meta_title>.+)"
    Private Const JunkSuffixRegex As String =
        "(?i)\s*[\(\[](?:official\s*)?(?:music\s*)?(?:video|audio|lyrics?|lyric\s*video|visuali[sz]er|hd|hq|4k|video\s*clip)[\)\]]"

    Private Function BuildStartInfo(j As Job, o As DownloadOptions) As ProcessStartInfo
        Dim url = j.SourceUrl
        Dim psi As New ProcessStartInfo(o.YtDlpPath) With {
            .UseShellExecute = False,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .CreateNoWindow = True,
            .StandardOutputEncoding = Encoding.UTF8,
            .StandardErrorEncoding = Encoding.UTF8,
            .WorkingDirectory = o.OutputDirectory}
        psi.Environment("PYTHONIOENCODING") = "utf-8"
        psi.Environment("PYTHONUTF8") = "1"

        Dim a = psi.ArgumentList

        ' Machine-readable output so the UI knows exactly what is happening
        AddArgs(a, "--newline", "--no-colors", "--encoding", "utf-8", "--ignore-errors", "--no-mtime")
        AddArgs(a, "--no-simulate", "--no-quiet", "--progress")
        AddArgs(a, "--print", "before_dl:MDS%(.{id,title,meta_title,meta_artist,artist,uploader,playlist_index,n_entries,playlist_title,webpage_url,extractor_key})j")
        AddArgs(a, "--print", "after_move:MDD%(.{id,filepath,title,meta_title,meta_artist,artist,uploader,extractor_key,webpage_url,chapters})j")
        AddArgs(a, "--progress-template", "download:MDP|%(info.id)s|%(progress.downloaded_bytes)s|%(progress.total_bytes)s|%(progress.total_bytes_estimate)s|%(progress.speed)s|%(progress.eta)s")
        AddArgs(a, "--progress-template", "postprocess:MDPP|%(info.id)s|%(progress.postprocessor)s|%(progress.status)s")

        ' Audio
        Dim fmt = If(o.AudioFormat, "m4a").ToLowerInvariant()
        AddArgs(a, "-f", "bestaudio/best", "-x", "--audio-format", fmt)
        If Not LosslessFormats.Contains(fmt) Then AddArgs(a, "--audio-quality", QualityArg(o.AudioQuality))
        AddArgs(a, "--ffmpeg-location", o.FfmpegPath)
        If o.EmbedThumbnail AndAlso fmt <> "wav" Then AddArgs(a, "--embed-thumbnail", "--convert-thumbnails", "jpg")
        If o.AddMetadata Then
            ' Clean tags: real artist/title from "Artist - Title", no "(Official Video)" etc.
            AddArgs(a, "--parse-metadata", ArtistTitleRegex)
            AddArgs(a, "--replace-in-metadata", "title,meta_title", JunkSuffixRegex, "")
            AddArgs(a, "--embed-metadata")
        End If

        AddCommonArgs(a, o)
        ' Talking intros/outros of music videos, marked by the SponsorBlock community (needs ffmpeg)
        If o.SponsorBlock Then AddArgs(a, "--sponsorblock-remove", "music_offtopic")
        If j.PlaylistItems <> "" Then AddArgs(a, "--playlist-items", j.PlaylistItems)

        If o.UseArchive AndAlso Not String.IsNullOrEmpty(o.ArchivePath) Then AddArgs(a, "--download-archive", o.ArchivePath)

        AddArgs(a, "-P", o.OutputDirectory, "-o", OutputTemplate(o, url, j.Known, j.Folder))
        AddArgs(a, "--", url)
        Return psi
    End Function

    Private Shared Sub AddArgs(list As System.Collections.ObjectModel.Collection(Of String), ParamArray xs As String())
        For Each x In xs
            list.Add(x)
        Next
    End Sub

    Public Shared Function QualityArg(q As String) As String
        Select Case q
            Case "High" : Return "192K"
            Case "Medium" : Return "128K"
            Case "Low" : Return "64K"
            Case Else : Return "0"
        End Select
    End Function

    ''' <param name="url">A search ("ytsearch1:…") has no real playlist, so it never gets a playlist folder.</param>
    ''' <param name="known">Song details known in advance: the file is named from them.</param>
    ''' <param name="folder">Fixed sub folder (Spotify playlist) instead of yt-dlp's playlist title.</param>
    Public Shared Function OutputTemplate(o As DownloadOptions, Optional url As String = "", Optional known As KnownSong = Nothing,
                                          Optional folder As String = "") As String
        Dim isSearch = If(url, "").StartsWith("ytsearch", StringComparison.OrdinalIgnoreCase)
        Dim name As String
        If known IsNot Nothing AndAlso known.Title <> "" Then
            Dim text As String
            Select Case o.FileNameTemplate
                Case "Artist - Title" : text = If(known.Artist <> "", known.Artist & " - ", "") & known.Title
                Case "Number - Title" : text = If(known.Track > 0, known.Track.ToString("00") & " - ", "") & known.Title
                Case Else : text = known.Title
            End Select
            ' Literal text in a yt-dlp template: % must be doubled
            name = AudioPostProcessor.SafeFileName(text).Replace("%", "%%") & ".%(ext)s"
        Else
            name = Nothing
        End If
        If name Is Nothing Then
        Select Case o.FileNameTemplate
            Case "Artist - Title" : name = "%(meta_artist,artist,creator,uploader|Unknown)s - %(meta_title,track,title)s.%(ext)s"
            Case "Number - Title" : name = "%(playlist_index&{} - |)s%(title)s.%(ext)s"
            Case Else : name = "%(title)s.%(ext)s"
        End Select
        End If
        If Not o.PlaylistSubfolder Then Return name
        If folder <> "" Then Return AudioPostProcessor.SafeFileName(folder).Replace("%", "%%") & "/" & name
        If isSearch Then Return name
        ' Playlists get their own folder, single songs go straight into the output folder ("." = no subfolder)
        Return "%(playlist_title|.)s/" & name
    End Function

    Private Shared Function QuoteArg(s As String) As String
        Return If(s.Contains(" "c) OrElse s.Contains("|"c), """" & s & """", s)
    End Function

    ' =====================================================================
    '  Output parsing (runs on thread-pool threads)
    ' =====================================================================
    Private Sub HandleLine(j As Job, line As String, o As DownloadOptions, ct As CancellationToken)
        line = line.TrimEnd()
        If line.Length = 0 Then Return

        If line.StartsWith("MDP|", StringComparison.Ordinal) Then
            HandleProgress(j, line)
        ElseIf line.StartsWith("MDPP|", StringComparison.Ordinal) Then
            HandlePostProcess(j, line)
        ElseIf line.StartsWith("MDS{", StringComparison.Ordinal) Then
            HandleStart(j, line.Substring(3))
        ElseIf line.StartsWith("MDD{", StringComparison.Ordinal) Then
            HandleDone(j, line.Substring(3), o, ct)
        ElseIf line.StartsWith("ERROR:", StringComparison.Ordinal) Then
            HandleError(j, line)
        ElseIf line.StartsWith("WARNING:", StringComparison.Ordinal) Then
            PostLog(line, LogKind.Warning)
        Else
            Dim m = ArchiveRx.Match(line)
            If m.Success Then
                Dim item As QueueItem
                SyncLock _sync
                    item = NextItem(j)
                    item.VideoId = m.Groups(1).Value
                    item.Title = If(m.Groups(2).Success AndAlso m.Groups(2).Value <> "", m.Groups(2).Value, m.Groups(1).Value)
                    item.Status = ItemStatus.Skipped
                    item.Detail = "Skipped – downloaded before"
                    item.ErrorText = "This song is in the list of songs downloaded before (download-archive.txt)." & vbCrLf &
                        "To get it again, untick 'Skip songs downloaded before', or select it in History and press 'Download again'."
                    item.Percent = 100
                    j.ById(item.VideoId) = item
                End SyncLock
                PostChanged(item)
                ReportOverall()
            End If
            PostLog(line, LogKind.Detail)
        End If
    End Sub

    ''' <summary>Returns the placeholder row the first time, a new row afterwards. Call inside SyncLock.</summary>
    Private Function NextItem(j As Job) As QueueItem
        If Not j.PlaceholderUsed Then
            j.PlaceholderUsed = True
            Return j.Placeholder
        End If
        Dim item As New QueueItem With {.SourceUrl = j.SourceUrl, .Url = j.SourceUrl}
        j.Items.Add(item)
        Dim added = item
        _ui.Post(Sub(state) RaiseEvent ItemAdded(added), Nothing)
        Return item
    End Function

    ''' <summary>Reads the JSON object yt-dlp prints for MDS/MDD (missing fields = "").</summary>
    Private Shared Function ParseInfo(json As String) As Dictionary(Of String, String)
        Dim d As New Dictionary(Of String, String)(StringComparer.Ordinal)
        Try
            Using doc = System.Text.Json.JsonDocument.Parse(json)
                For Each p In doc.RootElement.EnumerateObject()
                    Select Case p.Value.ValueKind
                        Case System.Text.Json.JsonValueKind.String : d(p.Name) = p.Value.GetString()
                        Case System.Text.Json.JsonValueKind.Number : d(p.Name) = p.Value.GetRawText()
                    End Select
                Next
            End Using
        Catch
        End Try
        Return d
    End Function

    Private Shared Function Field(d As Dictionary(Of String, String), ParamArray names As String()) As String
        For Each n In names
            Dim v As String = Nothing
            If d.TryGetValue(n, v) AndAlso Not String.IsNullOrWhiteSpace(v) Then Return v
        Next
        Return ""
    End Function

    Private Sub HandleStart(j As Job, json As String)
        Dim info = ParseInfo(json)
        Dim id = Field(info, "id")
        If id = "" Then Return
        Dim title = Field(info, "meta_title", "title")
        Dim artist = Field(info, "meta_artist", "artist", "uploader")
        Dim item As QueueItem = Nothing
        SyncLock _sync
            If Not j.ById.TryGetValue(id, item) Then item = NextItem(j)
            item.VideoId = id
            item.Title = If(artist <> "" AndAlso Field(info, "meta_artist") <> "", $"{artist} - {title}", Field(info, "title"))
            item.Artist = artist
            item.ExtractorKey = Field(info, "extractor_key")
            item.PlaylistTitle = Field(info, "playlist_title")
            Dim pageUrl = Field(info, "webpage_url")
            If pageUrl <> "" Then item.Url = pageUrl
            item.Status = ItemStatus.Downloading
            item.Detail = ""
            item.Percent = 0
            j.ById(id) = item
            j.Current = item
            Dim n As Integer
            If Integer.TryParse(Field(info, "n_entries"), n) AndAlso n > 0 AndAlso j.PlaylistItems = "" Then j.Expected = Math.Max(j.Expected, n)
            If j.PlaylistItems <> "" Then j.Expected = Math.Max(j.Expected, j.PlaylistItems.Split(","c).Length)
        End SyncLock
        PostChanged(item)
        ReportOverall()
        PostLog($"Downloading: {item.Title}", LogKind.Info)
    End Sub

    Private Sub HandleProgress(j As Job, line As String)
        ' MDP|id|downloaded|total|estimate|speed|eta
        Dim p = line.Split("|"c)
        If p.Length < 7 Then Return
        Dim item As QueueItem = Nothing
        Dim post As Boolean
        SyncLock _sync
            If Not j.ById.TryGetValue(p(1), item) Then item = j.Current
            If item Is Nothing OrElse item.IsFinished Then Return
            Dim done = Num(p(2)), total = Num(p(3))
            If Double.IsNaN(total) OrElse total <= 0 Then total = Num(p(4))
            If Not Double.IsNaN(done) AndAlso Not Double.IsNaN(total) AndAlso total > 0 Then
                item.Percent = Math.Min(100, done * 100 / total)
            End If
            Dim spd = Num(p(5)), eta = Num(p(6))
            item.SpeedText = If(Double.IsNaN(spd), "", FormatHelper.Speed(spd))
            item.EtaText = If(Double.IsNaN(eta), "", FormatHelper.Eta(eta))
            item.Status = ItemStatus.Downloading
            ' Throttle UI updates to ~8 per second per row
            Dim now = Environment.TickCount64
            post = now - item.LastUiTick > 120 OrElse item.Percent >= 100
            If post Then item.LastUiTick = now
        End SyncLock
        If post Then
            PostChanged(item)
            ReportOverall()
        End If
    End Sub

    Private Sub HandlePostProcess(j As Job, line As String)
        ' MDPP|id|postprocessor|status
        Dim p = line.Split("|"c)
        If p.Length < 4 OrElse p(3) <> "started" Then Return
        Dim text As String
        Select Case p(2)
            Case "ExtractAudio" : text = "Converting…"
            Case "EmbedThumbnail" : text = "Adding cover…"
            Case "Metadata" : text = "Adding tags…"
            Case Else : Return
        End Select
        Dim item As QueueItem = Nothing
        SyncLock _sync
            If Not j.ById.TryGetValue(p(1), item) Then item = j.Current
            If item Is Nothing OrElse item.IsFinished Then Return
            item.Status = ItemStatus.Converting
            item.Detail = text
            item.Percent = 100
            item.SpeedText = "" : item.EtaText = ""
        End SyncLock
        PostChanged(item)
    End Sub

    Private Sub HandleDone(j As Job, json As String, o As DownloadOptions, ct As CancellationToken)
        Dim info = ParseInfo(json)
        Dim id = Field(info, "id")
        Dim file = Field(info, "filepath")
        If file = "" Then Return
        Dim item As QueueItem = Nothing
        SyncLock _sync
            If id = "" OrElse Not j.ById.TryGetValue(id, item) Then item = j.Current
            If item Is Nothing Then Return
            item.FilePath = file
            If item.ExtractorKey = "" Then item.ExtractorKey = Field(info, "extractor_key")
            If item.Artist = "" Then item.Artist = Field(info, "meta_artist", "artist", "uploader")
            Dim chapters = If(o.SplitChapters, ParseChapters(json), New List(Of (StartS As Double, EndS As Double, Title As String)))
            Dim needsWork = o.TrimSilence OrElse (o.SquareCover AndAlso o.EmbedThumbnail) OrElse
                            (o.SkipOwned AndAlso o.Library IsNot Nothing) OrElse chapters.Count >= 2 OrElse
                            o.OnlineTags OrElse o.Lyrics OrElse j.Known IsNot Nothing
            If needsWork Then
                item.Status = ItemStatus.Converting
                item.Detail = "Finishing…"
                item.Percent = 100
                item.SpeedText = "" : item.EtaText = ""
                Dim target = item
                ' Runs off the output-reader thread so yt-dlp keeps going with the next song
                Dim known = j.Known
                j.PostTasks.Add(Task.Run(Function() PostProcessAsync(target, o, chapters, known, ct)))
            Else
                MarkDone(item)
            End If
        End SyncLock
        PostChanged(item)
        ReportOverall()
        If item.Status = ItemStatus.Done Then CompleteItem(item)
    End Sub

    Private Shared Sub MarkDone(item As QueueItem)
        item.Status = ItemStatus.Done
        item.Detail = ""
        item.Percent = 100
        item.SpeedText = "" : item.EtaText = ""
    End Sub

    Private Sub CompleteItem(item As QueueItem)
        PostLog($"Saved: {Path.GetFileName(item.FilePath)}", LogKind.Success)
        _ui.Post(Sub(state) RaiseEvent ItemCompleted(item), Nothing)
    End Sub

    ''' <summary>
    ''' After a song is saved: skip it if the folder already has it, square cover, split into chapter
    ''' tracks, trim silence. Problems here never fail the song.
    ''' </summary>
    Private Async Function PostProcessAsync(item As QueueItem, o As DownloadOptions,
                                            chapters As List(Of (StartS As Double, EndS As Double, Title As String)),
                                            known As KnownSong, ct As CancellationToken) As Task
        Dim file = item.FilePath
        If known IsNot Nothing AndAlso known.Title <> "" Then
            ' Spotify knows the real artist / title – better than the YouTube video's
            SyncLock _sync
                item.Title = If(known.Artist <> "", known.Artist & " - ", "") & known.Title
                item.Artist = known.Artist
            End SyncLock
        End If

        ' 1) Already in the music folder? Then don't keep a second copy.
        If o.SkipOwned AndAlso o.Library IsNot Nothing Then
            Dim existing = o.Library.Find(item.Title, item.Artist, exceptFile:=file)
            If existing IsNot Nothing Then
                Try
                    IO.File.Delete(file)
                Catch
                End Try
                SyncLock _sync
                    item.Status = ItemStatus.Skipped
                    item.Detail = "Skipped – you already have it"
                    item.ErrorText = "Already in your music folder: " & existing
                    item.FilePath = existing
                End SyncLock
                PostLog($"Already in your folder, not kept twice: {Path.GetFileName(existing)}", LogKind.Info)
                PostChanged(item)
                ReportOverall()
                Return
            End If
        End If

        Dim tagsOk = IO.File.Exists(file) AndAlso Not file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)
        Dim splitting = chapters.Count >= 2

        ' 1b) Song details known in advance (Spotify)
        If tagsOk AndAlso known IsNot Nothing AndAlso known.Title <> "" AndAlso o.AddMetadata Then
            Try
                AudioPostProcessor.ApplyKnown(file, known)
            Catch ex As Exception
                PostLog($"Could not write the tags of {Path.GetFileName(file)}: {ex.Message}", LogKind.Warning)
            End Try
        End If

        ' 1c) Album, year, track number and a sharp cover (not for albums that get split into tracks)
        Dim coverReplaced = False
        If tagsOk AndAlso o.OnlineTags AndAlso o.AddMetadata AndAlso Not splitting AndAlso Not ct.IsCancellationRequested Then
            SetDetail(item, "Looking up album info…")
            coverReplaced = Await AddSongInfoAsync(item, file, o, ct)
        End If

        ' 2) Square cover (before splitting, so every track gets it)
        If tagsOk AndAlso o.SquareCover AndAlso (o.EmbedThumbnail OrElse coverReplaced) AndAlso Not ct.IsCancellationRequested Then
            SetDetail(item, "Squaring cover…")
            Try
                Await AudioPostProcessor.SquareCoverAsync(o.FfmpegPath, file, ct)
            Catch ex As Exception When Not ct.IsCancellationRequested
                PostLog($"Could not crop the cover of {Path.GetFileName(file)}: {ex.Message}", LogKind.Warning)
            End Try
        End If

        ' 3) One file per chapter
        Dim files As New List(Of String) From {file}
        If chapters.Count >= 2 AndAlso Not ct.IsCancellationRequested Then
            SetDetail(item, $"Splitting into {chapters.Count} tracks…")
            Try
                Dim tracks = Await AudioPostProcessor.SplitChaptersAsync(o.FfmpegPath, file, chapters, ct)
                If tracks.Count >= 2 Then
                    IO.File.Delete(file)
                    files = tracks
                    SyncLock _sync
                        item.SplitFiles.AddRange(tracks)
                        item.FilePath = tracks(0)
                    End SyncLock
                    PostLog($"Split into {tracks.Count} tracks: {Path.GetFileName(Path.GetDirectoryName(tracks(0)))}", LogKind.Success)
                End If
            Catch ex As Exception When Not ct.IsCancellationRequested
                PostLog($"Could not split {Path.GetFileName(file)} into tracks: {ex.Message}", LogKind.Warning)
            End Try
        End If

        ' 4) Silence at the start / end of each file
        If o.TrimSilence Then
            For Each f In files
                If ct.IsCancellationRequested Then Exit For
                SetDetail(item, "Trimming silence…")
                Try
                    Dim removed = Await AudioPostProcessor.TrimSilenceAsync(o.FfmpegPath, f, ct)
                    If removed > 0 Then PostLog($"Trimmed {removed:0.0} s of silence: {Path.GetFileName(f)}", LogKind.Detail)
                Catch ex As Exception When Not ct.IsCancellationRequested
                    PostLog($"Could not trim silence in {Path.GetFileName(f)}: {ex.Message}", LogKind.Warning)
                End Try
            Next
        End If

        ' 5) Lyrics
        If tagsOk AndAlso o.Lyrics AndAlso Not ct.IsCancellationRequested Then
            SetDetail(item, "Looking for lyrics…")
            Dim found = 0
            For Each f In files
                If ct.IsCancellationRequested Then Exit For
                If Await AddLyricsAsync(item, f, o, files.Count > 1, ct) Then found += 1
            Next
            If files.Count > 1 AndAlso found > 0 Then PostLog($"Lyrics added to {found} of {files.Count} tracks.", LogKind.Detail)
        End If

        SyncLock _sync
            MarkDone(item)
            If item.SplitFiles.Count > 0 Then item.Detail = $"Done – {item.SplitFiles.Count} tracks"
        End SyncLock
        PostChanged(item)
        ReportOverall()
        CompleteItem(item)
    End Function

    ''' <summary>The "chapters" list of the MDD JSON (start, end, title); empty when there are none.</summary>
    Friend Shared Function ParseChapters(json As String) As List(Of (StartS As Double, EndS As Double, Title As String))
        Dim result As New List(Of (StartS As Double, EndS As Double, Title As String))
        Try
            Using doc = System.Text.Json.JsonDocument.Parse(json)
                Dim list As System.Text.Json.JsonElement
                If Not doc.RootElement.TryGetProperty("chapters", list) OrElse list.ValueKind <> System.Text.Json.JsonValueKind.Array Then Return result
                For Each c In list.EnumerateArray()
                    Dim st, en, ti As System.Text.Json.JsonElement
                    If Not c.TryGetProperty("start_time", st) OrElse Not c.TryGetProperty("end_time", en) Then Continue For
                    If st.ValueKind <> System.Text.Json.JsonValueKind.Number OrElse en.ValueKind <> System.Text.Json.JsonValueKind.Number Then Continue For
                    Dim title = If(c.TryGetProperty("title", ti) AndAlso ti.ValueKind = System.Text.Json.JsonValueKind.String, ti.GetString(), "")
                    result.Add((st.GetDouble(), en.GetDouble(), title))
                Next
            End Using
        Catch
        End Try
        Return result
    End Function

    ''' <summary>Artist and title to look a file up with: its tags, else the queue row.</summary>
    Private Shared Function LookupNames(item As QueueItem, file As String, isTrack As Boolean) As (Artist As String, Title As String, Album As String, DurationS As Double, HasLyrics As Boolean)
        Dim b = AudioPostProcessor.ReadBasics(file)
        Dim artist = If(b.Artist <> "", b.Artist, item.Artist)
        Dim title = If(b.Title <> "", b.Title, If(isTrack, Path.GetFileNameWithoutExtension(file), item.Title))
        Dim split = OnlineInfo.SplitArtistTitle(artist, title)
        Return (split.Artist, split.Title, b.Album, b.DurationS, b.HasLyrics)
    End Function

    ''' <summary>Returns True when the cover was replaced.</summary>
    Private Async Function AddSongInfoAsync(item As QueueItem, file As String, o As DownloadOptions, ct As CancellationToken) As Task(Of Boolean)
        Try
            Dim n = LookupNames(item, file, False)
            Dim info = Await OnlineInfo.FindSongInfoAsync(n.Artist, n.Title, n.DurationS, ct)
            If info Is Nothing Then
                PostLog($"No album info found for {Path.GetFileName(file)}", LogKind.Detail)
                Return False
            End If
            ' A cover from the same album only: a YouTube Music "Topic" song already names its album
            Dim cover As Byte() = Nothing
            If o.EmbedThumbnail AndAlso info.CoverUrl <> "" AndAlso
               (n.Album = "" OrElse LibraryIndex.Normalize(n.Album) = LibraryIndex.Normalize(info.Album)) Then
                cover = Await OnlineInfo.DownloadImageAsync(info.CoverUrl, ct)
            End If
            AudioPostProcessor.ApplySongInfo(file, info, cover, overwrite:=False)
            PostLog($"Album info from {info.Source}: {info.Album}" & If(info.Year > 0, $" ({info.Year})", "") &
                    If(cover IsNot Nothing, " + cover", "") & $" – {Path.GetFileName(file)}", LogKind.Detail)
            Return cover IsNot Nothing
        Catch ex As Exception When Not ct.IsCancellationRequested
            PostLog($"Album info look-up failed for {Path.GetFileName(file)}: {ex.Message}", LogKind.Detail)
            Return False
        End Try
    End Function

    Private Async Function AddLyricsAsync(item As QueueItem, file As String, o As DownloadOptions, isTrack As Boolean, ct As CancellationToken) As Task(Of Boolean)
        Try
            Dim n = LookupNames(item, file, isTrack)
            If n.HasLyrics Then Return True
            Dim lyr = Await OnlineInfo.FindLyricsAsync(n.Artist, n.Title, n.Album, n.DurationS, ct)
            If lyr Is Nothing OrElse lyr.IsEmpty Then
                If Not isTrack Then PostLog($"No lyrics found for {Path.GetFileName(file)}", LogKind.Detail)
                Return False
            End If
            AudioPostProcessor.SetLyrics(file, lyr.BestText)
            If o.LrcFile AndAlso lyr.Synced <> "" Then AudioPostProcessor.WriteLrcFile(file, lyr.Synced)
            If Not isTrack Then PostLog($"Lyrics added{If(lyr.Synced <> "", " (synced)", "")}: {Path.GetFileName(file)}", LogKind.Detail)
            Return True
        Catch ex As Exception When Not ct.IsCancellationRequested
            PostLog($"Lyrics look-up failed for {Path.GetFileName(file)}: {ex.Message}", LogKind.Detail)
            Return False
        End Try
    End Function

    Private Sub SetDetail(item As QueueItem, text As String)
        SyncLock _sync
            item.Detail = text
        End SyncLock
        PostChanged(item)
    End Sub

    Private Sub HandleError(j As Job, line As String)
        PostLog(line, LogKind.Error)
        Dim msg = line.Substring(6).Trim()
        Dim target As QueueItem = Nothing
        SyncLock _sync
            j.LastError = msg
            Dim m = ErrorWithIdRx.Match(line)
            If m.Success Then
                Dim id = m.Groups(2).Value
                msg = m.Groups(3).Value.Trim()
                If Not j.ById.TryGetValue(id, target) Then
                    If j.Current IsNot Nothing AndAlso Not j.Current.IsFinished AndAlso j.Current.VideoId = id Then
                        target = j.Current
                    Else
                        ' Error for a playlist entry that never started (e.g. private/deleted video)
                        target = NextItem(j)
                        target.VideoId = id
                        target.Title = id
                        If m.Groups(1).Value.StartsWith("youtube", StringComparison.OrdinalIgnoreCase) Then
                            target.Url = "https://www.youtube.com/watch?v=" & id
                        End If
                        j.ById(id) = target
                    End If
                End If
            ElseIf j.Current IsNot Nothing AndAlso Not j.Current.IsFinished Then
                target = j.Current
            ElseIf Not j.PlaceholderUsed Then
                target = NextItem(j)
            End If

            If target Is Nothing OrElse target.IsFinished Then Return
            target.Status = ItemStatus.Failed
            Dim hint = LoginHint(line)
            target.ErrorText = If(hint <> "", hint & vbCrLf & vbCrLf & msg, msg)
            target.Detail = If(hint <> "", "Failed: needs your login (see 'Login from')", "Failed: " & ShortError(msg))
            target.SpeedText = "" : target.EtaText = ""
        End SyncLock
        PostChanged(target)
        ReportOverall()
    End Sub

    Private Sub FinishJob(j As Job, exitCode As Integer)
        Dim changed As New List(Of QueueItem)
        SyncLock _sync
            If Not j.PlaceholderUsed Then
                ' yt-dlp ended without starting anything
                j.PlaceholderUsed = True
                If exitCode = 0 Then
                    j.Placeholder.Status = ItemStatus.Skipped
                    j.Placeholder.Detail = "Nothing to download"
                Else
                    j.Placeholder.Status = ItemStatus.Failed
                    j.Placeholder.ErrorText = If(j.LastError <> "", j.LastError, $"yt-dlp exited with code {exitCode}")
                    j.Placeholder.Detail = "Failed: " & ShortError(j.Placeholder.ErrorText)
                End If
                changed.Add(j.Placeholder)
            End If
            For Each it In j.Items
                If Not it.IsFinished Then
                    it.Status = ItemStatus.Failed
                    it.ErrorText = If(j.LastError <> "", j.LastError, $"yt-dlp exited with code {exitCode}")
                    it.Detail = "Failed: " & ShortError(it.ErrorText)
                    it.SpeedText = "" : it.EtaText = ""
                    changed.Add(it)
                End If
            Next
            ' Playlist entries yt-dlp never reported (should be rare) shouldn't block 100%
            j.Expected = j.Items.Count
        End SyncLock
        For Each it In changed
            PostChanged(it)
        Next
        ReportOverall()
    End Sub

    Private Sub FailJob(j As Job, message As String)
        Dim changed As New List(Of QueueItem)
        SyncLock _sync
            j.PlaceholderUsed = True
            For Each it In j.Items
                If Not it.IsFinished Then
                    it.Status = ItemStatus.Failed
                    it.ErrorText = message
                    it.Detail = "Failed: " & ShortError(message)
                    changed.Add(it)
                End If
            Next
            j.Expected = j.Items.Count
        End SyncLock
        PostLog(message, LogKind.Error)
        For Each it In changed
            PostChanged(it)
        Next
        ReportOverall()
    End Sub

    ''' <summary>Explains errors that happen because the site wants the user to be logged in.</summary>
    Public Shared Function LoginHint(errorLine As String) As String
        Dim l = errorLine.ToLowerInvariant()
        If l.Contains("soundcloud") AndAlso (l.Contains("personalized") OrElse l.Contains("discover/sets/weekly") OrElse
                                            l.Contains("discover/sets/daily")) Then
            Return "This is a personalized SoundCloud mix – it only exists for your account." & vbCrLf &
                   "Set 'Login from' to the browser where you are logged in to SoundCloud (Firefox works best), then press Retry."
        End If
        If l.Contains("sign in to confirm") OrElse l.Contains("login required") OrElse l.Contains("private video") OrElse
           l.Contains("members-only") OrElse l.Contains("age-restricted") OrElse l.Contains("use --cookies") Then
            Return "This needs you to be logged in to the site." & vbCrLf &
                   "Set 'Login from' to the browser where you are logged in (Firefox works best), then press Retry."
        End If
        If l.Contains("could not copy") AndAlso l.Contains("cookie") Then
            Return "Could not read the browser's cookies – close that browser completely and try again, or use Firefox / a cookies.txt file."
        End If
        If l.Contains("failed to decrypt") Then
            Return "Chrome/Edge protect their cookies so other programs can't read them. Use Firefox, or export a cookies.txt file and choose 'cookies.txt file…'."
        End If
        Return ""
    End Function

    Private Shared Function ShortError(msg As String) As String
        If String.IsNullOrEmpty(msg) Then Return "unknown error"
        Dim s = msg
        Dim cut = s.IndexOfAny({"."c, ";"c})
        If cut > 15 Then s = s.Substring(0, cut)
        If s.Length > 90 Then s = s.Substring(0, 87) & "…"
        Return s
    End Function

    Private Shared Function Num(s As String) As Double
        Dim v As Double
        If Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, v) Then Return v
        Return Double.NaN
    End Function

    ' =====================================================================
    '  Posting to the UI thread
    ' =====================================================================
    Private Sub PostChanged(item As QueueItem)
        _ui.Post(Sub(state) RaiseEvent ItemChanged(item), Nothing)
    End Sub

    Private Sub PostLog(text As String, kind As LogKind)
        _ui.Post(Sub(state) RaiseEvent LogMessage(text, kind), Nothing)
    End Sub

    Private Sub ReportOverall()
        Dim finished = 0, expected = 0
        Dim partialSum As Double = 0
        SyncLock _sync
            For Each j In _jobs
                expected += Math.Max(j.Expected, j.Items.Count)
                For Each it In j.Items
                    If it.IsFinished Then
                        finished += 1
                    ElseIf it.Status = ItemStatus.Downloading OrElse it.Status = ItemStatus.Converting Then
                        ' Download = 90 % of the work, conversion the last 10 %
                        partialSum += If(it.Status = ItemStatus.Converting, 0.95, it.Percent / 100 * 0.9)
                    End If
                Next
            Next
        End SyncLock
        Dim pct = If(expected = 0, 0, (finished + partialSum) * 100 / expected)
        _ui.Post(Sub(state) RaiseEvent OverallProgress(Math.Min(100, pct), finished, expected), Nothing)
    End Sub
End Class
