Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading

Public Class AudioFileInfo
    Public Property Path As String = ""
    Public Property SizeBytes As Long
    Public Property Artist As String = ""
    Public Property Title As String = ""
    Public Property DurationS As Double
    Public Property BitrateKbps As Integer
    Public Property Key As String = ""

    Public ReadOnly Property Format As String
        Get
            Return IO.Path.GetExtension(Path).TrimStart("."c).ToLowerInvariant()
        End Get
    End Property

    Public ReadOnly Property IsLossless As Boolean
        Get
            Return Format = "flac" OrElse Format = "wav" OrElse Format = "alac" OrElse (Format = "m4a" AndAlso BitrateKbps > 600)
        End Get
    End Property
End Class

''' <summary>
''' Finds the same song more than once in the music folder (e.g. an mp3 and an m4a, or the same song in
''' two playlist folders). Songs match by artist + title from the tags (or the file name), compared like
''' "Skip songs I already have", and their lengths must be within 10 seconds (a radio edit is not the
''' extended version). In every group the best copy is kept: lossless, then higher bitrate, then bigger.
''' </summary>
Public Module DuplicateFinder

    Private ReadOnly TrackNumber As New Regex("^\s*\d{1,3}\s*[-.)_]\s*", RegexOptions.Compiled)

    ''' <summary>Reads the tags of all audio files. progress = (files read, files in total).</summary>
    Public Function ReadFolder(folder As String, progress As IProgress(Of (Done As Integer, Total As Integer)), ct As CancellationToken) As List(Of AudioFileInfo)
        Dim result As New List(Of AudioFileInfo)
        If String.IsNullOrWhiteSpace(folder) OrElse Not Directory.Exists(folder) Then Return result
        Dim opts As New EnumerationOptions With {.RecurseSubdirectories = True, .IgnoreInaccessible = True}
        Dim files = Directory.EnumerateFiles(folder, "*", opts).Where(Function(f) LibraryIndex.AudioExtensions.Contains(IO.Path.GetExtension(f))).ToList()
        For i = 0 To files.Count - 1
            ct.ThrowIfCancellationRequested()
            result.Add(ReadOne(files(i)))
            If i Mod 25 = 0 OrElse i = files.Count - 1 Then progress?.Report((i + 1, files.Count))
        Next
        Return result
    End Function

    Public Function ReadOne(file As String) As AudioFileInfo
        Dim info As New AudioFileInfo With {.Path = file}
        Try
            info.SizeBytes = New FileInfo(file).Length
        Catch
        End Try
        Try
            Using f = TagLib.File.Create(file)
                info.Artist = If(f.Tag.FirstPerformer, "")
                info.Title = If(f.Tag.Title, "")
                If f.Properties IsNot Nothing Then
                    info.DurationS = f.Properties.Duration.TotalSeconds
                    info.BitrateKbps = f.Properties.AudioBitrate
                End If
            End Using
        Catch
            ' unreadable tags: the file name is used
        End Try
        info.Key = KeyOf(info.Artist, info.Title, file)
        Return info
    End Function

    ''' <summary>"artist title" from the tags; without tags from the file name ("01 - Artist - Title" -> "artist title").</summary>
    Public Function KeyOf(artist As String, title As String, file As String) As String
        If Not String.IsNullOrWhiteSpace(title) Then
            Dim sp = OnlineInfo.SplitArtistTitle(artist, title)
            Dim a = OnlineInfo.CleanArtist(sp.Artist)
            Dim t = OnlineInfo.CleanTitle(sp.Title)
            Dim k = LibraryIndex.Normalize((a & " " & t).Trim())
            If k.Length >= 3 Then Return k
        End If
        Dim name = TrackNumber.Replace(IO.Path.GetFileNameWithoutExtension(file), "")
        Dim parts = OnlineInfo.SplitArtistTitle("", name)
        Return LibraryIndex.Normalize((OnlineInfo.CleanArtist(parts.Artist) & " " & OnlineInfo.CleanTitle(parts.Title)).Trim())
    End Function

    ''' <summary>Groups of 2+ copies of the same song, best copy first.</summary>
    Public Function FindGroups(files As IEnumerable(Of AudioFileInfo)) As List(Of List(Of AudioFileInfo))
        Dim groups As New List(Of List(Of AudioFileInfo))
        For Each byKey In files.Where(Function(f) f.Key.Length >= 3).GroupBy(Function(f) f.Key)
            ' Split by length: within 10 s of the group's first file
            Dim rest = byKey.OrderBy(Function(f) f.DurationS).ToList()
            While rest.Count > 0
                Dim first = rest(0)
                Dim same = rest.Where(Function(f) first.DurationS <= 0 OrElse f.DurationS <= 0 OrElse Math.Abs(f.DurationS - first.DurationS) <= 10).ToList()
                rest = rest.Except(same).ToList()
                If same.Count >= 2 Then groups.Add(BestFirst(same))
            End While
        Next
        Return groups.OrderBy(Function(g) g(0).Key).ToList()
    End Function

    Public Function BestFirst(group As IEnumerable(Of AudioFileInfo)) As List(Of AudioFileInfo)
        Return group.OrderByDescending(Function(f) f.IsLossless).
                     ThenByDescending(Function(f) f.BitrateKbps).
                     ThenByDescending(Function(f) f.SizeBytes).
                     ThenBy(Function(f) f.Path.Length).ToList()
    End Function
End Module
