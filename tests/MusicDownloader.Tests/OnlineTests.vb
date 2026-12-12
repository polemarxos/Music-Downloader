Imports Xunit

Public Class TemplateSearchTests
    Private Shared Function Opts(template As String, subfolder As Boolean) As DownloadOptions
        Return New DownloadOptions With {.FileNameTemplate = template, .PlaylistSubfolder = subfolder}
    End Function

    <Fact>
    Public Sub SongNameSearch_GetsNoFolderNamedAfterTheSearch()
        Assert.Equal("%(title)s.%(ext)s", DownloadService.OutputTemplate(Opts("Title", True), "ytsearch1:Daft Punk One More Time"))
    End Sub

    <Fact>
    Public Sub KnownSong_IsNamedFromItsDetails_InItsPlaylistFolder()
        Dim k As New KnownSong With {.Artist = "AC/DC", .Title = "100% Rock", .Track = 3}
        Assert.Equal("Rock Mix/AC_DC - 100%% Rock.%(ext)s", DownloadService.OutputTemplate(Opts("Artist - Title", True), "ytsearch1:x", k, "Rock Mix"))
        Assert.Equal("03 - 100%% Rock.%(ext)s", DownloadService.OutputTemplate(Opts("Number - Title", False), "ytsearch1:x", k, "Rock Mix"))
    End Sub
End Class

Public Class OnlineMatchTests
    <Theory>
    <InlineData("Eminem - Topic", "Eminem")>
    <InlineData("LinkinParkVEVO", "Linkin Park")>
    <InlineData("Don Toliver, Tame Impala, FKA twigs", "Don Toliver")>
    <InlineData("Calvin Harris feat. Rihanna", "Calvin Harris")>
    Public Sub CleanArtist(raw As String, expected As String)
        Assert.Equal(expected, OnlineInfo.CleanArtist(raw))
    End Sub

    <Fact>
    Public Sub SplitArtistTitle_OnlyWhenTheLeftPartIsTheArtist()
        Assert.Equal(("Adele", "Hello"), OnlineInfo.SplitArtistTitle("AdeleVEVO", "Adele - Hello"))
        Assert.Equal(("Adele", "Hello"), OnlineInfo.SplitArtistTitle("", "Adele - Hello"))
        Assert.Equal(("Queen", "Bohemian Rhapsody - Remastered 2011"), OnlineInfo.SplitArtistTitle("Queen", "Bohemian Rhapsody - Remastered 2011"))
    End Sub

    <Fact>
    Public Sub MatchScore_TitleMustMatch_VersionsDiffer()
        Assert.True(OnlineInfo.MatchScore("Eminem", "Mockingbird", 251, "Eminem", "Mockingbird", 250.8, 5) > 0)
        Assert.True(OnlineInfo.MatchScore("Eminem", "Mockingbird (Official Video)", 251, "Eminem", "Mockingbird", 250.8, 5) > 0)
        Assert.Equal(-1, OnlineInfo.MatchScore("Eminem", "Mockingbird", 251, "Eminem", "Mockingbird (Instrumental)", 252, 5))
        Assert.Equal(-1, OnlineInfo.MatchScore("Eminem", "Mockingbird", 251, "Eminem", "Stan", 251, 5))
        ' Same title by somebody else, different length
        Assert.Equal(-1, OnlineInfo.MatchScore("Eminem", "Mockingbird", 251, "Toby Keith", "Mockingbird", 209, 5))
    End Sub

    <Fact>
    Public Sub BigArtwork()
        Assert.Equal("https://x/a/1200x1200bb.jpg", OnlineInfo.BigArtwork("https://x/a/100x100bb.jpg"))
    End Sub

    <Fact>
    Public Sub PickItunes_OriginalAlbumBeatsHitsAndInstrumental()
        Dim json = "{""results"":[" &
            "{""kind"":""song"",""artistName"":""Eminem"",""trackName"":""Mockingbird"",""collectionName"":""Curtain Call: The Hits"",""trackTimeMillis"":250813,""releaseDate"":""2005-12-06T08:00:00Z"",""trackNumber"":15,""trackCount"":17,""artworkUrl100"":""https://a/100x100bb.jpg""}," &
            "{""kind"":""song"",""artistName"":""Eminem"",""trackName"":""Mockingbird (Instrumental)"",""collectionName"":""Mockingbird - Single"",""trackTimeMillis"":252720}," &
            "{""kind"":""song"",""artistName"":""Eminem"",""trackName"":""Mockingbird"",""collectionName"":""Encore"",""trackTimeMillis"":250760,""releaseDate"":""2004-11-12T08:00:00Z"",""trackNumber"":16,""trackCount"":20,""primaryGenreName"":""Hip-Hop/Rap"",""artworkUrl100"":""https://b/100x100bb.jpg""}]}"
        Dim info = OnlineInfo.PickItunes(json, "Eminem", "Mockingbird", 251)
        Assert.Equal("Encore", info.Album)
        Assert.Equal(2004, info.Year)
        Assert.Equal(16, info.Track)
        Assert.Equal("https://b/1200x1200bb.jpg", info.CoverUrl)
        Assert.Null(OnlineInfo.PickItunes(json, "Eminem", "Lose Yourself", 326))
    End Sub

    <Fact>
    Public Sub PickLrclib_PrefersSyncedAndRightLength()
        Dim json = "[" &
            "{""artistName"":""Eminem"",""trackName"":""Mockingbird"",""duration"":251,""plainLyrics"":""plain"",""syncedLyrics"":null}," &
            "{""artistName"":""Eminem"",""trackName"":""Mockingbird"",""duration"":251,""plainLyrics"":""plain2"",""syncedLyrics"":""[00:02.22] Yeah""}," &
            "{""artistName"":""Eminem"",""trackName"":""Mockingbird"",""duration"":400,""plainLyrics"":""long"",""syncedLyrics"":""[00:01.00] long""}]"
        Dim lyr = OnlineInfo.PickLrclib(json, "Eminem", "Mockingbird", 251)
        Assert.Equal("[00:02.22] Yeah", lyr.BestText)
        Assert.Null(OnlineInfo.PickLrclib(json, "Eminem", "Stan", 251))
    End Sub
