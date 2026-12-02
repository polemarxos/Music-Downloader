Imports System.Diagnostics
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading

''' <summary>
''' Self-update from GitHub Releases (repository must be public: no login is used).
''' Each release (tag "v2.1.0") carries two single-file exes, built by .github/workflows/build.yml:
'''   MusicDownloader.exe            – needs the .NET 10 Desktop Runtime
'''   MusicDownloader-standalone.exe – .NET included
''' The app downloads the exe of its own edition into the data folder's "update" folder; after the
''' app exits a small PowerShell script copies it over the running exe (whatever it is called) and
''' optionally restarts it. Leftovers are removed at the next start (CleanUp).
''' </summary>
Public Class AppUpdater
    Public Const Repo As String = "polemarxos/Music-Downloader"
    Public Const ExeAsset As String = "MusicDownloader.exe"
    Public Const StandaloneAsset As String = "MusicDownloader-standalone.exe"
    Public Shared ReadOnly ReleasesPage As String = $"https://github.com/{Repo}/releases"

    Public Shared ReadOnly Property CurrentVersion As String =
        Assembly.GetExecutingAssembly().GetName().Version.ToString(3)

    Private Shared ReadOnly UpdateRoot As String = Path.Combine(AppSettings.DataFolder, "update")

    ''' <summary>
    ''' True for the standalone edition: its .NET runtime is inside the app, so the runtime
    ''' directory is the app's own folder instead of the shared "dotnet\shared" folder.
    ''' </summary>
    Public Shared ReadOnly Property IsStandalone As Boolean
        Get
            Try
                Dim rt = Path.GetFullPath(RuntimeEnvironment.GetRuntimeDirectory()).TrimEnd(Path.DirectorySeparatorChar)
                Dim app = Path.GetFullPath(AppContext.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)
                Return String.Equals(rt, app, StringComparison.OrdinalIgnoreCase)
            Catch
                Return True ' safest choice: the standalone exe runs everywhere
            End Try
        End Get
    End Property

    ''' <summary>Assets to try, own edition first. The standalone exe works on every PC, so it is the fallback.</summary>
    Public Shared Function AssetCandidates(standalone As Boolean) As String()
        Return If(standalone, {StandaloneAsset}, {ExeAsset, StandaloneAsset})
    End Function

    ''' <summary>Latest release tag (e.g. "v2.1.0"), or "" when the repo has no release yet.</summary>
    Public Async Function GetLatestTagAsync(ct As CancellationToken) As Task(Of String)
        Try
            Return Await ToolsManager.GetGitHubLatestTagAsync($"https://github.com/{Repo}/releases/latest", Repo, ct)
        Catch ex As Net.Http.HttpRequestException When ex.StatusCode = Net.HttpStatusCode.NotFound
            Return "" ' no releases published yet
        End Try
    End Function

    Public Shared Function IsNewer(tag As String) As Boolean
        Return tag <> "" AndAlso ToolsManager.CompareVersions(tag.TrimStart("v"c, "V"c), CurrentVersion) > 0
    End Function

    ''' <summary>True when we may replace the exe (not e.g. in Program Files without admin).</summary>
    Public Shared Function CanWriteAppFolder() As Boolean
        Return AppSettings.IsWritable(AppContext.BaseDirectory)
    End Function

    ''' <summary>Downloads the new exe; returns its path in the update folder.</summary>
    Public Async Function DownloadAndStageAsync(tag As String, progress As IProgress(Of ToolProgress), ct As CancellationToken) As Task(Of String)
        Dim version = tag.TrimStart("v"c, "V"c)
        Dim target = Path.Combine(UpdateRoot, "v" & version)
        If Directory.Exists(target) Then Directory.Delete(target, True)
        Directory.CreateDirectory(target)
        Dim staged = Path.Combine(target, "new.exe")

        Dim lastError As Exception = Nothing
        For Each asset In AssetCandidates(IsStandalone)
            Dim url = $"https://github.com/{Repo}/releases/download/{Uri.EscapeDataString(tag)}/{asset}"
            Try
                Await ToolsManager.DownloadFileAsync(url, staged, "Music Downloader " & version, progress, ct)
                lastError = Nothing
                Exit For
            Catch ex As Net.Http.HttpRequestException When ex.StatusCode = Net.HttpStatusCode.NotFound
                lastError = ex ' this release has no such file – try the next one
            End Try
        Next
        If lastError IsNot Nothing Then Throw New InvalidDataException($"Release {tag} has no Music Downloader exe.", lastError)

        ' Must look like a Windows program ("MZ") of a sensible size
        Dim head(1) As Byte
        Using fs = File.OpenRead(staged)
            If fs.Length < 1_000_000 OrElse fs.Read(head, 0, 2) <> 2 OrElse head(0) <> AscW("M"c) OrElse head(1) <> AscW("Z"c) Then
                Throw New InvalidDataException("The downloaded update is not a valid program.")
            End If
        End Using
        Return staged
    End Function

    ''' <summary>Starts the hidden script that waits for this process to exit, replaces the exe and (optionally) restarts.</summary>
    Public Shared Sub ScheduleInstall(stagedExe As String, restart As Boolean)
        Dim script = Path.Combine(UpdateRoot, "apply-update.ps1")
        Dim ps As New StringBuilder()
        ps.AppendLine("param([int]$ProcId, [string]$Src, [string]$Dest, [string]$Exe, [int]$Restart)")
        ps.AppendLine("$ErrorActionPreference = 'Stop'")
        ps.AppendLine("try { Wait-Process -Id $ProcId -Timeout 120 } catch { }")
        ps.AppendLine("Start-Sleep -Milliseconds 400")
        ps.AppendLine("for ($i = 0; $i -lt 15; $i++) {")
        ps.AppendLine("  try { Copy-Item -LiteralPath $Src -Destination $Exe -Force; break }")
        ps.AppendLine("  catch { Start-Sleep -Seconds 1 }")
        ps.AppendLine("}")
        ' Files of the old multi-file version (2.0.0) that the one-file exe doesn't use
        ps.AppendLine("foreach ($n in @('Music Downloader.dll','Music Downloader.deps.json','Music Downloader.runtimeconfig.json','TagLibSharp.dll')) {")
        ps.AppendLine("  $p = Join-Path $Dest $n; if (Test-Path -LiteralPath $p) { try { Remove-Item -LiteralPath $p -Force } catch { } }")
        ps.AppendLine("}")
        ps.AppendLine("if ($Restart -eq 1) { Start-Process -FilePath $Exe -WorkingDirectory $Dest }")
        ps.AppendLine("try { Remove-Item -LiteralPath $MyInvocation.MyCommand.Path -Force } catch { }")
        ' UTF-8 with BOM so PowerShell 5 reads non-English paths correctly
        File.WriteAllText(script, ps.ToString(), New UTF8Encoding(True))

        Dim psi As New ProcessStartInfo("powershell.exe") With {.UseShellExecute = False, .CreateNoWindow = True}
        For Each a In {"-NoProfile", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-File", script,
                       "-ProcId", Environment.ProcessId.ToString(),
                       "-Src", stagedExe,
                       "-Dest", AppContext.BaseDirectory.TrimEnd("\"c),
                       "-Exe", Environment.ProcessPath,
                       "-Restart", If(restart, "1", "0")}
            psi.ArgumentList.Add(a)
        Next
        Process.Start(psi)
    End Sub

    ''' <summary>
    ''' The one-file exe carries everything inside. After updating from the old multi-file version (2.0.0)
    ''' its .dll/.json files are still next to the exe; remove them so nothing stale is left.
    ''' </summary>
    Private Shared Sub RemoveLeftoversOfMultiFileVersion()
        ' Assembly.Location is empty only when running as a single-file app
#Disable Warning IL3000
        If Not String.IsNullOrEmpty(GetType(AppUpdater).Assembly.Location) Then Return
#Enable Warning IL3000
        Dim names As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "Music Downloader.dll", "Music Downloader.deps.json", "Music Downloader.runtimeconfig.json", "TagLibSharp.dll"}
        Dim exeName = Path.GetFileNameWithoutExtension(If(Environment.ProcessPath, "Music Downloader"))
        names.Add($"{exeName}.dll")
        names.Add($"{exeName}.deps.json")
        names.Add($"{exeName}.runtimeconfig.json")
        For Each name In names
            Try
                Dim f = Path.Combine(AppContext.BaseDirectory, name)
                If File.Exists(f) Then File.Delete(f)
            Catch
            End Try
        Next
    End Sub

    ''' <summary>Removes leftovers of earlier updates (call at start-up).</summary>
    Public Shared Sub CleanUp()
        RemoveLeftoversOfMultiFileVersion()
        Try
            If Directory.Exists(UpdateRoot) Then
                For Each d In Directory.GetDirectories(UpdateRoot)
                    Try
                        Directory.Delete(d, True)
                    Catch
                    End Try
                Next
            End If
        Catch
        End Try
    End Sub
End Class
