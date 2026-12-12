Imports System.IO
Imports System.Text.Json
Imports System.Xml.Serialization

''' <summary>
''' User settings. Stored as JSON in %LocalAppData%\MusicDownloader\settings.json
''' (writable even when the app is installed in Program Files).
''' </summary>
Public Class AppSettings
    Public Property OutputDirectory As String = ""
    Public Property AudioFormat As String = "m4a"
    Public Property AudioQuality As String = "Best"
    Public Property FileNameTemplate As String = "Title"
    Public Property LastUrls As String = ""
    Public Property EmbedThumbnail As Boolean = True
    Public Property AddMetadata As Boolean = True
    Public Property PlaylistSubfolder As Boolean = True
    Public Property SkipAlreadyDownloaded As Boolean = True
    Public Property ParallelDownloads As Integer = 2
    Public Property AutoUpdateTools As Boolean = True
    Public Property CookiesSource As String = "None"     ' None / Firefox / Chrome / ... / cookies.txt file
    Public Property CookiesFile As String = ""
    Public Property TrimSilence As Boolean = False
    Public Property SquareCover As Boolean = True
    Public Property SponsorBlock As Boolean = True
    Public Property SkipOwned As Boolean = True
    Public Property SplitChapters As Boolean = False
    Public Property OnlineTags As Boolean = True
    Public Property Lyrics As Boolean = True
    Public Property LrcFile As Boolean = False
    ''' <summary>"System" (like Windows), "Light" or "Dark".</summary>
    Public Property Theme As String = "System"
    ''' <summary>Version that ran last time – used to show "What's new" once after an update.</summary>
    Public Property LastRunVersion As String = ""
    Public Property PreviewPlaylists As Boolean = True
    Public Property MinimizeToTray As Boolean = True
    Public Property CloseToTray As Boolean = False
    Public Property Notifications As Boolean = True
    Public Property FollowedIntervalHours As Integer = 6
    Public Property LastFollowedCheckUtc As DateTime = DateTime.MinValue
    Public Property SearchResultCount As Integer = 10
    Public Property ShowLog As Boolean = False
    Public Property LastUpdateCheckUtc As DateTime = DateTime.MinValue

    ' Window placement
    Public Property WindowX As Integer = -1
    Public Property WindowY As Integer = -1
    Public Property WindowWidth As Integer = 0
    Public Property WindowHeight As Integer = 0
    Public Property WindowMaximized As Boolean = False

    ''' <summary>Fallback location when the app folder is read-only (e.g. Program Files).</summary>
    Public Shared ReadOnly Property LocalDataFolder As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MusicDownloader")

    ''' <summary>The folder of Music Downloader.exe.</summary>
    Public Shared ReadOnly Property AppFolder As String = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)

    ''' <summary>Where every file the app creates goes: the app folder if writable, otherwise LocalDataFolder.</summary>
    Public Shared ReadOnly Property DataFolder As String = If(IsWritable(AppFolder), AppFolder, LocalDataFolder)

    Public Shared ReadOnly Property UsingFallbackFolder As Boolean =
        Not String.Equals(DataFolder, AppFolder, StringComparison.OrdinalIgnoreCase)

    Public Shared ReadOnly Property SettingsFile As String = Path.Combine(DataFolder, "settings.json")
    Public Shared ReadOnly Property ArchiveFile As String = Path.Combine(DataFolder, "download-archive.txt")

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {.WriteIndented = True}

    ''' <summary>Creates the folder if needed and checks that files can be written in it.</summary>
    Public Shared Function IsWritable(folder As String) As Boolean
        Try
            Directory.CreateDirectory(folder)
            Dim probe = Path.Combine(folder, $".write-test-{Guid.NewGuid():N}")
            File.WriteAllText(probe, "x")
            File.Delete(probe)
            Return True
        Catch
            Return False
        End Try
    End Function

    ''' <summary>Brings settings and download history over from the other location (once), so nothing is lost.</summary>
    Private Shared Sub MigrateFromOtherFolder()
        Dim other = If(UsingFallbackFolder, AppFolder, LocalDataFolder)
        For Each name In {"settings.json", "download-archive.txt"}
            Try
                Dim src = Path.Combine(other, name)
                Dim dst = Path.Combine(DataFolder, name)
                If File.Exists(src) AndAlso Not File.Exists(dst) Then
                    Directory.CreateDirectory(DataFolder)
                    File.Copy(src, dst)
                End If
            Catch
            End Try
        Next
    End Sub

    Public Shared Function Load() As AppSettings
        MigrateFromOtherFolder()
        Try
            If File.Exists(SettingsFile) Then
                Dim s = JsonSerializer.Deserialize(Of AppSettings)(File.ReadAllText(SettingsFile), JsonOptions)
                If s IsNot Nothing Then Return s.Validated()
            End If
        Catch
            ' Corrupt file -> fall through to defaults
        End Try

        ' One-time migration from the old settings.xml next to the exe
        Dim migrated = TryMigrateOldXml()
        If migrated IsNot Nothing Then Return migrated.Validated()
        Return New AppSettings()
    End Function

    Public Sub Save()
        Try
            Directory.CreateDirectory(DataFolder)
            Dim tmp = SettingsFile & ".tmp"
            File.WriteAllText(tmp, JsonSerializer.Serialize(Me, JsonOptions))
            File.Move(tmp, SettingsFile, True)
        Catch
            ' Saving settings must never crash the app
        End Try
    End Sub

    Private Function Validated() As AppSettings
        If ParallelDownloads < 1 Then ParallelDownloads = 1
        If ParallelDownloads > 4 Then ParallelDownloads = 4
        If String.IsNullOrWhiteSpace(AudioFormat) Then AudioFormat = "m4a"
        If String.IsNullOrWhiteSpace(AudioQuality) Then AudioQuality = "Best"
        If String.IsNullOrWhiteSpace(FileNameTemplate) Then FileNameTemplate = "Title"
        Return Me
    End Function

    ' ---- old format (v1) -----------------------------------------------------
    Public Class OldXmlSettings
        Public Property OutputDirectory As String = ""
        Public Property AudioFormat As String = "m4a"
        Public Property AudioQuality As String = "Best (0)"
        Public Property LastUrls As String = ""
        Public Property EmbedThumbnail As Boolean = True
        Public Property AddMetadata As Boolean = True
    End Class

    Private Shared Function TryMigrateOldXml() As AppSettings
        Dim oldPath = Path.Combine(AppContext.BaseDirectory, "settings.xml")
        If Not File.Exists(oldPath) Then Return Nothing
        Try
            Dim ser As New XmlSerializer(GetType(OldXmlSettings), New XmlRootAttribute("AppSettings"))
            Using r As New StreamReader(oldPath)
                Dim o = DirectCast(ser.Deserialize(r), OldXmlSettings)
                Dim q = "Best"
                If o.AudioQuality IsNot Nothing Then
                    If o.AudioQuality.StartsWith("High") Then q = "High"
                    If o.AudioQuality.StartsWith("Medium") Then q = "Medium"
                    If o.AudioQuality.StartsWith("Low") Then q = "Low"
                End If
                Return New AppSettings With {
                    .OutputDirectory = o.OutputDirectory,
                    .AudioFormat = o.AudioFormat,
                    .AudioQuality = q,
                    .LastUrls = o.LastUrls,
                    .EmbedThumbnail = o.EmbedThumbnail,
                    .AddMetadata = o.AddMetadata}
            End Using
        Catch
            Return Nothing
        End Try
    End Function
End Class
