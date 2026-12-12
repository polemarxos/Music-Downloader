Imports System.Diagnostics
Imports System.Text
Imports System.Threading

Public Module FormatHelper
    Public Function Bytes(value As Double) As String
        Dim units = {"B", "KB", "MB", "GB"}
        Dim i = 0
        While value >= 1024 AndAlso i < units.Length - 1
            value /= 1024
            i += 1
        End While
        Return If(i = 0, $"{value:0} {units(i)}", $"{value:0.0} {units(i)}")
    End Function

    Public Function Speed(bytesPerSec As Double) As String
        If bytesPerSec <= 0 Then Return ""
        Return Bytes(bytesPerSec) & "/s"
    End Function

    ' 1,2,3,5,7,8 -> "1-3,5,7-8" for yt-dlp --playlist-items (keeps the command short for big playlists)
    Public Function CompactRanges(indices As IEnumerable(Of Integer)) As String
        Dim sorted = indices.Distinct().OrderBy(Function(n) n).ToList()
        Dim parts As New List(Of String)
        Dim i = 0
        While i < sorted.Count
            Dim first = sorted(i)
            Dim last = first
            While i + 1 < sorted.Count AndAlso sorted(i + 1) = last + 1
                i += 1
                last = sorted(i)
            End While
            parts.Add(If(first = last, first.ToString(), $"{first}-{last}"))
            i += 1
        End While
        Return String.Join(",", parts)
    End Function

    Public Function Eta(seconds As Double) As String
        If seconds < 0 OrElse Double.IsNaN(seconds) Then Return ""
        Dim ts = TimeSpan.FromSeconds(Math.Round(seconds))
        If ts.TotalHours >= 1 Then Return $"{CInt(Math.Floor(ts.TotalHours))}:{ts.Minutes:00}:{ts.Seconds:00}"
        Return $"{ts.Minutes}:{ts.Seconds:00}"
    End Function
End Module

Public Module ProcessRunner
    ''' <summary>Runs a console tool hidden and returns stdout+stderr. Reads both streams concurrently (no deadlock).</summary>
    Public Async Function CaptureAsync(exe As String, args As IEnumerable(Of String), timeoutMs As Integer) As Task(Of String)
        Dim psi As New ProcessStartInfo(exe) With {
            .UseShellExecute = False,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .CreateNoWindow = True,
            .StandardOutputEncoding = Encoding.UTF8,
            .StandardErrorEncoding = Encoding.UTF8}
        For Each a In args
            psi.ArgumentList.Add(a)
        Next
        Using p As New Process With {.StartInfo = psi}
            p.Start()
            Dim outTask = p.StandardOutput.ReadToEndAsync()
            Dim errTask = p.StandardError.ReadToEndAsync()
            Using cts As New CancellationTokenSource(timeoutMs)
                Try
                    Await p.WaitForExitAsync(cts.Token)
                Catch ex As OperationCanceledException
                    Try
                        p.Kill(True)
                    Catch
                    End Try
                    Throw New TimeoutException($"{IO.Path.GetFileName(exe)} did not respond.")
                End Try
            End Using
            Return (Await outTask) & (Await errTask)
        End Using
    End Function

    Public Sub OpenInExplorer(path As String, Optional selectFile As Boolean = False)
        Try
            If selectFile AndAlso IO.File.Exists(path) Then
                Process.Start(New ProcessStartInfo("explorer.exe", $"/select,""{path}""") With {.UseShellExecute = True})
            ElseIf IO.Directory.Exists(path) Then
                Process.Start(New ProcessStartInfo(path) With {.UseShellExecute = True})
            ElseIf IO.File.Exists(path) Then
                Process.Start(New ProcessStartInfo("explorer.exe", $"/select,""{path}""") With {.UseShellExecute = True})
            End If
        Catch
        End Try
    End Sub

    Public Sub OpenFile(path As String)
        Try
            If IO.File.Exists(path) Then Process.Start(New ProcessStartInfo(path) With {.UseShellExecute = True})
        Catch
        End Try
    End Sub

    ''' <summary>Opens a web link in the default browser (http/https only).</summary>
    Public Sub OpenUrl(url As String)
        Try
            If url IsNot Nothing AndAlso (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) OrElse
                                          url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) Then
                Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
            End If
        Catch
        End Try
    End Sub
End Module
