Imports Xunit

Public Class VersionTests
    <Theory>
    <InlineData("2.1.0", "2.0.1", 1)>
    <InlineData("2.0.10", "2.0.9", 1)>
    <InlineData("2026.11.23", "2026.11.23", 0)>
    <InlineData("2025.10.22.1", "2025.10.22", 1)>
    <InlineData("2.5.6", "2.10.0", -1)>
    <InlineData("v9.1", "8.0.1", 1)>
    Public Sub CompareVersions_ComparesNumerically(a As String, b As String, expected As Integer)
        Assert.Equal(expected, Math.Sign(ToolsManager.CompareVersions(a, b)))
    End Sub

    <Fact>
    Public Sub UnknownInstalledVersion_IsNeverAnUpdate()
        ' Otherwise an unreadable version would reinstall the tool on every start
        Dim info As New ToolInfo With {.InstalledVersion = "unknown", .LatestVersion = "9.1"}
        Assert.False(info.UpdateAvailable)
    End Sub

    <Fact>
    Public Sub NewerTool_IsAnUpdate()
        Dim info As New ToolInfo With {.InstalledVersion = "8.0.1", .LatestVersion = "9.1"}
        Assert.True(info.UpdateAvailable)
    End Sub

    <Fact>
    Public Sub AppUpdater_StandaloneOnlyDownloadsStandalone()
        ' A PC without .NET must never get the exe that needs .NET
        Assert.Equal({"MusicDownloader-standalone.exe"}, AppUpdater.AssetCandidates(True))
    End Sub

    <Fact>
    Public Sub AppUpdater_NormalEditionFallsBackToStandalone()
        Assert.Equal({"MusicDownloader.exe", "MusicDownloader-standalone.exe"}, AppUpdater.AssetCandidates(False))
    End Sub

    <Fact>
    Public Sub AppUpdater_IgnoresMissingOrOlderTags()
        Assert.False(AppUpdater.IsNewer(""))
        Assert.False(AppUpdater.IsNewer("v0.0.1"))
        Assert.True(AppUpdater.IsNewer("v999.0.0"))
    End Sub
End Class

Public Class TemplateTests
    Private Shared Function Opts(template As String, subfolder As Boolean) As DownloadOptions
        Return New DownloadOptions With {.FileNameTemplate = template, .PlaylistSubfolder = subfolder}
    End Function

    <Fact>
    Public Sub PlaylistFolder_UsesDotForSingleSongs()
        Assert.Equal("%(playlist_title|.)s/%(title)s.%(ext)s", DownloadService.OutputTemplate(Opts("Title", True)))
    End Sub

    <Fact>
    Public Sub NoPlaylistFolder()
        Assert.Equal("%(title)s.%(ext)s", DownloadService.OutputTemplate(Opts("Title", False)))
    End Sub

    <Fact>
    Public Sub ArtistTitle_PrefersCleanedTags()
        Dim t = DownloadService.OutputTemplate(Opts("Artist - Title", False))
        Assert.StartsWith("%(meta_artist,", t)
        Assert.Contains("%(meta_title,", t)
    End Sub

    <Theory>
    <InlineData("Best", "0")>
    <InlineData("High", "192K")>
    <InlineData("Medium", "128K")>
    <InlineData("Low", "64K")>
    Public Sub QualityArg_MapsNames(name As String, expected As String)
        Assert.Equal(expected, DownloadService.QualityArg(name))
    End Sub
End Class

Public Class LoginHintTests
    <Fact>
    Public Sub PersonalizedSoundCloudMix_ExplainsLogin()
        Dim line = "ERROR: [soundcloud:set] discover/sets/personalized-tracks::dfgweumrrl4y:554484609: Unable to download JSON metadata: HTTP Error 404: Not Found"
        Assert.Contains("personalized SoundCloud mix", DownloadService.LoginHint(line))
    End Sub

    <Fact>
    Public Sub AgeRestricted_ExplainsLogin()
        Assert.Contains("logged in", DownloadService.LoginHint("ERROR: [youtube] abc: Sign in to confirm your age"))
    End Sub

    <Fact>
    Public Sub NormalError_HasNoHint()
        Assert.Equal("", DownloadService.LoginHint("ERROR: [generic] x: HTTP Error 404: Not Found"))
    End Sub
End Class

