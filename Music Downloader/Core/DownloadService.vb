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
    Public Property ErrorText As String = ""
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

    Private Class Job
        Public SourceUrl As String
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
    Public Async Function RunAsync(urls As IList(Of String), opts As DownloadOptions) As Task(Of BatchSummary)
        If IsRunning Then Throw New InvalidOperationException("A download is already running.")
        _cts = New CancellationTokenSource()
        Dim ct = _cts.Token
        Try
            SyncLock _sync
                _jobs.Clear()
                For Each u In urls
                    Dim ph As New QueueItem With {.Title = u, .Url = u, .SourceUrl = u}
                    Dim j As New Job With {.SourceUrl = u, .Placeholder = ph}
                    j.Items.Add(ph)
                    _jobs.Add(j)
                Next
            End SyncLock
            For Each j In _jobs
                RaiseEvent ItemAdded(j.Placeholder)
            Next
            ReportOverall()

            Dim parallel = Math.Max(1, Math.Min(4, opts.ParallelDownloads))
            Using gate As New SemaphoreSlim(parallel)
                Dim work = _jobs.Select(Function(j) Task.Run(Async Function()
                                                                 Try
                                                                     Await gate.WaitAsync(ct)
                                                                 Catch ex As OperationCanceledException
                                                                     Return
                                                                 End Try
                                                                 Try
                                                                     Await RunJobAsync(j, opts, ct)
                                                                 Catch ex As Exception
                                                                     FailJob(j, ex.Message)
                                                                 Finally
                                                                     gate.Release()
                                                                 End Try
                                                             End Function)).ToList()
                Await Task.WhenAll(work)
            End Using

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

    ' =====================================================================
    '  One URL = one yt-dlp process
    ' =====================================================================
    Private Async Function RunJobAsync(j As Job, o As DownloadOptions, ct As CancellationToken) As Task
        If ct.IsCancellationRequested Then Return

        SyncLock _sync
            j.Placeholder.Status = ItemStatus.Preparing
        End SyncLock
        PostChanged(j.Placeholder)

        Dim psi = BuildStartInfo(j.SourceUrl, o)
        PostLog($"Starting: {j.SourceUrl}", LogKind.Info)
        PostLog("yt-dlp " & String.Join(" ", psi.ArgumentList.Select(AddressOf QuoteArg)), LogKind.Detail)

        Dim exitCode As Integer = -1
        Using p As New Process With {.StartInfo = psi}
            AddHandler p.OutputDataReceived, Sub(s, e) If e.Data IsNot Nothing Then HandleLine(j, e.Data)
            AddHandler p.ErrorDataReceived, Sub(s, e) If e.Data IsNot Nothing Then HandleLine(j, e.Data)

            Try
                p.Start()
            Catch ex As Exception
                FailJob(j, "Could not start yt-dlp: " & ex.Message)
                Return
            End Try
            p.BeginOutputReadLine()
            p.BeginErrorReadLine()

            Try
                Await p.WaitForExitAsync(ct)
                p.WaitForExit() ' make sure all redirected output was handled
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

        If ct.IsCancellationRequested Then Return
        FinishJob(j, exitCode)
    End Function

    Private Function BuildStartInfo(url As String, o As DownloadOptions) As ProcessStartInfo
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
        AddArgs(a, "--print", "before_dl:MDS|%(id)s|%(playlist_index|)s|%(n_entries|)s|%(playlist_title|)s|%(webpage_url|)s|%(title)s")
        AddArgs(a, "--print", "after_move:MDD|%(id)s|%(filepath)s")
        AddArgs(a, "--progress-template", "download:MDP|%(info.id)s|%(progress.downloaded_bytes)s|%(progress.total_bytes)s|%(progress.total_bytes_estimate)s|%(progress.speed)s|%(progress.eta)s")
        AddArgs(a, "--progress-template", "postprocess:MDPP|%(info.id)s|%(progress.postprocessor)s|%(progress.status)s")

        ' Audio
        Dim fmt = If(o.AudioFormat, "m4a").ToLowerInvariant()
        AddArgs(a, "-f", "bestaudio/best", "-x", "--audio-format", fmt)
        If Not LosslessFormats.Contains(fmt) Then AddArgs(a, "--audio-quality", QualityArg(o.AudioQuality))
        AddArgs(a, "--ffmpeg-location", o.FfmpegPath)
        If o.EmbedThumbnail AndAlso fmt <> "wav" Then AddArgs(a, "--embed-thumbnail", "--convert-thumbnails", "jpg")
        If o.AddMetadata Then AddArgs(a, "--embed-metadata")

        ' JavaScript runtime for YouTube (yt-dlp 2025.11+)
        If Not String.IsNullOrEmpty(o.DenoPath) AndAlso File.Exists(o.DenoPath) Then AddArgs(a, "--js-runtimes", "deno:" & o.DenoPath)

        ' Login (personalized SoundCloud mixes, private / age-restricted / members-only videos…)
        If Not String.IsNullOrEmpty(o.CookiesFile) AndAlso File.Exists(o.CookiesFile) Then
            AddArgs(a, "--cookies", o.CookiesFile)
        ElseIf Not String.IsNullOrEmpty(o.CookiesBrowser) Then
            AddArgs(a, "--cookies-from-browser", o.CookiesBrowser.ToLowerInvariant())
        End If

        If o.UseArchive AndAlso Not String.IsNullOrEmpty(o.ArchivePath) Then AddArgs(a, "--download-archive", o.ArchivePath)

        AddArgs(a, "-P", o.OutputDirectory, "-o", OutputTemplate(o))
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

    Public Shared Function OutputTemplate(o As DownloadOptions) As String
        Dim name As String
        Select Case o.FileNameTemplate
            Case "Artist - Title" : name = "%(artist,creator,uploader|Unknown)s - %(track,title)s.%(ext)s"
            Case "Number - Title" : name = "%(playlist_index&{} - |)s%(title)s.%(ext)s"
            Case Else : name = "%(title)s.%(ext)s"
        End Select
        ' Playlists get their own folder, single songs go straight into the output folder ("." = no subfolder)
        If o.PlaylistSubfolder Then name = "%(playlist_title|.)s/" & name
        Return name
    End Function

    Private Shared Function QuoteArg(s As String) As String
        Return If(s.Contains(" "c) OrElse s.Contains("|"c), """" & s & """", s)
    End Function

    ' =====================================================================
    '  Output parsing (runs on thread-pool threads)
    ' =====================================================================
    Private Sub HandleLine(j As Job, line As String)
        line = line.TrimEnd()
        If line.Length = 0 Then Return

        If line.StartsWith("MDP|", StringComparison.Ordinal) Then
            HandleProgress(j, line)
        ElseIf line.StartsWith("MDPP|", StringComparison.Ordinal) Then
            HandlePostProcess(j, line)
        ElseIf line.StartsWith("MDS|", StringComparison.Ordinal) Then
            HandleStart(j, line)
        ElseIf line.StartsWith("MDD|", StringComparison.Ordinal) Then
            HandleDone(j, line)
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
                    item.Detail = "Skipped (already downloaded)"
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

    Private Sub HandleStart(j As Job, line As String)
        ' MDS|id|playlist_index|n_entries|playlist_title|webpage_url|title   (title last: may contain "|")
        Dim parts = line.Split("|"c, 7)
        If parts.Length < 7 Then Return
        Dim id = parts(1)
        Dim item As QueueItem = Nothing
        SyncLock _sync
            If Not j.ById.TryGetValue(id, item) Then item = NextItem(j)
            item.VideoId = id
            item.Title = parts(6)
            item.PlaylistTitle = parts(4)
            If parts(5) <> "" Then item.Url = parts(5)
            item.Status = ItemStatus.Downloading
            item.Detail = ""
            item.Percent = 0
            j.ById(id) = item
            j.Current = item
            Dim n As Integer
            If Integer.TryParse(parts(3), n) AndAlso n > 0 Then j.Expected = Math.Max(j.Expected, n)
        End SyncLock
        PostChanged(item)
        ReportOverall()
        PostLog($"Downloading: {parts(6)}", LogKind.Info)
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

    Private Sub HandleDone(j As Job, line As String)
        ' MDD|id|filepath
        Dim p = line.Split("|"c, 3)
        If p.Length < 3 Then Return
        Dim item As QueueItem = Nothing
        SyncLock _sync
            If Not j.ById.TryGetValue(p(1), item) Then item = j.Current
            If item Is Nothing Then Return
            item.Status = ItemStatus.Done
            item.Detail = ""
            item.Percent = 100
            item.SpeedText = "" : item.EtaText = ""
            item.FilePath = p(2)
        End SyncLock
        PostChanged(item)
        ReportOverall()
        PostLog($"Saved: {Path.GetFileName(p(2))}", LogKind.Success)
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
