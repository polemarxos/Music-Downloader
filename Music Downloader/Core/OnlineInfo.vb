Imports System.Globalization
Imports System.Net.Http
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>Lyrics found on LRCLIB. Synced = LRC text with [mm:ss.xx] times (may be empty).</summary>
Public Class LyricsResult
    Public Property Synced As String = ""
    Public Property Plain As String = ""
    Public Property Instrumental As Boolean

    ''' <summary>What goes into the song's lyrics tag: synced lyrics when there are some (players that
    ''' understand LRC scroll along), otherwise the plain text.</summary>
    Public ReadOnly Property BestText As String
        Get
            Return If(Synced <> "", Synced, Plain)
        End Get
    End Property

    Public ReadOnly Property IsEmpty As Boolean
        Get
            Return Synced = "" AndAlso Plain = ""
        End Get
    End Property
End Class

''' <summary>Album information of a song from iTunes or MusicBrainz.</summary>
Public Class SongInfo
    Public Property Source As String = ""        ' "iTunes" / "MusicBrainz"
    Public Property Title As String = ""
    Public Property Artist As String = ""
    Public Property Album As String = ""
    Public Property AlbumArtist As String = ""
    Public Property Year As Integer
    Public Property Track As Integer
    Public Property TrackCount As Integer
    Public Property Disc As Integer
    Public Property DiscCount As Integer
    Public Property Genre As String = ""
    Public Property CoverUrl As String = ""
    Public Property DurationS As Double
End Class

''' <summary>
''' Free online look-ups, no account needed:
'''   lyrics – LRCLIB (lrclib.net), time-synced when available
'''   album, year, track number, genre, cover – iTunes Search, then MusicBrainz + Cover Art Archive
''' Every function returns Nothing when nothing trustworthy was found; network errors are thrown.
''' </summary>
Public Module OnlineInfo

    Private ReadOnly Http As HttpClient = CreateClient()
    ' MusicBrainz allows one request per second
    Private ReadOnly MbGate As New SemaphoreSlim(1, 1)
    Private _mbLast As DateTime = DateTime.MinValue

    Private Function CreateClient() As HttpClient
        Dim c As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(20)}
        c.DefaultRequestHeaders.UserAgent.ParseAdd($"MusicDownloader/{AppUpdater.CurrentVersion} (+https://github.com/polemarxos/Music-Downloader)")
        Return c
    End Function

    ' =====================================================================
    '  Lyrics (LRCLIB)
    ' =====================================================================
    Public Async Function FindLyricsAsync(artist As String, title As String, album As String, durationS As Double,
                                          ct As CancellationToken) As Task(Of LyricsResult)
        artist = CleanArtist(artist)
        title = CleanTitle(title)
        If title = "" Then Return Nothing
        ' 1) exact match (artist + title + duration ±2 s)
        If artist <> "" AndAlso durationS > 0 Then
            Dim url = "https://lrclib.net/api/get?artist_name=" & Esc(artist) & "&track_name=" & Esc(title) &
                      If(album <> "", "&album_name=" & Esc(album), "") & "&duration=" & CInt(Math.Round(durationS)).ToString(CultureInfo.InvariantCulture)
            Using r = Await Http.GetAsync(url, ct)
                If r.IsSuccessStatusCode Then
                    Dim hit = ParseLrclibItem(Await r.Content.ReadAsStringAsync(ct))
                    If hit IsNot Nothing Then Return hit
                ElseIf r.StatusCode <> Net.HttpStatusCode.NotFound Then
                    r.EnsureSuccessStatusCode()
                End If
            End Using
        End If
        ' 2) search, pick the best match
        Dim q = "https://lrclib.net/api/search?track_name=" & Esc(title) & If(artist <> "", "&artist_name=" & Esc(artist), "")
        Dim json = Await Http.GetStringAsync(q, ct)
        Return PickLrclib(json, artist, title, durationS)
    End Function

    Friend Function ParseLrclibItem(json As String) As LyricsResult
        Using doc = JsonDocument.Parse(json)
            Return ReadLrclib(doc.RootElement)
        End Using
    End Function

    Private Function ReadLrclib(e As JsonElement) As LyricsResult
        If e.ValueKind <> JsonValueKind.Object Then Return Nothing
        Dim res As New LyricsResult With {
            .Synced = Str(e, "syncedLyrics").Trim(),
            .Plain = Str(e, "plainLyrics").Trim(),
            .Instrumental = Bool(e, "instrumental")}
        If res.IsEmpty AndAlso Not res.Instrumental Then Return Nothing
        Return res
    End Function

    ''' <summary>Best LRCLIB search result: title must match, artist should match, duration within 4 s (when known).</summary>
    Friend Function PickLrclib(json As String, artist As String, title As String, durationS As Double) As LyricsResult
        Using doc = JsonDocument.Parse(json)
            If doc.RootElement.ValueKind <> JsonValueKind.Array Then Return Nothing
            Dim best As LyricsResult = Nothing
            Dim bestScore = Integer.MinValue
            For Each e In doc.RootElement.EnumerateArray()
                Dim score = MatchScore(artist, title, durationS, Str(e, "artistName"), Str(e, "trackName"), Num(e, "duration"), 4)
                If score < 0 Then Continue For
                Dim lyr = ReadLrclib(e)
                If lyr Is Nothing OrElse lyr.Instrumental Then Continue For
                If lyr.Synced <> "" Then score += 1
                If score > bestScore Then bestScore = score : best = lyr
            Next
            Return best
        End Using
    End Function

    ' =====================================================================
    '  Album info (iTunes, then MusicBrainz)
    ' =====================================================================
    Public Async Function FindSongInfoAsync(artist As String, title As String, durationS As Double,
                                            ct As CancellationToken) As Task(Of SongInfo)
        artist = CleanArtist(artist)
        title = CleanTitle(title)
        If title = "" Then Return Nothing
        Dim info As SongInfo = Nothing
        Dim url = "https://itunes.apple.com/search?media=music&entity=song&limit=15&term=" & Esc((artist & " " & title).Trim())
        For attempt = 1 To 2
            Dim failed = False
            Try
                info = PickItunes(Await Http.GetStringAsync(url, ct), artist, title, durationS)
            Catch ex As Exception When Not ct.IsCancellationRequested
                failed = True
            End Try
            If Not failed Then Exit For
            ' iTunes busy (it allows ~20 look-ups a minute) – wait a little, then MusicBrainz
            If attempt = 1 Then Await Task.Delay(2500, ct)
        Next
        If info IsNot Nothing Then Return info
        Return Await FindOnMusicBrainzAsync(artist, title, durationS, ct)
    End Function

    Friend Function PickItunes(json As String, artist As String, title As String, durationS As Double) As SongInfo
        Using doc = JsonDocument.Parse(json)
            Dim results As JsonElement
            If Not doc.RootElement.TryGetProperty("results", results) OrElse results.ValueKind <> JsonValueKind.Array Then Return Nothing
            Dim best As SongInfo = Nothing
            Dim bestScore = Integer.MinValue
            For Each e In results.EnumerateArray()
                If Str(e, "kind") <> "song" Then Continue For
                Dim dur = Num(e, "trackTimeMillis") / 1000.0
                Dim score = MatchScore(artist, title, durationS, Str(e, "artistName"), Str(e, "trackName"), dur, 5)
                If score < 0 Then Continue For
                Dim album = Str(e, "collectionName")
                ' The original album beats "Greatest Hits", "- Single" and compilations
                If Regex.IsMatch(album, "\b(hits|best of|collection|essentials|anthology|compilation|now that)\b", RegexOptions.IgnoreCase) Then score -= 2
                If Str(e, "collectionArtistName").Equals("Various Artists", StringComparison.OrdinalIgnoreCase) Then score -= 2
                If Regex.IsMatch(album, "\b(deluxe|expanded|anniversary|edition)\b", RegexOptions.IgnoreCase) Then score -= 1
                If score > bestScore Then
                    bestScore = score
                    best = New SongInfo With {
                        .Source = "iTunes",
                        .Title = Str(e, "trackName"),
                        .Artist = Str(e, "artistName"),
                        .Album = Regex.Replace(album, "\s+-\s+(Single|EP)$", "", RegexOptions.IgnoreCase),
                        .AlbumArtist = If(Str(e, "collectionArtistName") <> "", Str(e, "collectionArtistName"), Str(e, "artistName")),
                        .Year = YearOf(Str(e, "releaseDate")),
                        .Track = CInt(Num(e, "trackNumber")),
                        .TrackCount = CInt(Num(e, "trackCount")),
                        .Disc = CInt(Num(e, "discNumber")),
                        .DiscCount = CInt(Num(e, "discCount")),
                        .Genre = Str(e, "primaryGenreName"),
                        .CoverUrl = BigArtwork(Str(e, "artworkUrl100")),
                        .DurationS = dur}
                End If
            Next
            Return best
        End Using
    End Function

    ''' <summary>iTunes artwork URLs end in "100x100bb.jpg"; the same picture exists in large sizes.</summary>
    Friend Function BigArtwork(url As String) As String
        If url = "" Then Return ""
        Return Regex.Replace(url, "/\d+x\d+(bb)?\.(jpg|png)$", "/1200x1200bb.jpg")
    End Function

    Private Async Function FindOnMusicBrainzAsync(artist As String, title As String, durationS As Double,
                                                  ct As CancellationToken) As Task(Of SongInfo)
        Dim query = "recording:""" & title.Replace("""", "") & """" & If(artist <> "", " AND artist:""" & artist.Replace("""", "") & """", "") &
                    " AND status:official"
        Dim url = "https://musicbrainz.org/ws/2/recording?fmt=json&limit=10&query=" & Esc(query)
        Dim json = Await MusicBrainzGetAsync(url, ct)
        If json Is Nothing Then Return Nothing
        Dim info = PickMusicBrainz(json, artist, title, durationS)
        If info IsNot Nothing AndAlso info.CoverUrl <> "" Then
            ' Not every release has a cover at the Cover Art Archive
            Try
                Using req As New HttpRequestMessage(HttpMethod.Head, info.CoverUrl)
                    Using r = Await Http.SendAsync(req, ct)
                        If Not r.IsSuccessStatusCode Then info.CoverUrl = ""
                    End Using
                End Using
            Catch ex As Exception When Not ct.IsCancellationRequested
                info.CoverUrl = ""
            End Try
        End If
        Return info
    End Function

    Private Async Function MusicBrainzGetAsync(url As String, ct As CancellationToken) As Task(Of String)
        Await MbGate.WaitAsync(ct)
        Try
            For attempt = 1 To 2
                Dim wait = _mbLast.AddMilliseconds(1100) - DateTime.UtcNow
                If wait > TimeSpan.Zero Then Await Task.Delay(wait, ct)
                _mbLast = DateTime.UtcNow
                Using r = Await Http.GetAsync(url, ct)
                    If r.IsSuccessStatusCode Then Return Await r.Content.ReadAsStringAsync(ct)
                    If CInt(r.StatusCode) <> 503 Then Return Nothing
                End Using
                Await Task.Delay(1500, ct) ' busy – try once more
            Next
            Return Nothing
        Finally
            MbGate.Release()
        End Try
    End Function

    Friend Function PickMusicBrainz(json As String, artist As String, title As String, durationS As Double) As SongInfo
        Using doc = JsonDocument.Parse(json)
            Dim recs As JsonElement
            If Not doc.RootElement.TryGetProperty("recordings", recs) OrElse recs.ValueKind <> JsonValueKind.Array Then Return Nothing
            Dim best As SongInfo = Nothing
            Dim bestScore = Integer.MinValue
            For Each rec In recs.EnumerateArray()
                Dim recArtist = ArtistCredit(rec)
                Dim score = MatchScore(artist, title, durationS, recArtist, Str(rec, "title"), Num(rec, "length") / 1000.0, 5)
                If score < 0 Then Continue For
                Dim releases As JsonElement
                If Not rec.TryGetProperty("releases", releases) OrElse releases.ValueKind <> JsonValueKind.Array Then Continue For
                For Each rel In releases.EnumerateArray()
                    Dim relScore = score
                    Dim group As JsonElement
                    Dim primary = "", secondary As New List(Of String)
                    If rel.TryGetProperty("release-group", group) Then
                        primary = Str(group, "primary-type")
                        Dim sec As JsonElement
                        If group.TryGetProperty("secondary-types", sec) AndAlso sec.ValueKind = JsonValueKind.Array Then
                            secondary.AddRange(sec.EnumerateArray().Select(Function(x) x.GetString()))
                        End If
                    End If
                    If primary = "Album" Then relScore += 2
                    If secondary.Count > 0 Then relScore -= 3 ' compilation, live, soundtrack…
                    If Str(rel, "status") <> "" AndAlso Str(rel, "status") <> "Official" Then relScore -= 3
                    Dim year = YearOf(Str(rel, "date"))
                    If year = 0 Then relScore -= 1
                    ' Same score: the earliest release is the original album, not a reissue
                    If relScore < bestScore OrElse (relScore = bestScore AndAlso (year = 0 OrElse (best IsNot Nothing AndAlso best.Year > 0 AndAlso year >= best.Year))) Then Continue For
                    Dim track = 0, trackCount = 0
                    Dim media As JsonElement
                    If rel.TryGetProperty("media", media) AndAlso media.ValueKind = JsonValueKind.Array AndAlso media.GetArrayLength() > 0 Then
                        Dim m0 = media(0)
                        trackCount = CInt(Num(m0, "track-count"))
                        Dim tracks As JsonElement
                        If m0.TryGetProperty("track", tracks) AndAlso tracks.ValueKind = JsonValueKind.Array AndAlso tracks.GetArrayLength() > 0 Then
                            Integer.TryParse(Str(tracks(0), "number"), track)
                        End If
                    End If
                    bestScore = relScore
                    best = New SongInfo With {
                        .Source = "MusicBrainz",
                        .Title = Str(rec, "title"),
                        .Artist = recArtist,
                        .Album = Str(rel, "title"),
                        .AlbumArtist = recArtist,
                        .Year = year,
                        .Track = track,
                        .TrackCount = trackCount,
                        .CoverUrl = If(Str(rel, "id") <> "", $"https://coverartarchive.org/release/{Str(rel, "id")}/front-500", ""),
                        .DurationS = Num(rec, "length") / 1000.0}
                Next
            Next
            Return best
        End Using
    End Function

    Private Function ArtistCredit(rec As JsonElement) As String
        Dim ac As JsonElement
        If Not rec.TryGetProperty("artist-credit", ac) OrElse ac.ValueKind <> JsonValueKind.Array Then Return ""
        Dim sb As New Text.StringBuilder()
        For Each c In ac.EnumerateArray()
            sb.Append(Str(c, "name")).Append(Str(c, "joinphrase"))
        Next
        Return sb.ToString()
    End Function

    Public Async Function DownloadImageAsync(url As String, ct As CancellationToken) As Task(Of Byte())
        If url = "" Then Return Nothing
        Try
            Dim bytes = Await Http.GetByteArrayAsync(url, ct)
            Return If(bytes.Length > 1000, bytes, Nothing)
        Catch ex As HttpRequestException
            Return Nothing
        End Try
    End Function

    ' =====================================================================
    '  Matching
    ' =====================================================================
    ''' <summary>
    ''' -1 = not the same song. Otherwise higher is better. The title must match (ignoring "(Official Video)",
    ''' "feat. …" etc.). A different artist is only accepted when the length matches closely.
    ''' </summary>
    Friend Function MatchScore(wantArtist As String, wantTitle As String, wantDuration As Double,
                               artist As String, title As String, duration As Double, maxDiffS As Double) As Integer
        Dim wt = LibraryIndex.Normalize(CleanTitle(wantTitle))
        Dim t = LibraryIndex.Normalize(CleanTitle(title))
        If wt = "" OrElse t = "" Then Return -1
        Dim score = 0
        If t = wt Then
            score += 4
        ElseIf ContainsWords(t, wt) OrElse ContainsWords(wt, t) Then
            score += 1 ' "Song" vs "Song (Remastered 2011)" already handled by Normalize; this is a looser hit
        Else
            Return -1
        End If
        ' Versions are different recordings
        For Each word In {"remix", "live", "acoustic", "instrumental", "karaoke", "cover", "edit", "mix", "version", "demo"}
            If ContainsWords(t, word) <> ContainsWords(wt, word) Then Return -1
        Next

        Dim durationOk = wantDuration <= 0 OrElse duration <= 0 OrElse Math.Abs(wantDuration - duration) <= maxDiffS
        If wantDuration > 0 AndAlso duration > 0 Then
            If Math.Abs(wantDuration - duration) > Math.Max(maxDiffS * 3, 20) Then Return -1
            If Math.Abs(wantDuration - duration) <= maxDiffS Then score += 2
        End If

        Dim wa = LibraryIndex.Normalize(CleanArtist(wantArtist))
        Dim a = LibraryIndex.Normalize(CleanArtist(artist))
        If wa = "" Then
            score += 0
        ElseIf a = wa OrElse ContainsWords(a, wa) OrElse ContainsWords(wa, a) Then
            score += 3
        ElseIf ContainsWords(wt, a) Then
            score += 2 ' YouTube title "Artist - Song" with an unknown channel as artist
        ElseIf Not durationOk OrElse wantDuration <= 0 Then
            Return -1 ' wrong artist and nothing else to go by
        End If
        Return score
    End Function

    Private Function ContainsWords(text As String, words As String) As Boolean
        If text = "" OrElse words = "" Then Return False
        Return (" " & text & " ").Contains(" " & words & " ", StringComparison.Ordinal)
    End Function

    Private ReadOnly ChannelSuffix As New Regex("(?:\s*-\s*topic|\s*vevo|\s*official)\s*$", RegexOptions.IgnoreCase Or RegexOptions.Compiled)
    Private ReadOnly FeatPart As New Regex("\s*[\(\[]?\b(?:ft|feat|featuring)\b\.?\s.*$", RegexOptions.IgnoreCase Or RegexOptions.Compiled)
    Private ReadOnly JunkPart As New Regex("\s*[\(\[][^\)\]]*\b(?:official|video|audio|lyrics?|visuali[sz]er|hd|hq|4k|mv|clip)\b[^\)\]]*[\)\]]",
                                           RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    ''' <summary>"Eminem - Topic" -> "Eminem"; "Artist feat. X" -> "Artist"; first of "A, B &amp; C".</summary>
    Public Function CleanArtist(artist As String) As String
        Dim a = If(artist, "").Trim()
        ' "LinkinParkVEVO" -> "Linkin Park"
        If a.EndsWith("VEVO", StringComparison.Ordinal) AndAlso Not a.Contains(" "c) Then
            a = Regex.Replace(a.Substring(0, a.Length - 4), "(?<=[a-z])(?=[A-Z])", " ")
        End If
        a = ChannelSuffix.Replace(a, "")
        a = FeatPart.Replace(a, "")
        Dim parts = a.Split({","c, ";"c, "&"c, "×"c})
        Return parts(0).Trim()
    End Function

    ''' <summary>"Song (Official Video) [HD] feat. X" -> "Song".</summary>
    Public Function CleanTitle(title As String) As String
        Dim t = JunkPart.Replace(If(title, "").Trim(), "")
        t = FeatPart.Replace(t, "")
        Return t.Trim()
    End Function

    ''' <summary>When the title is still "Artist - Song", split it.</summary>
    Public Function SplitArtistTitle(artist As String, title As String) As (Artist As String, Title As String)
        Dim m = Regex.Match(If(title, ""), "^(.+?)\s+[-–—]\s+(.+)$")
        If m.Success Then
            Dim left = m.Groups(1).Value.Trim()
            Dim a = LibraryIndex.Normalize(CleanArtist(artist))
            Dim l = LibraryIndex.Normalize(CleanArtist(left))
            ' Only when the left part is the artist (or the artist is unknown / just a channel name),
            ' so "Song - Remastered 2011" stays one title.
            If a = "" OrElse ChannelSuffix.IsMatch(If(artist, "")) OrElse (l <> "" AndAlso (a = l OrElse ContainsWords(l, a) OrElse ContainsWords(a, l))) Then
                Return (left, m.Groups(2).Value.Trim())
            End If
        End If
        Return (If(artist, ""), If(title, ""))
    End Function

    ' =====================================================================
    '  JSON helpers
    ' =====================================================================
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

    Private Function Bool(e As JsonElement, name As String) As Boolean
        Dim v As JsonElement
        Return e.ValueKind = JsonValueKind.Object AndAlso e.TryGetProperty(name, v) AndAlso v.ValueKind = JsonValueKind.True
    End Function

    Private Function YearOf(dateText As String) As Integer
        Dim y As Integer
        If dateText IsNot Nothing AndAlso dateText.Length >= 4 AndAlso Integer.TryParse(dateText.Substring(0, 4), y) AndAlso y > 1800 Then Return y
        Return 0
    End Function

    Private Function Esc(s As String) As String
        Return Uri.EscapeDataString(If(s, ""))
    End Function
End Module
