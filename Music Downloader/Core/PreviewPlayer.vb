Imports System.Diagnostics
Imports System.Globalization
Imports System.Text
Imports System.Threading

Public Enum PreviewState
    Idle
    Loading
    Playing
End Enum

''' <summary>
''' Listen to a song before downloading it: yt-dlp finds the audio stream (no download),
''' ffplay (part of ffmpeg) plays it without a window. Seeking restarts ffplay at the new position.
''' Events are raised on the thread that created the player (the UI thread).
''' </summary>
Public Class PreviewPlayer
    Implements IDisposable

    Public Event StateChanged(state As PreviewState)
    Public Event PlaybackError(message As String)

    Private ReadOnly _ui As SynchronizationContext
    Private ReadOnly _options As DownloadOptions
    Private ReadOnly _ffplay As String
    Private ReadOnly _streams As New Dictionary(Of String, (Url As String, Fetched As DateTime))
    Private _process As Process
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
            Return IO.File.Exists(_ffplay) AndAlso IO.File.Exists(_options?.YtDlpPath)
        End Get
    End Property

    ''' <summary>Seconds played (approximate: counted from when ffplay started).</summary>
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
        Dim ct = _cts.Token
        Try
            Dim stream = Await GetStreamUrlAsync(entry.Url, ct)
            If gen <> _generation OrElse ct.IsCancellationRequested Then Return
            StartFfplay(stream, _startAt, gen)
        Catch ex As OperationCanceledException
        Catch ex As Exception
            If gen <> _generation Then Return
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
        KillProcess()
        _clock.Reset()
        If notify AndAlso State <> PreviewState.Idle Then SetState(PreviewState.Idle)
    End Sub

    Private Sub KillProcess()
        Dim p = _process
        _process = Nothing
        If p Is Nothing Then Return
        Try
            If Not p.HasExited Then p.Kill(entireProcessTree:=True)
        Catch
        End Try
        p.Dispose()
    End Sub

    Private Sub SetState(s As PreviewState)
        _State = s
        RaiseEvent StateChanged(s)
    End Sub

    ' ---- stream address (cached: YouTube's addresses stay valid for hours) ----------------
    Private Async Function GetStreamUrlAsync(pageUrl As String, ct As CancellationToken) As Task(Of String)
        Dim cached As (Url As String, Fetched As DateTime) = Nothing
        If _streams.TryGetValue(pageUrl, cached) AndAlso DateTime.UtcNow - cached.Fetched < TimeSpan.FromHours(2) Then Return cached.Url

        Dim psi As New ProcessStartInfo(_options.YtDlpPath) With {
            .UseShellExecute = False, .RedirectStandardOutput = True, .RedirectStandardError = True,
            .CreateNoWindow = True, .StandardOutputEncoding = Encoding.UTF8, .StandardErrorEncoding = Encoding.UTF8}
        For Each a In BuildResolveArgs(pageUrl)
            psi.ArgumentList.Add(a)
        Next
        ' login + JavaScript runtime, like downloads (inserted before "--" and the link)
        Dim common As New System.Collections.ObjectModel.Collection(Of String)
        DownloadService.AddCommonArgs(common, _options)
        For i = common.Count - 1 To 0 Step -1
            psi.ArgumentList.Insert(0, common(i))
        Next

        Using p As New Process With {.StartInfo = psi}
            p.Start()
            Dim outTask = p.StandardOutput.ReadToEndAsync()
            Dim errTask = p.StandardError.ReadToEndAsync()
            Using reg = ct.Register(Sub()
                                        Try
                                            p.Kill(True)
                                        Catch
                                        End Try
                                    End Sub)
                Await p.WaitForExitAsync(ct)
            End Using
            Dim url = (Await outTask).Split({vbLf}, StringSplitOptions.RemoveEmptyEntries).
                      Select(Function(l) l.Trim()).FirstOrDefault(Function(l) l.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            If url Is Nothing Then
                Dim err = (Await errTask).Split({vbLf}, StringSplitOptions.RemoveEmptyEntries).LastOrDefault(Function(l) l.StartsWith("ERROR"))
                Dim hint = DownloadService.LoginHint(If(err, ""))
                Throw New InvalidOperationException(If(hint <> "", hint, If(err?.Replace("ERROR: ", ""), "No playable audio found.")))
            End If
            _streams(pageUrl) = (url, DateTime.UtcNow)
            Return url
        End Using
    End Function

    ''' <summary>yt-dlp arguments that print the audio stream address of one song (no download).</summary>
    Public Shared Function BuildResolveArgs(pageUrl As String) As List(Of String)
        Return New List(Of String) From {
            "-f", "bestaudio/best", "--get-url", "--no-playlist", "--no-warnings", "--encoding", "utf-8", "--", pageUrl}
    End Function

    ''' <summary>ffplay arguments: audio only, no window, quit at the end, start at <paramref name="startSeconds"/>.</summary>
    Public Shared Function BuildPlayArgs(streamUrl As String, startSeconds As Double) As List(Of String)
        Dim args As New List(Of String) From {"-nodisp", "-autoexit", "-loglevel", "error", "-hide_banner"}
        If startSeconds > 0.5 Then
            args.Add("-ss")
            args.Add(startSeconds.ToString("0.0", CultureInfo.InvariantCulture))
        End If
        args.Add("-i")
        args.Add(streamUrl)
        Return args
    End Function

    Private Sub StartFfplay(streamUrl As String, startSeconds As Double, gen As Integer)
        Dim psi As New ProcessStartInfo(_ffplay) With {
            .UseShellExecute = False, .CreateNoWindow = True,
            .RedirectStandardError = True, .StandardErrorEncoding = Encoding.UTF8}
        For Each a In BuildPlayArgs(streamUrl, startSeconds)
            psi.ArgumentList.Add(a)
        Next
        Dim p As New Process With {.StartInfo = psi, .EnableRaisingEvents = True}
        Dim errors As New StringBuilder()
        AddHandler p.ErrorDataReceived, Sub(s, e)
                                            If e.Data IsNot Nothing Then
                                                SyncLock errors
                                                    errors.AppendLine(e.Data)
                                                End SyncLock
                                            End If
                                        End Sub
        AddHandler p.Exited, Sub(s, e)
                                 ' Finished by itself (end of song or error) – not by Stop / a new song
                                 _ui.Post(Sub(state)
                                              If gen <> _generation Then Return
                                              Dim failedFast = _clock.Elapsed.TotalSeconds < 2
                                              _clock.Stop()
                                              _process = Nothing
                                              SetState(PreviewState.Idle)
                                              Dim msg As String
                                              SyncLock errors
                                                  msg = errors.ToString().Trim()
                                              End SyncLock
                                              If failedFast AndAlso msg <> "" Then
                                                  _streams.Remove(Current?.Url) ' address may be stale
                                                  RaiseEvent PlaybackError(msg.Split({vbLf}, StringSplitOptions.RemoveEmptyEntries).Last())
                                              End If
                                          End Sub, Nothing)
                             End Sub
        p.Start()
        p.BeginErrorReadLine()
        _process = p
        _clock.Restart()
        SetState(PreviewState.Playing)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        StopPlayback(notify:=False)
    End Sub
End Class