Public Class PlaylistTests
    <Theory>
    <InlineData(New Integer() {1, 2, 3, 5, 7, 8}, "1-3,5,7-8")>
    <InlineData(New Integer() {4}, "4")>
    <InlineData(New Integer() {3, 1, 2, 2}, "1-3")>
    Public Sub CompactRanges_MakesShortRanges(indices As Integer(), expected As String)
        Assert.Equal(expected, FormatHelper.CompactRanges(indices))
    End Sub

    <Theory>
    <InlineData("https://www.youtube.com/playlist?list=PL123", True)>
    <InlineData("https://www.youtube.com/watch?v=abc&list=RD123", True)>
    <InlineData("https://soundcloud.com/user/sets/my-set", True)>
    <InlineData("https://www.youtube.com/@SomeChannel", True)>
    <InlineData("https://www.youtube.com/watch?v=abc", False)>
    <InlineData("ytsearch1:daft punk", False)>
    Public Sub LooksLikePlaylist(url As String, expected As Boolean)
        Assert.Equal(expected, MediaQuery.LooksLikePlaylist(url))
    End Sub

    <Fact>
    Public Sub Parse_FlatPlaylist()
        Dim json = "{""_type"":""playlist"",""title"":""My Mix"",""entries"":[" &
                   "{""id"":""kPa7bsKwL-c"",""ie_key"":""Youtube"",""title"":""Song A"",""url"":""https://www.youtube.com/watch?v=kPa7bsKwL-c"",""channel"":""Artist"",""duration"":215.0}," &
                   "{""id"":""XXYlFuWEuKI"",""ie_key"":""Youtube"",""title"":""Song B"",""url"":""https://www.youtube.com/watch?v=XXYlFuWEuKI""}]}"
        Dim list = MediaQuery.Parse(json)
        Assert.True(list.IsPlaylist)
        Assert.Equal("My Mix", list.Title)
        Assert.Equal(2, list.Entries.Count)
        Assert.Equal(1, list.Entries(0).Index)
        Assert.Equal(2, list.Entries(1).Index)
        Assert.Equal("Artist", list.Entries(0).Uploader)
        Assert.Equal("3:35", list.Entries(0).DurationText)
        Assert.Equal("https://i.ytimg.com/vi/kPa7bsKwL-c/mqdefault.jpg", list.Entries(0).ThumbnailUrl)
    End Sub

    <Fact>
    Public Sub Parse_SingleVideo_IsNotAPlaylist()
        Dim list = MediaQuery.Parse("{""id"":""abc"",""extractor_key"":""Youtube"",""title"":""One"",""webpage_url"":""https://www.youtube.com/watch?v=abc""}")
        Assert.False(list.IsPlaylist)
        Assert.Single(list.Entries)
    End Sub

    <Fact>
    Public Sub Parse_MissingTitle_GetsFallback()
        Dim list = MediaQuery.Parse("{""entries"":[{""id"":""123"",""ie_key"":""Soundcloud""}]}")
        Assert.Equal("Track 1", list.Entries(0).Title)
    End Sub

    <Fact>
    Public Sub ArchiveLine_MatchesYtDlpFormat()
        Assert.Equal("youtube kPa7bsKwL-c", DownloadArchive.LineFor("Youtube", "kPa7bsKwL-c"))
    End Sub
End Class

Public Class FormatTests
    <Theory>
    <InlineData(35.0, "0:35")>
    <InlineData(215.0, "3:35")>
    <InlineData(3725.0, "1:02:05")>
    <InlineData(-1.0, "")>
    Public Sub Eta(seconds As Double, expected As String)
        Assert.Equal(expected, FormatHelper.Eta(seconds))
    End Sub

    <Fact>
    Public Sub Speed_IsEmptyWhenUnknown()
        Assert.Equal("", FormatHelper.Speed(0))
        Assert.Equal("1.5 MB/s", FormatHelper.Speed(1.5 * 1024 * 1024))
    End Sub
End Class

Public Class SearchMergeTests
    <Fact>
    Public Sub OnlyNew_SkipsResultsAlreadyShown_AndKeepsOrder()
        Dim seen As New HashSet(Of String)
        Dim firstPage = {New MediaEntry With {.Id = "a"}, New MediaEntry With {.Id = "b"}}
        Assert.Equal(2, MediaQuery.OnlyNew(firstPage, seen).Count)

        Dim all = {New MediaEntry With {.Id = "a"}, New MediaEntry With {.Id = "b"},
                   New MediaEntry With {.Id = "c"}, New MediaEntry With {.Id = "d"}, New MediaEntry With {.Id = "c"}}
        Dim rest = MediaQuery.OnlyNew(all, seen)
        Assert.Equal({"c", "d"}, rest.Select(Function(m) m.Id).ToArray())
    End Sub
End Class

