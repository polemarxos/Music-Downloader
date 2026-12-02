Imports System.IO
Imports System.Text.Json

''' <summary>Small JSON file helper (atomic save, never throws on load).</summary>
Friend Module JsonFile
    Private ReadOnly Options As New JsonSerializerOptions With {.WriteIndented = True}

    Public Function Load(Of T As New)(path As String) As T
        Try
            If File.Exists(path) Then
                Dim v = JsonSerializer.Deserialize(Of T)(File.ReadAllText(path), Options)
                If v IsNot Nothing Then Return v
            End If
        Catch
        End Try
        Return New T()
    End Function

    Public Sub Save(Of T)(path As String, value As T)
        Try
            Directory.CreateDirectory(IO.Path.GetDirectoryName(path))
            Dim tmp = path & ".tmp"
            File.WriteAllText(tmp, JsonSerializer.Serialize(value, Options))
            File.Move(tmp, path, True)
        Catch
        End Try
    End Sub
End Module

' =====================================================================
'  Download history
' =====================================================================
Public Class HistoryEntry
    Public Property DateUtc As DateTime = DateTime.UtcNow
    Public Property Title As String = ""
    Public Property Artist As String = ""
    Public Property Url As String = ""
    Public Property FilePath As String = ""
    Public Property VideoId As String = ""
    Public Property ExtractorKey As String = ""
    Public Property SourceUrl As String = ""

    Public ReadOnly Property Format As String
        Get
            Return Path.GetExtension(If(FilePath, "")).TrimStart("."c).ToLowerInvariant()
        End Get
    End Property
End Class

''' <summary>history.json in the data folder. Use from the UI thread.</summary>
Public Class HistoryStore
    Public Shared ReadOnly Property FilePath As String = Path.Combine(AppSettings.DataFolder, "history.json")
    Public ReadOnly Property Entries As List(Of HistoryEntry)

    Public Sub New()
        Entries = JsonFile.Load(Of List(Of HistoryEntry))(FilePath)
    End Sub

    Public Sub Add(e As HistoryEntry)
        ' One entry per file: a re-download replaces the old record
        Entries.RemoveAll(Function(x) String.Equals(x.FilePath, e.FilePath, StringComparison.OrdinalIgnoreCase))
        Entries.Insert(0, e)
        Save()
    End Sub

    Public Sub Remove(items As IEnumerable(Of HistoryEntry), alsoAllowRedownload As Boolean)
        Dim list = items.ToList()
        For Each e In list
            Entries.Remove(e)
        Next
        If alsoAllowRedownload Then DownloadArchive.Remove(list.Select(Function(e) (e.ExtractorKey, e.VideoId)))
        Save()
    End Sub

    ''' <summary>
    ''' Songs whose files were all deleted by the user. They are taken out of the download archive,
    ''' so "Skip songs downloaded before" downloads them again instead of saying "already downloaded".
    ''' Returns how many songs can be downloaded again.
    ''' </summary>
    Public Function ForgetDeletedFiles() As Integer
        Dim gone = DeletedDownloads(Entries)
        If gone.Count > 0 Then DownloadArchive.Remove(gone)
        Return gone.Count
    End Function

    ''' <summary>Songs (extractor, id) none of whose files exist any more. Entries without a file or id are ignored.</summary>
    Public Shared Function DeletedDownloads(entries As IEnumerable(Of HistoryEntry)) As List(Of (ExtractorKey As String, Id As String))
        Return entries.Where(Function(e) e.VideoId <> "" AndAlso e.FilePath <> "").
                       GroupBy(Function(e) DownloadArchive.LineFor(e.ExtractorKey, e.VideoId)).
                       Where(Function(g) Not g.Any(Function(e) File.Exists(e.FilePath))).
                       Select(Function(g) (g.First().ExtractorKey, g.First().VideoId)).ToList()
    End Function

    Public Sub Clear()
        Entries.Clear()
        Save()
    End Sub

    Public Sub Save()
        JsonFile.Save(FilePath, Entries)
    End Sub
End Class

''' <summary>yt-dlp's download-archive.txt: one "extractor id" line per downloaded song.</summary>
Public Module DownloadArchive
    Public Function LineFor(extractorKey As String, id As String) As String
        Return $"{If(extractorKey, "").ToLowerInvariant()} {id}"
    End Function

    Public Sub Remove(items As IEnumerable(Of (ExtractorKey As String, Id As String)))
        Try
            Dim path = AppSettings.ArchiveFile
            If Not File.Exists(path) Then Return
            Dim drop = New HashSet(Of String)(items.Where(Function(i) i.Id <> "").Select(Function(i) LineFor(i.ExtractorKey, i.Id)))
            If drop.Count = 0 Then Return
            Dim keep = File.ReadAllLines(path).Where(Function(l) Not drop.Contains(l.Trim())).ToArray()
            File.WriteAllLines(path, keep)
        Catch
        End Try
    End Sub

    ''' <summary>Marks songs as downloaded so they are skipped. Returns how many were new.</summary>
    Public Function Add(lines As IEnumerable(Of String)) As Integer
        Try
            Dim path = AppSettings.ArchiveFile
            Dim existing = If(File.Exists(path), New HashSet(Of String)(File.ReadAllLines(path).Select(Function(l) l.Trim())), New HashSet(Of String)())
            Dim fresh = lines.Select(Function(l) l.Trim()).Where(Function(l) l.Contains(" "c) AndAlso existing.Add(l)).ToList()
            If fresh.Count > 0 Then File.AppendAllLines(path, fresh)
            Return fresh.Count
        Catch
            Return 0
        End Try
    End Function
End Module

' =====================================================================
'  Followed playlists / channels
' =====================================================================
Public Class FollowedPlaylist
    Public Property Url As String = ""
    Public Property Title As String = ""
    Public Property AddedUtc As DateTime = DateTime.UtcNow
    Public Property LastCheckedUtc As DateTime = DateTime.MinValue
    Public Property LastNewCount As Integer
    Public Property TotalDownloaded As Integer
    Public Property Enabled As Boolean = True
End Class

Public Class FollowedStore
    Public Shared ReadOnly Property FilePath As String = Path.Combine(AppSettings.DataFolder, "followed.json")
    Public ReadOnly Property Items As List(Of FollowedPlaylist)

    Public Sub New()
        Items = JsonFile.Load(Of List(Of FollowedPlaylist))(FilePath)
    End Sub

    Public Function Contains(url As String) As Boolean
        Return Items.Any(Function(i) String.Equals(i.Url, url.Trim(), StringComparison.OrdinalIgnoreCase))
    End Function

    Public Sub Save()
        JsonFile.Save(FilePath, Items)
    End Sub
End Class