End Class

Public Class SpotifyTests
    <Theory>
    <InlineData("https://open.spotify.com/playlist/37i9dQZF1DXcBWIGoYBM5M?si=abc", "playlist", "37i9dQZF1DXcBWIGoYBM5M")>
    <InlineData("https://open.spotify.com/intl-de/album/6PFPjumGRpZnBzqnDci6qJ", "album", "6PFPjumGRpZnBzqnDci6qJ")>
    <InlineData("spotify:track:0KZi2EIPlUGzm75Mcp9MGo", "track", "0KZi2EIPlUGzm75Mcp9MGo")>
    Public Sub ParseLink(url As String, kind As String, id As String)
        Dim l = SpotifyReader.ParseLink(url)
        Assert.True(l.HasValue)
        Assert.Equal(kind, l.Value.Kind)
        Assert.Equal(id, l.Value.Id)
    End Sub

    <Fact>
    Public Sub NotSpotify()
        Assert.False(SpotifyReader.IsSpotifyLink("https://www.youtube.com/watch?v=abc"))
        Assert.False(SpotifyReader.IsSpotifyLink("https://open.spotify.com/artist/123456789012"))
    End Sub

    <Fact>
    Public Sub ParseEmbedPage_Album()
        Dim data = "{""props"":{""pageProps"":{""state"":{""data"":{""entity"":{""type"":""album"",""name"":""Hybrid Theory"",""subtitle"":""Linkin Park"",""trackList"":[" &
                   "{""uri"":""spotify:track:aaa"",""title"":""Papercut"",""subtitle"":""Linkin Park"",""duration"":184915}," &
                   "{""uri"":""spotify:track:bbb"",""title"":""One Step Closer"",""subtitle"":""Linkin Park"",""duration"":157333}]}}}}}}"
        Dim html = "<html><script id=""__NEXT_DATA__"" type=""application/json"">" & data & "</script></html>"
        Dim list = SpotifyReader.ParseEmbedPage(html)
        Assert.Equal("Hybrid Theory", list.Title)
        Assert.Equal(2, list.Entries.Count)
        Assert.Equal("ytsearch1:Linkin Park - One Step Closer audio", list.Entries(1).Url)
        Dim k = SpotifyReader.ToKnown(list.Entries(1))
        Assert.Equal(("Linkin Park", "One Step Closer", "Hybrid Theory", 2), (k.Artist, k.Title, k.Album, k.Track))
    End Sub

    <Fact>
    Public Sub SearchFor_DropsFeaturing()
        Assert.Equal("ytsearch1:Don Toliver - VOGUE audio", SpotifyReader.SearchFor("Don Toliver, Tame Impala", "VOGUE (feat. Tame Impala & FKA Twigs)"))
    End Sub
End Class