Public Class PreviewPlayerTests
    <Fact>
    Public Sub InfoArgs_LookUpOneSong_DownloadNothing()
        Dim a = PreviewPlayer.BuildInfoArgs("https://www.youtube.com/watch?v=abc")
        Assert.Equal("-J", a(0))
        Assert.Contains("--no-playlist", a)
        Assert.Equal(PreviewPlayer.PreviewFormat, a(a.IndexOf("-f") + 1))
        Assert.Equal("--", a(a.Count - 2))
        Assert.Equal("https://www.youtube.com/watch?v=abc", a.Last())
    End Sub

    <Fact>
    Public Sub StreamArgs_UseSavedLookup_WriteAudioToOutput()
        Dim a = PreviewPlayer.BuildStreamArgs("C:\Temp\song.json")
        Assert.Equal("C:\Temp\song.json", a(a.IndexOf("--load-info-json") + 1))
        Assert.Equal("-", a(a.IndexOf("-o") + 1))
        Assert.Contains("--no-part", a)
        Assert.Equal(PreviewPlayer.PreviewFormat, a(a.IndexOf("-f") + 1))
    End Sub

    <Fact>
    Public Sub PlayArgs_ReadPipe_NoWindow_QuitAtEnd()
        Dim a = PreviewPlayer.BuildPlayArgs(0)
        Assert.Contains("-nodisp", a)
        Assert.Contains("-autoexit", a)
        Assert.DoesNotContain("-af", a)
        Assert.Equal("pipe:0", a.Last())
    End Sub

    <Fact>
    Public Sub PlayArgs_Jump_SkipsWithAtrim_InvariantNumbers()
        Dim old = Globalization.CultureInfo.CurrentCulture
        Try
            Globalization.CultureInfo.CurrentCulture = New Globalization.CultureInfo("el-GR") ' comma as decimal separator
            Dim a = PreviewPlayer.BuildPlayArgs(83.25)
            Assert.Equal("atrim=start=83.3,asetpts=PTS-STARTPTS", a(a.IndexOf("-af") + 1))
        Finally
            Globalization.CultureInfo.CurrentCulture = old
        End Try
    End Sub

    <Theory>
    <InlineData("ERROR: [youtube] abc123: Video unavailable. This video is private", "Video unavailable. This video is private")>
    <InlineData("https://rr2---sn-x.googlevideo.com/videoplayback?expire=1: Server returned 403 Forbidden", "fallback")>
    <InlineData("", "fallback")>
    Public Sub FriendlyError_IsShortAndNeverJustAnAddress(output As String, expected As String)
        Assert.Equal(expected, PreviewPlayer.FriendlyError(output, "fallback"))
    End Sub
End Class

