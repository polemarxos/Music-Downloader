Imports System.IO
Imports System.IO.Compression
Imports System.Net.Http
Imports System.Text.RegularExpressions
Imports System.Threading

Public Enum ToolKind
    YtDlp
    Ffmpeg
    Deno
End Enum

Public Class ToolInfo
    Public Property Kind As ToolKind
    Public Property Name As String
    Public Property InstalledVersion As String = ""
    Public Property LatestVersion As String = ""
    Public Property CheckError As String = ""

    Public ReadOnly Property IsInstalled As Boolean
        Get
            Return InstalledVersion <> ""
        End Get
    End Property

    Public ReadOnly Property UpdateAvailable As Boolean
        Get
            Return IsInstalled AndAlso InstalledVersion <> "unknown" AndAlso LatestVersion <> "" AndAlso
                   ToolsManager.CompareVersions(LatestVersion, InstalledVersion) > 0
        End Get
    End Property
End Class

Public Class ToolProgress
    Public Property Message As String
    Public Property Percent As Integer = -1   ' -1 = indeterminate
    Public Sub New(message As String, Optional percent As Integer = -1)
        Me.Message = message
        Me.Percent = percent
    End Sub
End Class

''' <summary>
''' Installs, version-checks and updates yt-dlp, ffmpeg/ffprobe and Deno
''' (Deno = JavaScript runtime that yt-dlp needs for full YouTube support).
''' Tools live in %LocalAppData%\MusicDownloader\tools.
''' </summary>
Public Class ToolsManager

    ' Unpackaged build: starts much faster than the self-extracting yt-dlp.exe (which unpacks itself on every run)
    Private Const YtDlpZipUrl As String = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp_win.zip"
    Private Const YtDlpLatestPage As String = "https://github.com/yt-dlp/yt-dlp/releases/latest"
    Private Const FfmpegZipUrl As String = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip"
    Private Const FfmpegVersionUrl As String = "https://www.gyan.dev/ffmpeg/builds/release-version"
    Private Const DenoZipUrl As String = "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip"
    Private Const DenoLatestPage As String = "https://github.com/denoland/deno/releases/latest"

    Private Shared ReadOnly Http As HttpClient = CreateClient(True)
    Private Shared ReadOnly HttpNoRedirect As HttpClient = CreateClient(False)

    ''' <summary>Preferred: "tools" next to the exe. Fallback (folder not writable): %LocalAppData%\MusicDownloader\tools.</summary>
    Public Shared ReadOnly Property AppToolsFolder As String = Path.Combine(AppContext.BaseDirectory, "tools")
    Public Shared ReadOnly Property FallbackToolsFolder As String = Path.Combine(AppSettings.LocalDataFolder, "tools")

    Public ReadOnly Property ToolsFolder As String
    Public ReadOnly Property UsingFallbackFolder As Boolean
    Public ReadOnly Property YtDlpPath As String
    ''' <summary>tools\yt-dlp: the unpackaged yt-dlp (yt-dlp.exe + _internal).</summary>
    Public ReadOnly Property YtDlpFolder As String
    Public ReadOnly Property FfmpegPath As String
    Public ReadOnly Property FfprobePath As String
    ''' <summary>ffmpeg's player – used to listen to songs before downloading.</summary>
    Public ReadOnly Property FfplayPath As String
    Public ReadOnly Property DenoPath As String

    Private Shared ReadOnly ToolFileNames As String() = {"ffmpeg.exe", "ffprobe.exe", "ffplay.exe", "deno.exe"}

    Public Sub New()
        If IsWritable(AppToolsFolder) Then
            ToolsFolder = AppToolsFolder
        Else
            ToolsFolder = FallbackToolsFolder
            UsingFallbackFolder = True
        End If
        YtDlpFolder = Path.Combine(ToolsFolder, "yt-dlp")
        YtDlpPath = Path.Combine(YtDlpFolder, "yt-dlp.exe")
        FfmpegPath = Path.Combine(ToolsFolder, "ffmpeg.exe")
        FfprobePath = Path.Combine(ToolsFolder, "ffprobe.exe")
        FfplayPath = Path.Combine(ToolsFolder, "ffplay.exe")
        DenoPath = Path.Combine(ToolsFolder, "deno.exe")
    End Sub

    ''' <summary>Creates the folder if needed and checks that files can be written in it.</summary>
    Private Shared Function IsWritable(folder As String) As Boolean
        Try
            Directory.CreateDirectory(folder)
            Dim probe = Path.Combine(folder, $".write-test-{Guid.NewGuid():N}")
            File.WriteAllText(probe, "x")
            File.Delete(probe)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Shared Function CreateClient(followRedirects As Boolean) As HttpClient
        Dim handler As New HttpClientHandler With {.AllowAutoRedirect = followRedirects}
        Dim c As New HttpClient(handler) With {.Timeout = TimeSpan.FromMinutes(30)}
        c.DefaultRequestHeaders.UserAgent.ParseAdd("MusicDownloader/2.0 (+Windows)")
        Return c
    End Function

    Public Function ToolPath(kind As ToolKind) As String
        Select Case kind
            Case ToolKind.YtDlp : Return YtDlpPath
            Case ToolKind.Ffmpeg : Return FfmpegPath
            Case Else : Return DenoPath
        End Select
    End Function

    Public Shared Function DisplayName(kind As ToolKind) As String
        Select Case kind
            Case ToolKind.YtDlp : Return "yt-dlp"
            Case ToolKind.Ffmpeg : Return "ffmpeg"
            Case Else : Return "Deno"
        End Select
    End Function

    Public Function IsPresent(kind As ToolKind) As Boolean
        If kind = ToolKind.Ffmpeg Then Return File.Exists(FfmpegPath) AndAlso File.Exists(FfprobePath) AndAlso File.Exists(FfplayPath)
        Return File.Exists(ToolPath(kind))
    End Function

    ''' <summary>
    ''' Copies tools that already exist in the other location into the folder in use,
    ''' so switching folders doesn't mean downloading ~100 MB again.
    ''' </summary>
    Public Sub MigrateOldTools()
        Try
            Dim other = If(UsingFallbackFolder, AppToolsFolder, FallbackToolsFolder)
            If String.Equals(Path.GetFullPath(other), Path.GetFullPath(ToolsFolder), StringComparison.OrdinalIgnoreCase) Then Return
            If Not Directory.Exists(other) Then Return
            Directory.CreateDirectory(ToolsFolder)
            For Each name In ToolFileNames
                Dim src = Path.Combine(other, name)
                Dim dst = Path.Combine(ToolsFolder, name)
                If File.Exists(src) AndAlso Not File.Exists(dst) Then File.Copy(src, dst)
            Next
        Catch
        End Try
    End Sub

    ' ===================================================================
    '  Installed versions
    ' ===================================================================
    Public Async Function GetInstalledVersionAsync(kind As ToolKind) As Task(Of String)
        If Not IsPresent(kind) Then Return ""
        Try
            Select Case kind
                Case ToolKind.YtDlp
                    Return (Await ProcessRunner.CaptureAsync(YtDlpPath, {"--version"}, 20000)).Trim()
                Case ToolKind.Ffmpeg
                    Dim o = Await ProcessRunner.CaptureAsync(FfmpegPath, {"-hide_banner", "-version"}, 20000)
                    Dim m = Regex.Match(o, "ffmpeg version n?(\d+(?:\.\d+)*)")
                    If m.Success Then Return m.Groups(1).Value
                    m = Regex.Match(o, "ffmpeg version (\S+)")
                    Return If(m.Success, m.Groups(1).Value, "unknown")
                Case Else
                    Dim o = Await ProcessRunner.CaptureAsync(DenoPath, {"--version"}, 20000)
                    Dim m = Regex.Match(o, "deno (\d+(?:\.\d+)*)")
                    Return If(m.Success, m.Groups(1).Value, "unknown")
            End Select
        Catch
            Return "unknown"
        End Try
    End Function

    ' ===================================================================
    '  Latest versions online
    ' ===================================================================
    Public Async Function GetLatestVersionAsync(kind As ToolKind, ct As CancellationToken) As Task(Of String)
        Select Case kind
            Case ToolKind.YtDlp
                Return Await GetGitHubLatestTagAsync(YtDlpLatestPage, "yt-dlp/yt-dlp", ct)
            Case ToolKind.Ffmpeg
                Dim s = Await Http.GetStringAsync(FfmpegVersionUrl, ct)
                Return s.Trim()
            Case Else
                Dim tag = Await GetGitHubLatestTagAsync(DenoLatestPage, "denoland/deno", ct)
                Return tag.TrimStart("v"c, "V"c)
        End Select
    End Function

    ''' <summary>Reads the tag from the /releases/latest redirect (no API rate limit), falls back to the API.</summary>
    Friend Shared Async Function GetGitHubLatestTagAsync(latestPage As String, repo As String, ct As CancellationToken) As Task(Of String)
        Try
            Using resp = Await HttpNoRedirect.GetAsync(latestPage, HttpCompletionOption.ResponseHeadersRead, ct)
                Dim loc = resp.Headers.Location
                If loc IsNot Nothing Then
                    Dim m = Regex.Match(loc.ToString(), "/releases/tag/([^/?#]+)")
                    If m.Success Then Return Uri.UnescapeDataString(m.Groups(1).Value)
                End If
            End Using
        Catch ex As OperationCanceledException When ct.IsCancellationRequested
            Throw
        Catch
        End Try

        Dim json = Await Http.GetStringAsync($"https://api.github.com/repos/{repo}/releases/latest", ct)
        Dim mt = Regex.Match(json, """tag_name""\s*:\s*""([^""]+)""")
        If Not mt.Success Then Throw New InvalidDataException("Could not read latest version from GitHub.")
        Return mt.Groups(1).Value
    End Function

    ''' <summary>Checks every tool. Never throws; errors are put in ToolInfo.CheckError.</summary>
    Public Async Function CheckAllAsync(checkOnline As Boolean, ct As CancellationToken) As Task(Of List(Of ToolInfo))
        Dim kinds = {ToolKind.YtDlp, ToolKind.Ffmpeg, ToolKind.Deno}
        Dim tasks = kinds.Select(Async Function(k)
                                     Dim info As New ToolInfo With {.Kind = k, .Name = DisplayName(k)}
                                     info.InstalledVersion = Await GetInstalledVersionAsync(k)
                                     If checkOnline Then
                                         Try
                                             info.LatestVersion = Await GetLatestVersionAsync(k, ct)
                                         Catch ex As Exception When Not ct.IsCancellationRequested
                                             info.CheckError = ex.Message
                                         End Try
                                     End If
                                     Return info
                                 End Function).ToList()
        Await Task.WhenAll(tasks)
        Return tasks.Select(Function(t) t.Result).ToList()
    End Function

    ' ===================================================================
    '  Install / update (always downloads to a temp file, then swaps)
    ' ===================================================================
    Public Async Function InstallAsync(kind As ToolKind, progress As IProgress(Of ToolProgress), ct As CancellationToken) As Task
        Directory.CreateDirectory(ToolsFolder)
        Dim name = DisplayName(kind)
        Select Case kind
            Case ToolKind.YtDlp
                Dim zip = Path.Combine(ToolsFolder, "yt-dlp.zip.download")
                Dim staging = YtDlpFolder & ".new"
                Await DownloadFileAsync(YtDlpZipUrl, zip, name, progress, ct)
                progress?.Report(New ToolProgress("Extracting yt-dlp..."))
                Try
                    If Directory.Exists(staging) Then Directory.Delete(staging, True)
                    Await Task.Run(Sub() ZipFile.ExtractToDirectory(zip, staging, True), ct)
                    ' The zip may hold the files directly or inside one folder
                    Dim exe = Directory.GetFiles(staging, "yt-dlp.exe", SearchOption.AllDirectories).FirstOrDefault()
                    If exe Is Nothing Then Throw New InvalidDataException("yt-dlp.exe not found in the downloaded archive.")
                    ' Sanity check: the new yt-dlp must run
                    Dim v = (Await ProcessRunner.CaptureAsync(exe, {"--version"}, 60000)).Trim()
                    If Not Regex.IsMatch(v, "^\d{4}\.\d") Then Throw New InvalidDataException("Downloaded yt-dlp did not run correctly.")
                    Dim root = Path.GetDirectoryName(exe)
                    If Directory.Exists(YtDlpFolder) Then Directory.Delete(YtDlpFolder, True)
                    Directory.Move(root, YtDlpFolder)
                Finally
                    SafeDelete(zip)
                    Try
                        If Directory.Exists(staging) Then Directory.Delete(staging, True)
                    Catch
                    End Try
                End Try
                SafeDelete(Path.Combine(ToolsFolder, "yt-dlp.exe")) ' the old self-extracting version

            Case ToolKind.Ffmpeg
                Dim zip = Path.Combine(ToolsFolder, "ffmpeg.zip.download")
                Await DownloadFileAsync(FfmpegZipUrl, zip, name, progress, ct)
                progress?.Report(New ToolProgress("Extracting ffmpeg..."))
                Await Task.Run(Sub() ExtractExes(zip, {"ffmpeg.exe", "ffprobe.exe", "ffplay.exe"}), ct)
                SafeDelete(zip)

            Case ToolKind.Deno
                Dim zip = Path.Combine(ToolsFolder, "deno.zip.download")
                Await DownloadFileAsync(DenoZipUrl, zip, name, progress, ct)
                progress?.Report(New ToolProgress("Extracting Deno..."))
                Await Task.Run(Sub() ExtractExes(zip, {"deno.exe"}), ct)
                SafeDelete(zip)
        End Select
        progress?.Report(New ToolProgress($"{name} installed.", 100))
    End Function

    ''' <summary>Extracts the named exes (from any folder inside the zip) via temp files, then swaps them in.</summary>
    Private Sub ExtractExes(zipPath As String, names As String())
        Dim staged As New List(Of (tmp As String, dest As String))
        Using archive = ZipFile.OpenRead(zipPath)
            For Each exeName In names
                Dim entry = archive.Entries.FirstOrDefault(
                    Function(e) e.Name.Equals(exeName, StringComparison.OrdinalIgnoreCase))
                If entry Is Nothing Then Throw New InvalidDataException($"{exeName} not found in the downloaded archive.")
                Dim dest = Path.Combine(ToolsFolder, exeName)
                Dim tmp = dest & ".new"
                entry.ExtractToFile(tmp, True)
                staged.Add((tmp, dest))
            Next
        End Using
        For Each s In staged
            File.Move(s.tmp, s.dest, True)
        Next
    End Sub

    Friend Shared Async Function DownloadFileAsync(url As String, dest As String, toolName As String,
                                                    progress As IProgress(Of ToolProgress), ct As CancellationToken) As Task
        Try
            Using resp = Await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct)
                resp.EnsureSuccessStatusCode()
                Dim total = resp.Content.Headers.ContentLength
                Using src = Await resp.Content.ReadAsStreamAsync(ct),
                      dst As New FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None, 81920, True)
                    Dim buffer(81919) As Byte
                    Dim read As Integer
                    Dim done As Long = 0
                    Dim lastPct = -1
                    Do
                        read = Await src.ReadAsync(buffer.AsMemory(0, buffer.Length), ct)
                        If read <= 0 Then Exit Do
                        Await dst.WriteAsync(buffer.AsMemory(0, read), ct)
                        done += read
                        If total.HasValue AndAlso total.Value > 0 Then
                            Dim pct = CInt(done * 100 \ total.Value)
                            If pct <> lastPct Then
                                lastPct = pct
                                progress?.Report(New ToolProgress(
                                    $"Downloading {toolName}: {pct}% ({FormatHelper.Bytes(done)} of {FormatHelper.Bytes(total.Value)})", pct))
                            End If
                        End If
                    Loop
                End Using
            End Using
        Catch
            SafeDelete(dest)
            Throw
        End Try
    End Function

    Private Shared Sub SafeDelete(p As String)
        Try
            If File.Exists(p) Then File.Delete(p)
        Catch
        End Try
    End Sub

    ''' <summary>Compares dotted numeric versions ("2025.11.12" vs "2025.10.22.1"). Returns sign.</summary>
    Public Shared Function CompareVersions(a As String, b As String) As Integer
        Dim pa = Regex.Matches(If(a, ""), "\d+").Select(Function(m) Long.Parse(m.Value)).ToArray()
        Dim pb = Regex.Matches(If(b, ""), "\d+").Select(Function(m) Long.Parse(m.Value)).ToArray()
        For i = 0 To Math.Max(pa.Length, pb.Length) - 1
            Dim x = If(i < pa.Length, pa(i), 0L)
            Dim y = If(i < pb.Length, pb(i), 0L)
            If x <> y Then Return x.CompareTo(y)
        Next
        Return 0
    End Function
End Class