Public Class ChangelogTests
    Private Const Md As String = "# Music Downloader 2.6.0" & vbLf & vbLf & "- **New** thing" & vbLf & vbLf &
                                 "# Music Downloader 2.5.1" & vbLf & "- fix" & vbLf &
                                 "# Music Downloader 2.5.0" & vbLf & "- older"

    <Fact>
    Public Sub Parse_SplitsByVersion()
        Dim s = Changelog.Parse(Md)
        Assert.Equal({"2.6.0", "2.5.1", "2.5.0"}, s.Select(Function(x) x.Version).ToArray())
        Assert.Equal("- **New** thing", s(0).Text)
    End Sub

    <Fact>
    Public Sub Between_OnlyNewerThanLastRun()
        Assert.Equal({"2.6.0", "2.5.1"}, Changelog.Between(Md, "2.5.0", "2.6.0").Select(Function(x) x.Version).ToArray())
        Assert.Equal({"2.5.1"}, Changelog.Between(Md, "2.5.0", "2.5.1").Select(Function(x) x.Version).ToArray())
    End Sub

    <Fact>
    Public Sub ShowAfterUpdate_NotOnFirstStart()
        Assert.False(Changelog.ShouldShowAfterUpdate("", "2.6.0", settingsExisted:=False))
        Assert.True(Changelog.ShouldShowAfterUpdate("", "2.6.0", settingsExisted:=True))
        Assert.True(Changelog.ShouldShowAfterUpdate("2.5.1", "2.6.0", True))
        Assert.False(Changelog.ShouldShowAfterUpdate("2.6.0", "2.6.0", True))
    End Sub

    <Fact>
    Public Sub RealChangelog_HasThisVersion()
        Dim md = IO.File.ReadAllText(IO.Path.Combine(RepoRoot(), "Music Downloader", "CHANGES.md"))
        Dim proj = IO.File.ReadAllText(IO.Path.Combine(RepoRoot(), "Music Downloader", "Music Downloader.vbproj"))
        Dim version = Text.RegularExpressions.Regex.Match(proj, "<Version>([^<]+)</Version>").Groups(1).Value
        Assert.Equal(version, Changelog.Parse(md)(0).Version)
    End Sub

    Private Shared Function RepoRoot() As String
        Dim d = New IO.DirectoryInfo(AppContext.BaseDirectory)
        While d IsNot Nothing AndAlso Not IO.Directory.Exists(IO.Path.Combine(d.FullName, "Music Downloader"))
            d = d.Parent
        End While
        Return d.FullName
    End Function
End Class

Public Class DuplicateTests
    <Theory>
    <InlineData("Eminem", "Mockingbird", "x.mp3", "eminem mockingbird")>
    <InlineData("Eminem - Topic", "Mockingbird (Official Video)", "x.mp3", "eminem mockingbird")>
    <InlineData("", "", "03 - Eminem - Mockingbird.m4a", "eminem mockingbird")>
    <InlineData("", "", "Eminem - Mockingbird (feat. X).opus", "eminem mockingbird")>
    Public Sub KeyOf(artist As String, title As String, file As String, expected As String)
        Assert.Equal(expected, DuplicateFinder.KeyOf(artist, title, file))
    End Sub

    <Fact>
    Public Sub FindGroups_SameSong_BestFirst_LengthsMustMatch()
        Dim files As New List(Of AudioFileInfo) From {
            New AudioFileInfo With {.Path = "a.mp3", .Key = "eminem mockingbird", .DurationS = 251, .BitrateKbps = 128, .SizeBytes = 4000000},
            New AudioFileInfo With {.Path = "b.m4a", .Key = "eminem mockingbird", .DurationS = 250, .BitrateKbps = 256, .SizeBytes = 8000000},
            New AudioFileInfo With {.Path = "c.flac", .Key = "eminem mockingbird", .DurationS = 251, .BitrateKbps = 900, .SizeBytes = 30000000},
            New AudioFileInfo With {.Path = "d.mp3", .Key = "eminem mockingbird", .DurationS = 420, .BitrateKbps = 320},
            New AudioFileInfo With {.Path = "e.mp3", .Key = "eminem stan", .DurationS = 404}}
        Dim groups = DuplicateFinder.FindGroups(files)
        Assert.Single(groups)
        Assert.Equal({"c.flac", "b.m4a", "a.mp3"}, groups(0).Select(Function(f) f.Path).ToArray())
    End Sub
End Class

Public Class PreviewSearchTests
    <Fact>
    Public Sub UnwrapSearchResult_KeepsJustTheSong()
        Dim list = "{""_type"":""playlist"",""id"":""Linkin Park - Papercut audio"",""entries"":[{""id"":""vjVkXlxsO8Q"",""title"":""Papercut"",""formats"":[]}]}"
        Assert.Equal("{""id"":""vjVkXlxsO8Q"",""title"":""Papercut"",""formats"":[]}", PreviewPlayer.UnwrapSearchResult(list))
        Dim song = "{""id"":""abc"",""title"":""Song""}"
        Assert.Equal(song, PreviewPlayer.UnwrapSearchResult(song))
        Assert.Equal("not json", PreviewPlayer.UnwrapSearchResult("not json"))
    End Sub
End Class
