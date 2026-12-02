Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' The songs already in the music folder, by name, to skip downloading them twice.
''' Names are compared in a forgiving way: "Eminem - Love The Way You Lie (Official Video) ft. Rihanna"
''' matches the file "Eminem - Love The Way You Lie (feat. Rihanna).m4a". Words that make a different
''' recording (remix, live, acoustic…) are kept, so those are not treated as the same song.
''' </summary>
Public Class LibraryIndex

    Public Shared ReadOnly AudioExtensions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        ".mp3", ".m4a", ".opus", ".ogg", ".flac", ".wav", ".webm", ".aac", ".wma", ".alac"}

    ' (Official Video), [Lyrics], (HD), (Audio), (Visualizer), (Remastered 2009)…
    Private Shared ReadOnly JunkBrackets As New Regex(
        "[\(\[](?:[^\)\]]*\b(?:official|video|audio|lyrics?|visuali[sz]er|hd|hq|4k|mv|clip|remaster(?:ed)?)\b[^\)\]]*)[\)\]]",
        RegexOptions.IgnoreCase Or RegexOptions.Compiled)
    ' "ft. X", "feat. X", "(feat. X)", "featuring X" – up to a bracket or a dash
    Private Shared ReadOnly Featuring As New Regex(
        "[\(\[]?\b(?:ft|feat|featuring)\b\.?\s[^\)\]\-–]*[\)\]]?", RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    Private Shared ReadOnly ChannelSuffix As New Regex("(?:\s*-\s*topic|\s*vevo|\s*official)\s*$", RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    Private ReadOnly _files As New Dictionary(Of String, String)(StringComparer.Ordinal)

    Public ReadOnly Property Count As Integer
        Get
            Return _files.Count
        End Get
    End Property

    ''' <summary>Reads the names of all audio files in the folder and its sub folders. Never throws.</summary>
    Public Shared Function Build(folder As String) As LibraryIndex
        Dim index As New LibraryIndex()
        Try
            If String.IsNullOrWhiteSpace(folder) OrElse Not Directory.Exists(folder) Then Return index
            Dim opts As New EnumerationOptions With {.RecurseSubdirectories = True, .IgnoreInaccessible = True}
            For Each f In Directory.EnumerateFiles(folder, "*", opts)
                If AudioExtensions.Contains(Path.GetExtension(f)) Then index.Add(f)
            Next
        Catch
        End Try
        Return index
    End Function

    Private Shared ReadOnly CacheLock As New Object()
    Private Shared _cacheFolder As String = ""
    Private Shared _cacheTime As DateTime
    Private Shared _cacheIndex As LibraryIndex

    ''' <summary>Build on a background thread. Reuses the last scan of the same folder for a minute,
    ''' so several previews in a row don't read the whole music folder again.</summary>
    Public Shared Async Function BuildAsync(folder As String) As Task(Of LibraryIndex)
        SyncLock CacheLock
            If _cacheIndex IsNot Nothing AndAlso String.Equals(_cacheFolder, folder, StringComparison.OrdinalIgnoreCase) AndAlso
               DateTime.UtcNow - _cacheTime < TimeSpan.FromMinutes(1) Then Return _cacheIndex
        End SyncLock
        Dim index = Await Task.Run(Function() Build(folder))
        SyncLock CacheLock
            _cacheFolder = If(folder, "") : _cacheTime = DateTime.UtcNow : _cacheIndex = index
        End SyncLock
        Return index
    End Function

    Public Sub Add(filePath As String)
        Dim key = Normalize(Path.GetFileNameWithoutExtension(filePath))
        If key.Length >= 3 AndAlso Not _files.ContainsKey(key) Then _files(key) = filePath
    End Sub

    ''' <summary>The file that already holds this song, or Nothing.</summary>
    Public Function Find(title As String, Optional artist As String = "", Optional exceptFile As String = Nothing) As String
        For Each candidate In Keys(title, artist)
            Dim found As String = Nothing
            If _files.TryGetValue(candidate, found) AndAlso
               Not String.Equals(found, exceptFile, StringComparison.OrdinalIgnoreCase) AndAlso File.Exists(found) Then
                Return found
            End If
        Next
        Return Nothing
    End Function

    Private Shared Iterator Function Keys(title As String, artist As String) As IEnumerable(Of String)
        Dim t = Normalize(title)
        If t.Length >= 3 Then Yield t
        ' YouTube channel names: "Eminem - Topic", "EminemVEVO"
        Dim a = Normalize(ChannelSuffix.Replace(If(artist, ""), ""))
        ' "Song" + artist "Artist" -> also look for a file called "Artist - Song"
        If a.Length > 0 AndAlso t.Length >= 3 AndAlso Not t.StartsWith(a & " ", StringComparison.Ordinal) Then Yield a & " " & t
    End Function

    ''' <summary>Lower case, no "(Official Video)" / "feat. …", only letters and digits (any language) and single spaces.</summary>
    Public Shared Function Normalize(text As String) As String
        If String.IsNullOrWhiteSpace(text) Then Return ""
        Dim s = JunkBrackets.Replace(text, " ")
        s = Featuring.Replace(s, " ")
        Dim sb As New StringBuilder(s.Length)
        Dim lastSpace = True
        For Each ch In s.ToLowerInvariant()
            If Char.IsLetterOrDigit(ch) Then
                sb.Append(ch)
                lastSpace = False
            ElseIf Not lastSpace Then
                sb.Append(" "c)
                lastSpace = True
            End If
        Next
        Return sb.ToString().Trim()
    End Function
End Class
