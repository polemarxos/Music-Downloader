Imports System.IO
Imports System.Net.Http
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>
''' Spotify playlists, albums and songs. Spotify's music can't be downloaded, so the app reads the list
''' of songs from Spotify's public embed page (no account or API key needed) and finds each song on
''' YouTube. The embed page lists at most 100 songs of a playlist.
''' </summary>
Public Module SpotifyReader

    Private ReadOnly LinkRx As New Regex(
        "^(?:https?://(?:open|play)\.spotify\.com/(?:intl-[a-z]{2}(?:-[a-z]{2})?/)?(?:embed/)?|spotify:)(playlist|album|track)[/:]([A-Za-z0-9]{10,40})",
        RegexOptions.IgnoreCase Or RegexOptions.Compiled)
    Private ReadOnly NextDataRx As New Regex("<script id=""__NEXT_DATA__"" type=""application/json"">(.*?)</script>",
                                             RegexOptions.Singleline Or RegexOptions.Compiled)
    Private ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(20)}

    Public Const PlaylistLimit As Integer = 100

    Public Function IsSpotifyLink(url As String) As Boolean
        Return LinkRx.IsMatch(If(url, "").Trim())
    End Function

    ''' <summary>("playlist" | "album" | "track", id) or Nothing.</summary>
    Public Function ParseLink(url As String) As (Kind As String, Id As String)?
        Dim m = LinkRx.Match(If(url, "").Trim())
        If Not m.Success Then Return Nothing
        Return (m.Groups(1).Value.ToLowerInvariant(), m.Groups(2).Value)
    End Function

    Public Async Function GetListAsync(url As String, ct As CancellationToken) As Task(Of MediaList)
        Dim link = ParseLink(url)
        If link Is Nothing Then Throw New ArgumentException("Not a Spotify playlist, album or song link.")
        Using req As New HttpRequestMessage(HttpMethod.Get, $"https://open.spotify.com/embed/{link.Value.Kind}/{link.Value.Id}")
            ' The embed page is only served to browsers
            req.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36")
            req.Headers.AcceptLanguage.ParseAdd("en")
            Using r = Await Http.SendAsync(req, ct)
                If r.StatusCode = Net.HttpStatusCode.NotFound Then Throw New InvalidOperationException("Spotify says this link doesn't exist (or the playlist is private).")
                r.EnsureSuccessStatusCode()
                Return ParseEmbedPage(Await r.Content.ReadAsStringAsync(ct))
            End Using
        End Using
    End Function

    ''' <summary>Reads the songs from the embed page. Entry.Url is the YouTube search for the song.</summary>
    Friend Function ParseEmbedPage(html As String) As MediaList
        Dim m = NextDataRx.Match(html)
        If Not m.Success Then Throw New InvalidDataException("Spotify's page has changed – the song list could not be read.")
        Using doc = JsonDocument.Parse(m.Groups(1).Value)
            Dim entity As JsonElement
            If Not TryPath(doc.RootElement, entity, "props", "pageProps", "state", "data", "entity") Then
                Throw New InvalidDataException("Spotify's page has no song list (private playlist?).")
            End If
            Dim kind = Str(entity, "type")
            Dim list As New MediaList With {.Title = If(Str(entity, "name") <> "", Str(entity, "name"), Str(entity, "title"))}
            Dim albumName = If(kind = "album", list.Title, "")
            Dim albumArtist = If(kind = "album", Str(entity, "subtitle"), "")
            Dim tracks As JsonElement
            If entity.TryGetProperty("trackList", tracks) AndAlso tracks.ValueKind = JsonValueKind.Array Then
                list.IsPlaylist = True
                Dim i = 0
                For Each t In tracks.EnumerateArray()
                    i += 1
                    Dim title = Str(t, "title")
                    If title = "" Then Continue For
                    Dim artists = Str(t, "subtitle").Replace(ChrW(160), " ")
                    list.Entries.Add(MakeEntry(i, Str(t, "uri"), title, If(artists <> "", artists, albumArtist), Num(t, "duration") / 1000.0))
                Next
            Else
                ' A single song: artists are a list
                Dim names As New List(Of String)
                Dim arr As JsonElement
                If entity.TryGetProperty("artists", arr) AndAlso arr.ValueKind = JsonValueKind.Array Then
                    names.AddRange(arr.EnumerateArray().Select(Function(a) Str(a, "name")).Where(Function(n) n <> ""))
                End If
                list.Entries.Add(MakeEntry(1, Str(entity, "uri"), Str(entity, "title"), String.Join(", ", names), Num(entity, "duration") / 1000.0))
            End If
            For Each e In list.Entries
                e.IeKey = "Spotify"
                If albumName <> "" Then e.Album = albumName
            Next
            Return list
        End Using
    End Function

    Private Function MakeEntry(index As Integer, uri As String, title As String, artists As String, durationS As Double) As MediaEntry
        Return New MediaEntry With {
            .Index = index,
            .Id = uri.Split(":"c).Last(),
            .Title = title,
            .Uploader = artists,
            .Duration = If(durationS > 0, durationS, -1),
            .Url = SearchFor(artists, title)}
    End Function

    ''' <summary>The YouTube search that finds the song: "First Artist - Title audio".</summary>
    Public Function SearchFor(artists As String, title As String) As String
        Dim first = OnlineInfo.CleanArtist(artists)
        Dim t = OnlineInfo.CleanTitle(title)
        ' "audio" prefers the album version (Official Audio / "Topic" uploads) over music videos with intros
        Return "ytsearch1:" & If(first <> "", first & " - ", "") & t & " audio"
    End Function

    ''' <summary>The details that go into the file name and tags.</summary>
    Public Function ToKnown(e As MediaEntry) As KnownSong
        Return New KnownSong With {
            .Artist = OnlineInfo.CleanArtist(e.Uploader),
            .Title = e.Title,
            .Album = e.Album,
            .Track = If(e.Album <> "", e.Index, 0),
            .DurationS = Math.Max(0, e.Duration)}
    End Function

    Private Function TryPath(root As JsonElement, ByRef result As JsonElement, ParamArray names As String()) As Boolean
        Dim cur = root
        For Each n In names
            If cur.ValueKind <> JsonValueKind.Object OrElse Not cur.TryGetProperty(n, cur) Then Return False
        Next
        result = cur
        Return cur.ValueKind = JsonValueKind.Object
    End Function

    Private Function Str(e As JsonElement, name As String) As String
        Dim v As JsonElement
        If e.ValueKind = JsonValueKind.Object AndAlso e.TryGetProperty(name, v) AndAlso v.ValueKind = JsonValueKind.String Then Return v.GetString()
        Return ""
    End Function

    Private Function Num(e As JsonElement, name As String) As Double
        Dim v As JsonElement
        If e.ValueKind = JsonValueKind.Object AndAlso e.TryGetProperty(name, v) AndAlso v.ValueKind = JsonValueKind.Number Then Return v.GetDouble()
        Return 0
    End Function
End Module
