Imports System.Diagnostics
Imports System.IO
Imports System.IO.Compression
Imports System.Reflection
Imports System.Text
Imports System.Threading

''' <summary>
''' Self-update from GitHub Releases.
''' A release (tag like "v2.0.1") must contain the asset <see cref="AssetName"/>: a zip of the published app folder.
''' The new files are staged in %LocalAppData%\MusicDownloader\update and copied over the app folder by a
''' small PowerShell script after the app has exited. Leftovers are removed at the next start (CleanUp).
''' </summary>
Public Class AppUpdater
    Public Const Repo As String = "polemarxos/Music-Downloader"
    Public Const AssetName As String = "MusicDownloader-win-x64.zip"
    Public Shared ReadOnly ReleasesPage As String = $"https://github.com/{Repo}/releases"

    Public Shared ReadOnly Property CurrentVersion As String =
        Assembly.GetExecutingAssembly().GetName().Version.ToString(3)

    Private Shared ReadOnly UpdateRoot As String = Path.Combine(AppSettings.DataFolder, "update")

    ''' <summary>Latest release tag (e.g. "v2.0.1"), or "" when the repo has no release yet.</summary>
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

    ''' <summary>True when we may replace files in the install folder (not e.g. Program Files without admin).</summary>
    Public Shared Function CanWriteAppFolder() As Boolean
        Try
            Dim probe = Path.Combine(AppContext.BaseDirectory, $".write-test-{Guid.NewGuid():N}")
            File.WriteAllText(probe, "x")
            File.Delete(probe)
            Return True
        Catch
            Return False
        End Try
    End Function

    ''' <summary>Downloads and unpacks the release; returns the folder that holds the new exe.</summary>
    Public Async Function DownloadAndStageAsync(tag As String, progress As IProgress(Of ToolProgress), ct As CancellationToken) As Task(Of String)
        Dim version = tag.TrimStart("v"c, "V"c)
        Directory.CreateDirectory(UpdateRoot)
        Dim zip = Path.Combine(UpdateRoot, "package.zip")
        Dim target = Path.Combine(UpdateRoot, "v" & version)
        If Directory.Exists(target) Then Directory.Delete(target, True)

        Dim url = $"https://github.com/{Repo}/releases/download/{Uri.EscapeDataString(tag)}/{AssetName}"
        Await ToolsManager.DownloadFileAsync(url, zip, "Music Downloader " & version, progress, ct)
        progress?.Report(New ToolProgress("Unpacking update…"))
        Await Task.Run(Sub() ZipFile.ExtractToDirectory(zip, target, True), ct)
        File.Delete(zip)

        ' The zip may contain the files directly or inside one folder
        Dim exeName = Path.GetFileName(Environment.ProcessPath)
        Dim exe = Directory.GetFiles(target, exeName, SearchOption.AllDirectories).FirstOrDefault()
        If exe Is Nothing Then Throw New InvalidDataException($"The update package does not contain {exeName}.")
        Return Path.GetDirectoryName(exe)
    End Function

    ''' <summary>Starts the hidden script that waits for this process to exit, copies the files and (optionally) restarts.</summary>
    Public Shared Sub ScheduleInstall(stagedFolder As String, restart As Boolean)
        Dim script = Path.Combine(UpdateRoot, "apply-update.ps1")
        Dim ps As New StringBuilder()
        ps.AppendLine("param([int]$ProcId, [string]$Src, [string]$Dest, [string]$Exe, [int]$Restart)")
        ps.AppendLine("$ErrorActionPreference = 'Stop'")
        ps.AppendLine("try { Wait-Process -Id $ProcId -Timeout 120 } catch { }")
        ps.AppendLine("Start-Sleep -Milliseconds 400")
        ps.AppendLine("for ($i = 0; $i -lt 15; $i++) {")
        ps.AppendLine("  try { Copy-Item -Path (Join-Path $Src '*') -Destination $Dest -Recurse -Force; break }")
        ps.AppendLine("  catch { Start-Sleep -Seconds 1 }")
        ps.AppendLine("}")
        ' Files of the old multi-file version that the one-file version doesn't use any more
        ps.AppendLine("foreach ($n in @('Music Downloader.dll','Music Downloader.deps.json','Music Downloader.runtimeconfig.json','TagLibSharp.dll')) {")
        ps.AppendLine("  if (-not (Test-Path -LiteralPath (Join-Path $Src $n))) { $p = Join-Path $Dest $n; if (Test-Path -LiteralPath $p) { try { Remove-Item -LiteralPath $p -Force } catch { } } }")
        ps.AppendLine("}")
        ps.AppendLine("if ($Restart -eq 1) { Start-Process -FilePath $Exe -WorkingDirectory $Dest }")
        ps.AppendLine("try { Remove-Item -LiteralPath $MyInvocation.MyCommand.Path -Force } catch { }")
        ' UTF-8 with BOM so PowerShell 5 reads non-English paths correctly
        File.WriteAllText(script, ps.ToString(), New UTF8Encoding(True))


        Dim psi As New ProcessStartInfo("powershell.exe") With {.UseShellExecute = False, .CreateNoWindow = True}
        For Each a In {"-NoProfile", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-File", script,
                       "-ProcId", Environment.ProcessId.ToString(),
                       "-Src", stagedFolder,
                       "-Dest", AppContext.BaseDirectory.TrimEnd("\"c),
                       "-Exe", Environment.ProcessPath,
                       "-Restart", If(restart, "1", "0")}
            psi.ArgumentList.Add(a)
        Next
        Process.Start(psi)
    End Sub

    ''' <summary>
    ''' The one-file build carries everything inside the exe. After updating from the old multi-file
    ''' version its .dll/.json files are still next to the exe; remove them so nothing stale is left.
    ''' </summary>
    Private Shared Sub RemoveLeftoversOfMultiFileVersion()
        ' Assembly.Location is empty only when running as a single-file app
#Disable Warning IL3000
        If Not String.IsNullOrEmpty(GetType(AppUpdater).Assembly.Location) Then Return
#Enable Warning IL3000
        Dim exeName = Path.GetFileNameWithoutExtension(If(Environment.ProcessPath, "Music Downloader"))
        For Each name In {$"{exeName}.dll", $"{exeName}.deps.json", $"{exeName}.runtimeconfig.json", "TagLibSharp.dll"}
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
