Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Threading

Public Enum PreviewState
    Idle
    Loading
    Playing
End Enum

''' <summary>
''' Listen to a song before downloading it.
''' yt-dlp fetches the audio itself and writes it to its output ("-o -"); that is piped straight into
''' ffplay (part of ffmpeg), which plays it without a window. yt-dlp has to do the fetching: YouTube
''' refuses its audio addresses to plain players (403) – they need yt-dlp's headers and chunked requests.
''' Jumping = start again and let ffplay skip to the position (atrim), as a pipe can't be seeked.
''' Events are raised on the thread that created the player (the UI thread).
''' </summary>
Public Class PreviewPlayer
    Implements IDisposable

    Public Event StateChanged(state As PreviewState)
    Public Event PlaybackError(message As String)

    Private ReadOnly _ui As SynchronizationContext
    Private ReadOnly _options As DownloadOptions
    Private ReadOnly _ffplay As String
    Private _downloader As Process
    Private _player As Process
    Private _cts As CancellationTokenSource
    Private ReadOnly _clock As New Stopwatch()
    Private _startAt As Double
    Private _generation As Integer

    Public ReadOnly Property State As PreviewState = PreviewState.Idle
    Public ReadOnly Property Current As MediaEntry

    ''' <summary>Create on the UI thread.</summary>
    Public Sub New(options As DownloadOptions, ffplayPath As String)
        _ui = If(SynchronizationContext.Current, New SynchronizationContext())
        _options = options
        _ffplay = ffplayPath
    End Sub

    Public ReadOnly Property IsAvailable As Boolean
        Get
            Return File.Exists(_ffplay) AndAlso File.Exists(_options?.YtDlpPath)
        End Get
    End Property

    ''' <summary>Seconds played (approximate: counted from when the sound started).</summary>
    Public ReadOnly Property Position As Double
        Get
            If State <> PreviewState.Playing Then Return _startAt
            Dim p = _startAt + _clock.Elapsed.TotalSeconds
            Return If(Current IsNot Nothing AndAlso Current.Duration > 0, Math.Min(p, Current.Duration), p)
        End Get
    End Property

    ''' <summary>Plays <paramref name="entry"/> from <paramref name="startSeconds"/>. Stops whatever was playing.</summary>
    Public Async Function PlayAsync(entry As MediaEntry, Optional startSeconds As Double = 0) As Task
        StopPlayback(notify:=False)
        _generation += 1
        Dim gen = _generation
        _Current = entry
        _startAt = Math.Max(0, startSeconds)
        SetState(PreviewState.Loading)
        _cts = New CancellationTokenSource()
        Try
            Await StartPipelineAsync(entry.Url, _startAt, gen, _cts.Token)
        Catch ex As OperationCanceledException
        Catch ex As Exception
            If gen <> _generation Then Return
            KillProcesses()
            SetState(PreviewState.Idle)
            RaiseEvent PlaybackError(ex.Message)
        End Try
    End Function

    ''' <summary>Jumps to another position of the current song.</summary>
    Public Async Function SeekAsync(seconds As Double) As Task
        If Current Is Nothing Then Return
        Await PlayAsync(Current, seconds)
    End Function

    Public Sub [Stop]()
        StopPlayback(notify:=True)
    End Sub

    Private Sub StopPlayback(notify As Boolean)
        _generation += 1
        _cts?.Cancel()
        KillProcesses()
        _clock.Reset()
        If notify AndAlso State <> PreviewState.Idle Then SetState(PreviewState.Idle)
    End Sub

    Private Sub KillProcesses()
        For Each p In {_player, _downloader}
            If p Is Nothing Then Continue For
            Try
                If Not p.HasExited Then p.Kill(entireProcessTree:=True)
            Catch
            End Try
        Next
        _player = Nothing
        _downloader = Nothing
    End Sub

    Private Sub SetState(s As PreviewState)
        _State = s
        RaiseEvent StateChanged(s)
    End Sub

    ' ---- the pipeline: yt-dlp (fetch) -> pipe -> ffplay (play) -------------------------
    Private Async Function StartPipelineAsync(pageUrl As String, startSeconds As Double, gen As Integer, ct As CancellationToken) As Task
        ' 1) yt-dlp writes the audio to its standard output
        Dim dlInfo As New ProcessStartInfo(_options.YtDlpPath) With {
            .UseShellExecute = False, .CreateNoWindow = True,
            .RedirectStandardOutput = True, .RedirectStandardError = True,
            .StandardErrorEncoding = Encoding.UTF8}
        dlInfo.Environment("PYTHONIOENCODING") = "utf-8"
        Dim common As New System.Collections.ObjectModel.Collection(Of String)
        DownloadService.AddCommonArgs(common, _options) ' login + JavaScript runtime, like downloads
        For Each a In common
            dlInfo.ArgumentList.Add(a)
        Next
        For Each a In BuildStreamArgs(pageUrl)
            dlInfo.ArgumentList.Add(a)
        Next

        Dim dlErrors As New StringBuilder()
        Dim dl As New Process With {.StartInfo = dlInfo}
        AddHandler dl.ErrorDataReceived, Sub(s, e)
                                             If e.Data IsNot Nothing Then
                                                 SyncLock dlErrors
                                                     dlErrors.AppendLine(e.Data)
                                                 End SyncLock
                                             End If
                                         End Sub
        dl.Start()
        dl.BeginErrorReadLine()
        _downloader = dl
        Dim source = dl.StandardOutput.BaseStream

        ' Wait for the first piece of audio (yt-dlp first has to look the song up)
        Dim first(65535) As Byte
        Dim firstCount As Integer
        Using reg = ct.Register(Sub()
                                    Try
                                        dl.Kill(True)
                                    Catch
                                    End Try
                                End Sub)
            firstCount = Await source.ReadAsync(first, 0, first.Length)
        End Using
        ct.ThrowIfCancellationRequested()
        If firstCount = 0 Then
            Try
                Await dl.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5))
            Catch
            End Try
            Dim text As String
            SyncLock dlErrors
                text = dlErrors.ToString()
            End SyncLock
            Throw New InvalidOperationException(FriendlyError(text, "No playable audio found."))
        End If
        If gen <> _generation Then Return

        ' 2) ffplay plays what comes in on its standard input
        Dim plInfo As New ProcessStartInfo(_ffplay) With {
            .UseShellExecute = False, .CreateNoWindow = True,
            .RedirectStandardInput = True, .RedirectStandardError = True,
            .StandardErrorEncoding = Encoding.UTF8}
        For Each a In BuildPlayArgs(startSeconds)
            plInfo.ArgumentList.Add(a)
        Next
        Dim plErrors As New StringBuilder()
        Dim pl As New Process With {.StartInfo = plInfo, .EnableRaisingEvents = True}
        AddHandler pl.ErrorDataReceived, Sub(s, e)
                                             If e.Data IsNot Nothing Then
                                                 SyncLock plErrors
                                                     plErrors.AppendLine(e.Data)
                                                 End SyncLock
                                             End If
                                         End Sub
        AddHandler pl.Exited, Sub(s, e) _ui.Post(Sub(state) OnPlayerExited(gen, dlErrors, plErrors), Nothing)
        pl.Start()
        pl.BeginErrorReadLine()
        _player = pl
        _clock.Restart()
        SetState(PreviewState.Playing)

        ' 3) Pump the audio from yt-dlp into ffplay (in the background)
        Dim target = pl.StandardInput.BaseStream
        Dim pump = Task.Run(Async Function()
                                Try
                                    Await target.WriteAsync(first, 0, firstCount)
                                    Dim buffer(65535) As Byte
                                    Do
                                        Dim n = Await source.ReadAsync(buffer, 0, buffer.Length)
                                        If n = 0 Then Exit Do
                                        Await target.WriteAsync(buffer, 0, n)
                                    Loop
                                Catch
                                    ' stopped / ffplay closed – nothing to do
                                Finally
                                    Try
                                        target.Close() ' end of input: ffplay plays the rest and quits (-autoexit)
                                    Catch
                                    End Try
                                End Try
                            End Function)
    End Function

    ''' <summary>ffplay ended by itself: end of the song, or an error.</summary>
    Private Sub OnPlayerExited(gen As Integer, dlErrors As StringBuilder, plErrors As StringBuilder)
        If gen <> _generation Then Return ' stopped on purpose / another song started
        Dim quick = _clock.Elapsed.TotalSeconds < 3
        _clock.Stop()
        KillProcesses()
        SetState(PreviewState.Idle)
        If Not quick Then Return
        Dim text As String
        SyncLock dlErrors
            text = dlErrors.ToString()
        End SyncLock
        If Not text.Contains("ERROR") Then
            SyncLock plErrors
                text = plErrors.ToString()
            End SyncLock
        End If
        If text.Trim() <> "" Then RaiseEvent PlaybackError(FriendlyError(text, "The song could not be played."))
    End Sub

    ''' <summary>A short, readable message from yt-dlp / ffplay error output.</summary>
    Public Shared Function FriendlyError(output As String, fallback As String) As String
        Dim lines = If(output, "").Split({vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries).Select(Function(l) l.Trim()).ToList()
        Dim err = lines.LastOrDefault(Function(l) l.StartsWith("ERROR", StringComparison.Ordinal))
        If err IsNot Nothing Then
            Dim hint = DownloadService.LoginHint(err)
            If hint <> "" Then Return hint
            ' "ERROR: [youtube] abc123: Video unavailable" -> "Video unavailable"
            Dim m = Text.RegularExpressions.Regex.Match(err, "^ERROR:\s*(?:\[[^\]]+\]\s*[^:\s]+:\s*)?(.*)$")
            Return If(m.Success AndAlso m.Groups(1).Value <> "", m.Groups(1).Value, err)
        End If
        Dim last = lines.LastOrDefault(Function(l) Not l.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        Return If(last, fallback)
    End Function

    ''' <summary>yt-dlp arguments that write one song's audio to standard output (nothing saved).</summary>
    Public Shared Function BuildStreamArgs(pageUrl As String) As List(Of String)
        Return New List(Of String) From {
            "-f", "bestaudio[ext=webm]/bestaudio/best", "-o", "-", "--no-playlist", "--no-part",
            "--quiet", "--no-warnings", "--no-progress", "--encoding", "utf-8", "--", pageUrl}
    End Function

    ''' <summary>ffplay arguments: read standard input, audio only, no window, quit at the end, skip to <paramref name="startSeconds"/>.</summary>
    Public Shared Function BuildPlayArgs(startSeconds As Double) As List(Of String)
        Dim args As New List(Of String) From {"-nodisp", "-autoexit", "-loglevel", "error", "-hide_banner"}
        If startSeconds > 0.5 Then
            ' A pipe can't be seeked: decode and drop everything before the position
            args.Add("-af")
            args.Add($"atrim=start={startSeconds.ToString("0.0", CultureInfo.InvariantCulture)},asetpts=PTS-STARTPTS")
        End If
        args.Add("-i")
        args.Add("pipe:0")
        Return args
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        StopPlayback(notify:=False)
    End Sub
End Class