Public Class LibraryTests
    <Theory>
    <InlineData("Eminem - Love The Way You Lie (Official Video) ft. Rihanna", "eminem love the way you lie")>
    <InlineData("Eminem - Love The Way You Lie (feat. Rihanna)", "eminem love the way you lie")>
    <InlineData("Daft Punk - One More Time [HD]", "daft punk one more time")>
    <InlineData("Artist - Song (Remastered 2009)", "artist song")>
    <InlineData("Artist - Song (Live)", "artist song live")>
    <InlineData("Artist - Song (Remix)", "artist song remix")>
    <InlineData("Άλκηστις Πρωτοψάλτη - Θέλω Να Σε Δω (Official Audio)", "άλκηστις πρωτοψάλτη θέλω να σε δω")>
    <InlineData("Artist ⧸ Band - Song：Title", "artist band song title")>
    Public Sub Normalize_IgnoresVideoWords_KeepsVersions(text As String, expected As String)
        Assert.Equal(expected, LibraryIndex.Normalize(text))
    End Sub

    Private Shared Function MakeLibrary(ParamArray names As String()) As (Index As LibraryIndex, Folder As String)
        Dim folder = IO.Path.Combine(IO.Path.GetTempPath(), "md-lib-" & Guid.NewGuid().ToString("N"))
        IO.Directory.CreateDirectory(IO.Path.Combine(folder, "Sub"))
        For Each n In names
            IO.File.WriteAllText(IO.Path.Combine(folder, n), "x")
        Next
        Return (LibraryIndex.Build(folder), folder)
    End Function

    <Fact>
    Public Sub Find_MatchesSameSong_InSubFolders_ButNotOtherVersions()
        Dim lib1 = MakeLibrary("Eminem - Love The Way You Lie (feat. Rihanna).m4a", "Sub/Daft Punk - One More Time.mp3", "notes.txt")
        Try
            Assert.Equal(2, lib1.Index.Count) ' the .txt is not music
            Assert.NotNull(lib1.Index.Find("Eminem - Love The Way You Lie (Official Video) ft. Rihanna"))
            Assert.NotNull(lib1.Index.Find("One More Time", "Daft Punk"))           ' title + artist tag
            Assert.Null(lib1.Index.Find("Daft Punk - One More Time (Live)"))         ' a different recording
            Assert.Null(lib1.Index.Find("Something Else"))
        Finally
            IO.Directory.Delete(lib1.Folder, True)
        End Try
    End Sub

    <Fact>
    Public Sub Find_UnderstandsYouTubeChannelNames()
        Dim lib1 = MakeLibrary("Eminem - Mockingbird.mp3")
        Try
            Assert.NotNull(lib1.Index.Find("Mockingbird", "Eminem - Topic"))
            Assert.NotNull(lib1.Index.Find("Mockingbird", "EminemVEVO"))
            Assert.Null(lib1.Index.Find("Stan", "Eminem - Topic"))
        Finally
            IO.Directory.Delete(lib1.Folder, True)
        End Try
    End Sub

    <Fact>
    Public Sub Find_IgnoresTheFileJustDownloaded()
        Dim lib1 = MakeLibrary("Artist - Song.m4a")
        Try
            Dim same = IO.Path.Combine(lib1.Folder, "Artist - Song.m4a")
            Assert.Null(lib1.Index.Find("Artist - Song", "", exceptFile:=same))
        Finally
            IO.Directory.Delete(lib1.Folder, True)
        End Try
    End Sub

    <Fact>
    Public Sub DeletedDownloads_OnlySongsWithNoFileLeft()
        Dim dir = IO.Path.Combine(IO.Path.GetTempPath(), "md-hist-" & Guid.NewGuid().ToString("N"))
        IO.Directory.CreateDirectory(dir)
        Try
            Dim kept = IO.Path.Combine(dir, "kept.mp3")
            IO.File.WriteAllText(kept, "x")
            Dim entries As New List(Of HistoryEntry) From {
                New HistoryEntry With {.VideoId = "aaa", .ExtractorKey = "Youtube", .FilePath = kept},
                New HistoryEntry With {.VideoId = "bbb", .ExtractorKey = "Youtube", .FilePath = IO.Path.Combine(dir, "deleted.mp3")},
                New HistoryEntry With {.VideoId = "ccc", .ExtractorKey = "Youtube", .FilePath = IO.Path.Combine(dir, "01 - gone.m4a")},
                New HistoryEntry With {.VideoId = "ccc", .ExtractorKey = "Youtube", .FilePath = kept},
                New HistoryEntry With {.VideoId = "", .FilePath = IO.Path.Combine(dir, "noid.mp3")}}
            Dim gone = HistoryStore.DeletedDownloads(entries)
            Assert.Single(gone)
            Assert.Equal("bbb", gone(0).Id)
            Assert.Equal("youtube bbb", DownloadArchive.LineFor(gone(0).ExtractorKey, gone(0).Id))
        Finally
            IO.Directory.Delete(dir, True)
        End Try
    End Sub

    <Fact>
    Public Sub Build_MissingFolder_IsEmpty()
        Assert.Equal(0, LibraryIndex.Build("Z:\does\not\exist").Count)
    End Sub
End Class

Public Class ChapterTests
    <Fact>
    Public Sub ParseChapters_ReadsStartEndTitle()
        Dim json = "{""id"":""x"",""chapters"":[{""start_time"":0,""end_time"":5.5,""title"":""Intro""},{""start_time"":5.5,""end_time"":13,""title"":""Second / Track""}]}"
        Dim c = DownloadService.ParseChapters(json)
        Assert.Equal(2, c.Count)
        Assert.Equal(5.5, c(1).StartS)
        Assert.Equal(13.0, c(1).EndS)
        Assert.Equal("Second / Track", c(1).Title)
    End Sub

    <Fact>
    Public Sub ParseChapters_NoneOrNull_IsEmpty()
        Assert.Empty(DownloadService.ParseChapters("{""id"":""x""}"))
        Assert.Empty(DownloadService.ParseChapters("{""id"":""x"",""chapters"":null}"))
    End Sub

    <Theory>
    <InlineData("Second / Track", "Second _ Track")>
    <InlineData("What? Yes: No*", "What_ Yes_ No_")>
    <InlineData("   ", "Track")>
    <InlineData("Ends with dot.", "Ends with dot")>
    Public Sub SafeFileName_RemovesCharactersWindowsRejects(name As String, expected As String)
        Assert.Equal(expected, AudioPostProcessor.SafeFileName(name))
    End Sub
End Class
