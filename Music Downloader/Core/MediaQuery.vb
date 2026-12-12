Imports System.Diagnostics
Imports System.Text
Imports System.Text.Json
Imports System.Threading

Public Class MediaEntry
    Public Property Index As Integer           ' 1-based position in the playlist (for --playlist-items)
    Public Property Id As String = ""
    Public Property IeKey As String = ""       ' extractor, e.g. "Youtube"
    Public Property Title As String = ""
    Public Property Url As String = ""
    Public Property Uploader As String = ""
    Public Property Duration As Double = -1
    Public Property ThumbnailUrl As String = ""
    Public Property Album As String = ""          ' Spotify albums

    Public ReadOnly Property DurationText As String
        Get
            Return If(Duration > 0, FormatHelper.Eta(Duration), "")
        End Get
    End Property
End Class

Public Class MediaList
    Public Property Title As String = ""
    Public Property IsPlaylist As Boolean
    Public Property Entries As New List(Of MediaEntry)
End Class

''' <summary>Fast look-ups with yt-dlp --flat-playlist: YouTube search and playlist contents (no downloading).</summary>
Public Class MediaQuery

    ''' <summary>Links that are (or contain) a playlist / album / channel.</summary>
    Public Shared Function LooksLikePlaylist(url As String) As Boolean
        Dim u = url.ToLowerInvariant()
        Return u.Contains("list=") OrElse u.Contains("/playlist") OrElse u.Contains("/sets/") OrElse
               u.Contains("/album/") OrElse u.Contains("/channel/") OrElse u.Contains("youtube.com/@") OrElse
               u.Contains("/videos") OrElse u.Contains("/likes") OrElse u.Contains("/discover/")
    End Function

    Public Async Function SearchAsync(query As String, count As Integer, o As DownloadOptions, ct As CancellationToken) As Task(Of MediaList)
        Return Await QueryAsync($"ytsearch{count}:{query}", o, ct)
    End Function

    ''' <summary>
    ''' Every result YouTube gives for the search (usually a few hundred). yt-dlp prints them only after
    ''' collecting all pages (~15 s), so show a first page with <see cref="SearchAsync"/> before this.
    ''' </summary>
    Public Async Function SearchAllAsync(query As String, o As DownloadOptions, ct As CancellationToken) As Task(Of MediaList)
        Return Await QueryAsync($"ytsearchall:{query}", o, ct)
    End Function

    ''' <summary>Entries whose id is not in <paramref name="seen"/> yet (adds them to it), in the original order.</summary>
    Public Shared Function OnlyNew(entries As IEnumerable(Of MediaEntry), seen As HashSet(Of String)) As List(Of MediaEntry)
        Dim result As New List(Of MediaEntry)
        For Each m In entries
            Dim key = If(m.Id <> "", m.Id, m.Url)
            If key = "" OrElse seen.Add(key) Then result.Add(m)
        Next
        Return result
    End Function

    Public Async Function GetListAsync(url As String, o As DownloadOptions, ct As CancellationToken) As Task(Of MediaList)
        Return Await QueryAsync(url, o, ct)
    End Function

    Private Async Function QueryAsync(target As String, o As DownloadOptions, ct As CancellationToken) As Task(Of MediaList)
        Dim psi As New ProcessStartInfo(o.YtDlpPath) With {
            .UseShellExecute = False, .RedirectStandardOutput = True, .RedirectStandardError = True,
            .CreateNoWindow = True, .StandardOutputEncoding = Encoding.UTF8, .StandardErrorEncoding = Encoding.UTF8}
        psi.Environment("PYTHONIOENCODING") = "utf-8"
        psi.Environment("PYTHONUTF8") = "1"
        For Each a In {"--flat-playlist", "-J", "--no-warnings", "--encoding", "utf-8"}
            psi.ArgumentList.Add(a)
        Next
        DownloadService.AddCommonArgs(psi.ArgumentList, o)
        psi.ArgumentList.Add("--")
        psi.ArgumentList.Add(target)

        Using p As New Process With {.StartInfo = psi}
            p.Start()
            Dim outTask = p.StandardOutput.ReadToEndAsync()
            Dim errTask = p.StandardError.ReadToEndAsync()
            Try
                Await p.WaitForExitAsync(ct)
            Catch ex As OperationCanceledException
                Try
                    p.Kill(True)
                Catch
                End Try
                Throw
            End Try
            Dim json = Await outTask
            Dim err = Await errTask
            If String.IsNullOrWhiteSpace(json) OrElse Not json.TrimStart().StartsWith("{") Then
                Dim line = err.Split({vbLf}, StringSplitOptions.RemoveEmptyEntries).LastOrDefault(Function(l) l.StartsWith("ERROR"))
                Dim hint = DownloadService.LoginHint(If(line, ""))
                Throw New InvalidOperationException(If(hint <> "", hint, If(line, "yt-dlp returned nothing.").Replace("ERROR: ", "")))
            End If
            Return Parse(json)
        End Using
    End Function

    Friend Shared Function Parse(json As String) As MediaList
        Dim result As New MediaList()
        Using doc = JsonDocument.Parse(json)
            Dim root = doc.RootElement
            result.Title = Str(root, "title")
            Dim entries As JsonElement
            If root.TryGetProperty("entries", entries) AndAlso entries.ValueKind = JsonValueKind.Array Then
                result.IsPlaylist = True
                Dim i = 0
                For Each e In entries.EnumerateArray()
                    i += 1
                    If e.ValueKind <> JsonValueKind.Object Then Continue For
                    result.Entries.Add(ToEntry(e, i))
                Next
            Else
                result.Entries.Add(ToEntry(root, 1))
            End If
        End Using
        Return result
    End Function

    Private Shared Function ToEntry(e As JsonElement, index As Integer) As MediaEntry
        Dim m As New MediaEntry With {
            .Index = index,
            .Id = Str(e, "id"),
            .IeKey = If(Str(e, "ie_key") <> "", Str(e, "ie_key"), Str(e, "extractor_key")),
            .Title = Str(e, "title"),
            .Url = If(Str(e, "webpage_url") <> "", Str(e, "webpage_url"), Str(e, "url")),
            .Uploader = If(Str(e, "channel") <> "", Str(e, "channel"), Str(e, "uploader"))}
        Dim d As JsonElement
        If e.TryGetProperty("duration", d) AndAlso d.ValueKind = JsonValueKind.Number Then m.Duration = d.GetDouble()
        If m.Title = "" Then m.Title = If(m.Url <> "", m.Url, $"Track {index}")

        ' YouTube has small, fast thumbnails under a fixed address
        If m.IeKey.Equals("Youtube", StringComparison.OrdinalIgnoreCase) AndAlso m.Id <> "" Then
            m.ThumbnailUrl = $"https://i.ytimg.com/vi/{m.Id}/mqdefault.jpg"
        Else
            Dim thumbs As JsonElement
            If e.TryGetProperty("thumbnails", thumbs) AndAlso thumbs.ValueKind = JsonValueKind.Array Then
                Dim best = ""
                For Each t In thumbs.EnumerateArray()
                    Dim u = Str(t, "url")
                    If u = "" Then Continue For
                    best = u
                    Dim w As JsonElement
                    If t.TryGetProperty("width", w) AndAlso w.ValueKind = JsonValueKind.Number AndAlso w.GetInt32() >= 200 Then Exit For
                Next
                m.ThumbnailUrl = best
            Else
                m.ThumbnailUrl = Str(e, "thumbnail")
            End If
        End If
        Return m
    End Function

    Private Shared Function Str(e As JsonElement, name As String) As String
        Dim v As JsonElement
        If e.ValueKind = JsonValueKind.Object AndAlso e.TryGetProperty(name, v) AndAlso v.ValueKind = JsonValueKind.String Then Return v.GetString()
        If e.ValueKind = JsonValueKind.Object AndAlso e.TryGetProperty(name, v) AndAlso v.ValueKind = JsonValueKind.Number Then Return v.GetRawText()
        Return ""
    End Function
End Class
