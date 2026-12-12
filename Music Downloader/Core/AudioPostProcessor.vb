Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>
''' Steps that run on a finished audio file:
''' - TrimSilenceAsync: removes silence at the start/end. Uses ffmpeg silencedetect (streaming, low memory)
'''   and a lossless stream copy, so there is no quality loss and it works for every format and length.
''' - SquareCoverAsync: crops the embedded cover art to a centred square.
''' Tags/covers are handled with TagLibSharp.
''' </summary>
Public Module AudioPostProcessor

    Public Const SilenceThresholdDb As Integer = -50
    Private Const MinSilence As Double = 0.3     ' seconds of quiet that count as silence
    Private Const KeepLead As Double = 0.2       ' keep a little quiet so songs don't start abruptly
    Private Const KeepTail As Double = 0.4

    Private ReadOnly SilenceStartRx As New Regex("silence_start:\s*(-?[\d.]+)", RegexOptions.Compiled)
    Private ReadOnly SilenceEndRx As New Regex("silence_end:\s*([\d.]+)", RegexOptions.Compiled)
    Private ReadOnly DurationRx As New Regex("Duration:\s*(\d+):(\d+):([\d.]+)", RegexOptions.Compiled)

    ''' <summary>Returns the number of seconds removed (0 = nothing to trim).</summary>
    Public Async Function TrimSilenceAsync(ffmpeg As String, file As String, ct As CancellationToken) As Task(Of Double)
        Dim analysis = Await ProcessRunner.CaptureAsync(ffmpeg,
            {"-hide_banner", "-nostats", "-i", file, "-af", $"silencedetect=noise={SilenceThresholdDb}dB:d={MinSilence.ToString(CultureInfo.InvariantCulture)}", "-f", "null", "-"},
            30 * 60 * 1000)
        ct.ThrowIfCancellationRequested()

        Dim dm = DurationRx.Match(analysis)
        If Not dm.Success Then Return 0
        Dim duration = CInt(dm.Groups(1).Value) * 3600 + CInt(dm.Groups(2).Value) * 60 + Num(dm.Groups(3).Value)

        ' Pair up silence_start / silence_end in order
        Dim events As New List(Of (Pos As Integer, IsStart As Boolean, Value As Double))
        For Each m As Match In SilenceStartRx.Matches(analysis)
            events.Add((m.Index, True, Num(m.Groups(1).Value)))
        Next
        For Each m As Match In SilenceEndRx.Matches(analysis)
            events.Add((m.Index, False, Num(m.Groups(1).Value)))
        Next
        events.Sort(Function(a, b) a.Pos.CompareTo(b.Pos))
        Dim periods As New List(Of (StartS As Double, EndS As Double))
        Dim openStart As Double = Double.NaN
        For Each ev In events
            If ev.IsStart Then
                openStart = Math.Max(0, ev.Value)
            ElseIf Not Double.IsNaN(openStart) Then
                periods.Add((openStart, ev.Value))
                openStart = Double.NaN
            End If
        Next
        If Not Double.IsNaN(openStart) Then periods.Add((openStart, duration)) ' silence runs to the end

        If periods.Count = 0 Then Return 0
        Dim cutStart As Double = 0
        Dim cutEnd As Double = duration
        Dim first = periods(0)
        If first.StartS <= 0.05 Then cutStart = Math.Max(0, first.EndS - KeepLead)
        Dim last = periods(periods.Count - 1)
        If last.EndS >= duration - 0.1 AndAlso last.StartS > cutStart Then cutEnd = Math.Min(duration, last.StartS + KeepTail)

        Dim removed = cutStart + (duration - cutEnd)
        If removed < 0.3 OrElse cutEnd - cutStart < 1 Then Return 0 ' nothing worth doing / whole file is silent

        ' Remember the cover: the stream copy keeps tags but we only map the audio stream
        Dim pictures As TagLib.IPicture() = Nothing
        Try
            Using f = TagLib.File.Create(file)
                pictures = f.Tag.Pictures
            End Using
        Catch
        End Try

        Dim tmp = Path.Combine(Path.GetDirectoryName(file), Path.GetFileNameWithoutExtension(file) & ".trim" & Path.GetExtension(file))
        Dim inv = CultureInfo.InvariantCulture
        Dim output = Await ProcessRunner.CaptureAsync(ffmpeg,
            {"-hide_banner", "-loglevel", "error", "-y", "-i", file,
             "-ss", cutStart.ToString("0.000", inv), "-to", cutEnd.ToString("0.000", inv),
             "-map", "0:a", "-c", "copy", "-map_metadata", "0", tmp},
            10 * 60 * 1000)
        If Not IO.File.Exists(tmp) OrElse New FileInfo(tmp).Length = 0 Then
            Try
                IO.File.Delete(tmp)
            Catch
            End Try
            Throw New IOException("ffmpeg could not trim the file. " & output.Trim())
        End If

        If pictures IsNot Nothing AndAlso pictures.Length > 0 Then
            Try
                Using f = TagLib.File.Create(tmp)
                    f.Tag.Pictures = pictures
                    f.Save()
                End Using
            Catch
            End Try
        End If
        IO.File.Move(tmp, file, True)
        Return removed
    End Function

    ''' <summary>
    ''' Cuts a long video (album, DJ mix) into one file per chapter, losslessly (stream copy), into a folder
    ''' named after the file: "01 - Chapter title.m4a"… Tags and cover are copied; title = chapter title,
    ''' track = number, album = the video's title. Returns the new files (the original is left for the caller).
    ''' </summary>
    Public Async Function SplitChaptersAsync(ffmpeg As String, file As String, chapters As IList(Of (StartS As Double, EndS As Double, Title As String)),
                                             ct As CancellationToken) As Task(Of List(Of String))
        Dim album = Path.GetFileNameWithoutExtension(file)
        Dim folder = Path.Combine(Path.GetDirectoryName(file), album)
        Directory.CreateDirectory(folder)
        Dim ext = Path.GetExtension(file)
        Dim inv = CultureInfo.InvariantCulture

        Dim pictures As TagLib.IPicture() = Nothing
        Dim performers As String() = Nothing
        Try
            Using f = TagLib.File.Create(file)
                pictures = f.Tag.Pictures
                performers = f.Tag.Performers
            End Using
        Catch
        End Try

        Dim usable = chapters.Where(Function(c) c.EndS - c.StartS >= 1).ToList()
        Dim result As New List(Of String)
        For i = 0 To usable.Count - 1
            ct.ThrowIfCancellationRequested()
            Dim c = usable(i)
            Dim title = If(String.IsNullOrWhiteSpace(c.Title), $"Track {i + 1}", c.Title.Trim())
            Dim target = Path.Combine(folder, $"{i + 1:00} - {SafeFileName(title)}{ext}")
            Await ProcessRunner.CaptureAsync(ffmpeg,
                {"-hide_banner", "-loglevel", "error", "-y", "-i", file,
                 "-ss", c.StartS.ToString("0.000", inv), "-to", c.EndS.ToString("0.000", inv),
                 "-map", "0:a", "-c", "copy", "-map_metadata", "0", target},
                10 * 60 * 1000)
            If Not IO.File.Exists(target) Then Continue For
            Try
                Using f = TagLib.File.Create(target)
                    f.Tag.Title = title
                    f.Tag.Track = CUInt(i + 1)
                    f.Tag.TrackCount = CUInt(usable.Count)
                    f.Tag.Album = album
                    If performers IsNot Nothing AndAlso performers.Length > 0 Then f.Tag.AlbumArtists = performers
                    If pictures IsNot Nothing AndAlso pictures.Length > 0 Then f.Tag.Pictures = pictures
                    f.Save()
                End Using
            Catch
            End Try
            result.Add(target)
        Next
        Return result
    End Function

    ''' <summary>A name Windows accepts as a file name.</summary>
    Public Function SafeFileName(name As String) As String
        Dim bad = "<>:""/\|?*"
        Dim sb As New Text.StringBuilder()
        For Each ch In name
            sb.Append(If(Char.IsControl(ch) OrElse bad.Contains(ch), "_"c, ch))
        Next
        Dim s = sb.ToString().Trim().TrimEnd("."c, " "c)
        If s.Length > 120 Then s = s.Substring(0, 120).TrimEnd()
        Return If(s = "", "Track", s)
    End Function

    ''' <summary>Crops the embedded front cover to a centred square (uses ffmpeg). Returns True if changed.</summary>
    Public Async Function SquareCoverAsync(ffmpeg As String, file As String, ct As CancellationToken) As Task(Of Boolean)
        Dim pic As TagLib.IPicture = Nothing
        Try
            Using f = TagLib.File.Create(file)
                pic = f.Tag.Pictures.FirstOrDefault(Function(p) p.Type = TagLib.PictureType.FrontCover)
                If pic Is Nothing Then pic = f.Tag.Pictures.FirstOrDefault()
            End Using
        Catch
            Return False ' format without picture support (e.g. wav)
        End Try
        If pic Is Nothing Then Return False

        Dim squared = Await MakeSquareJpegAsync(ffmpeg, pic.Data.Data, ct)
        If squared Is Nothing Then Return False
        SetCover(file, squared)
        Return True
    End Function

    ''' <summary>Returns a centred square JPEG of the image, or Nothing if it is already square / can't be read.</summary>
    Public Async Function MakeSquareJpegAsync(ffmpeg As String, imageBytes As Byte(), ct As CancellationToken) As Task(Of Byte())
        Dim dir = Path.Combine(Path.GetTempPath(), "MusicDownloader")
        Directory.CreateDirectory(dir)
        Dim src = Path.Combine(dir, Guid.NewGuid().ToString("N") & ".img")
        Dim dst = Path.Combine(dir, Guid.NewGuid().ToString("N") & ".jpg")
        Try
            Await IO.File.WriteAllBytesAsync(src, imageBytes, ct)
            Dim probe = Await ProcessRunner.CaptureAsync(ffmpeg, {"-hide_banner", "-i", src}, 30000)
            Dim m = Regex.Match(probe, "Video:.*?, (\d{2,5})x(\d{2,5})")
            If m.Success AndAlso m.Groups(1).Value = m.Groups(2).Value Then Return Nothing ' already square
            Await ProcessRunner.CaptureAsync(ffmpeg,
                {"-hide_banner", "-loglevel", "error", "-y", "-i", src,
                 "-vf", "crop='min(iw,ih)':'min(iw,ih)'", "-frames:v", "1", "-q:v", "2", dst}, 60000)
            If Not IO.File.Exists(dst) Then Return Nothing
            Return Await IO.File.ReadAllBytesAsync(dst, ct)
        Finally
            Try
                IO.File.Delete(src)
                IO.File.Delete(dst)
            Catch
            End Try
        End Try
    End Function

    ''' <summary>Artist, title, album and length from the file's tags (empty strings when unreadable).</summary>
    Public Function ReadBasics(file As String) As (Artist As String, Title As String, Album As String, DurationS As Double, HasLyrics As Boolean)
        Try
            Using f = TagLib.File.Create(file)
                Return (If(f.Tag.FirstPerformer, ""), If(f.Tag.Title, ""), If(f.Tag.Album, ""),
                        If(f.Properties IsNot Nothing, f.Properties.Duration.TotalSeconds, 0),
                        Not String.IsNullOrWhiteSpace(f.Tag.Lyrics))
            End Using
        Catch
            Return ("", "", "", 0, False)
        End Try
    End Function

    ''' <summary>
    ''' Writes album information. Fields that already have a value are kept unless overwrite is True
    ''' (the tag editor's "Find online"). The cover is replaced when one is given.
    ''' </summary>
    Public Sub ApplySongInfo(file As String, info As SongInfo, coverJpeg As Byte(), overwrite As Boolean)
        Using f = TagLib.File.Create(file)
            Dim t = f.Tag
            If info.Album <> "" AndAlso (overwrite OrElse String.IsNullOrWhiteSpace(t.Album)) Then t.Album = info.Album
            If info.AlbumArtist <> "" AndAlso (overwrite OrElse t.AlbumArtists.Length = 0) Then t.AlbumArtists = {info.AlbumArtist}
            ' Always: yt-dlp stores the video's upload date here (e.g. 20091025), not the year the song came out
            If info.Year > 0 Then t.Year = CUInt(info.Year)
            If info.Track > 0 AndAlso (overwrite OrElse t.Track = 0) Then
                t.Track = CUInt(info.Track)
                If info.TrackCount > 0 Then t.TrackCount = CUInt(info.TrackCount)
            End If
            If info.Disc > 0 AndAlso info.DiscCount > 1 AndAlso (overwrite OrElse t.Disc = 0) Then
                t.Disc = CUInt(info.Disc)
                t.DiscCount = CUInt(info.DiscCount)
            End If
            If info.Genre <> "" AndAlso (overwrite OrElse t.Genres.Length = 0) Then t.Genres = {info.Genre}
            If coverJpeg IsNot Nothing Then
                t.Pictures = {New TagLib.Picture(New TagLib.ByteVector(coverJpeg)) With {
                    .Type = TagLib.PictureType.FrontCover, .MimeType = "image/jpeg", .Description = "Cover"}}
            End If
            f.Save()
        End Using
    End Sub

    ''' <summary>Title, artist, album and track number known in advance (Spotify) replace the video's.</summary>
    Public Sub ApplyKnown(file As String, known As KnownSong)
        Using f = TagLib.File.Create(file)
            f.Tag.Title = known.Title
            If known.Artist <> "" Then f.Tag.Performers = {known.Artist}
            If known.Album <> "" Then f.Tag.Album = known.Album
            If known.Track > 0 Then f.Tag.Track = CUInt(known.Track)
            f.Save()
        End Using
    End Sub

    ''' <summary>Stores lyrics in the song (USLT in mp3, ©lyr in m4a, LYRICS in opus/flac).</summary>
    Public Sub SetLyrics(file As String, text As String)
        Using f = TagLib.File.Create(file)
            f.Tag.Lyrics = If(String.IsNullOrWhiteSpace(text), Nothing, text.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf))
            f.Save()
        End Using
    End Sub

    ''' <summary>"song.m4a" -> "song.lrc" next to it (players such as foobar2000, MusicBee, Poweramp read it).</summary>
    Public Sub WriteLrcFile(audioFile As String, synced As String)
        Dim lrc = Path.ChangeExtension(audioFile, ".lrc")
        IO.File.WriteAllText(lrc, synced.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf), New Text.UTF8Encoding(False))
    End Sub

    ''' <summary>Replaces all pictures with one front cover (Nothing = remove the cover).</summary>
    Public Sub SetCover(file As String, jpegBytes As Byte())
        Using f = TagLib.File.Create(file)
            If jpegBytes Is Nothing Then
                f.Tag.Pictures = Array.Empty(Of TagLib.IPicture)()
            Else
                Dim pic As New TagLib.Picture(New TagLib.ByteVector(jpegBytes)) With {
                    .Type = TagLib.PictureType.FrontCover, .MimeType = "image/jpeg", .Description = "Cover"}
                f.Tag.Pictures = {pic}
            End If
            f.Save()
        End Using
    End Sub

    Private Function Num(s As String) As Double
        Dim v As Double
        Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, v)
        Return v
    End Function
End Module
