Imports System.IO
Imports System.Net.Http
Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>
''' CHANGES.md, split into versions ("# Music Downloader 2.6.0" starts a section). The file is built into
''' the exe, so the app can show what changed after it updated itself; before installing an update the
''' new version's file is read from GitHub.
''' </summary>
Public Module Changelog

    Private ReadOnly HeaderRx As New Regex("^#\s+Music Downloader\s+v?(\d+(?:\.\d+){1,3})\s*$", RegexOptions.Multiline Or RegexOptions.Compiled)
    Private ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(15)}

    ''' <summary>(version, text) per section, newest first as written in the file.</summary>
    Public Function Parse(markdown As String) As List(Of (Version As String, Text As String))
        Dim result As New List(Of (Version As String, Text As String))
        If String.IsNullOrEmpty(markdown) Then Return result
        Dim md = markdown.Replace(vbCrLf, vbLf)
        Dim heads = HeaderRx.Matches(md)
        For i = 0 To heads.Count - 1
            Dim start = heads(i).Index + heads(i).Length
            Dim [end] = If(i + 1 < heads.Count, heads(i + 1).Index, md.Length)
            result.Add((heads(i).Groups(1).Value, md.Substring(start, [end] - start).Trim()))
        Next
        Return result
    End Function

    ''' <summary>The sections newer than <paramref name="fromVersion"/> up to and including <paramref name="toVersion"/>.</summary>
    Public Function Between(markdown As String, fromVersion As String, toVersion As String) As List(Of (Version As String, Text As String))
        Return Parse(markdown).Where(Function(s) (fromVersion = "" OrElse ToolsManager.CompareVersions(s.Version, fromVersion) > 0) AndAlso
                                                 (toVersion = "" OrElse ToolsManager.CompareVersions(s.Version, toVersion) <= 0)).ToList()
    End Function

    ''' <summary>The changelog built into this exe ("" in tests).</summary>
    Public Function Embedded() As String
        Try
            Using s = GetType(Changelog).Assembly.GetManifestResourceStream("CHANGES.md")
                If s Is Nothing Then Return ""
                Using r As New StreamReader(s)
                    Return r.ReadToEnd()
                End Using
            End Using
        Catch
            Return ""
        End Try
    End Function

    ''' <summary>The changelog of a release on GitHub, or "" when it can't be read.</summary>
    Public Async Function DownloadAsync(tag As String, ct As CancellationToken) As Task(Of String)
        Try
            Dim url = $"https://raw.githubusercontent.com/{AppUpdater.Repo}/{Uri.EscapeDataString(tag)}/Music%20Downloader/CHANGES.md"
            Return Await Http.GetStringAsync(url, ct)
        Catch ex As Exception When Not ct.IsCancellationRequested
            Return ""
        End Try
    End Function

    ''' <summary>Should "What's new" be shown at this start? (Not on the very first start.)</summary>
    Public Function ShouldShowAfterUpdate(lastRunVersion As String, currentVersion As String, settingsExisted As Boolean) As Boolean
        If Not settingsExisted Then Return False
        If lastRunVersion = "" Then Return True ' updated from a version that didn't remember this yet
        Return ToolsManager.CompareVersions(currentVersion, lastRunVersion) > 0
    End Function
End Module
