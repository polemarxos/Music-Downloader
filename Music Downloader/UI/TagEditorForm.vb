Imports System.IO
Imports System.Threading

''' <summary>Edit title / artist / album / year / track / genre / lyrics and the cover of one audio file (TagLibSharp).
''' "Find online" fills album info, cover and lyrics from iTunes / MusicBrainz / LRCLIB.</summary>
Public Class TagEditorForm

    Private ReadOnly _file As String
    Private ReadOnly _ffmpeg As String
    Private _cover As Byte()          ' current cover bytes (Nothing = no cover)
    Private _coverChanged As Boolean
    Private _durationS As Double

    ''' <summary>New title / artist after saving (for the caller's lists).</summary>
    <ComponentModel.Browsable(False), ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SavedTitle As String = ""
    <ComponentModel.Browsable(False), ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SavedArtist As String = ""

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(file As String, ffmpegPath As String)
        InitializeComponent()
        _file = file
        _ffmpeg = ffmpegPath
        lblFile.Text = file
        Text = "Edit tags – " & Path.GetFileName(file)
    End Sub

    Private Sub TagEditorForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _file Is Nothing Then Return
        Try
            Using f = TagLib.File.Create(_file)
                Dim t = f.Tag
                txtTitle.Text = t.Title
                txtArtist.Text = String.Join("; ", t.Performers)
                txtAlbum.Text = t.Album
                txtAlbumArtist.Text = String.Join("; ", t.AlbumArtists)
                txtYear.Text = If(t.Year > 0, t.Year.ToString(), "")
                txtTrack.Text = If(t.Track > 0, t.Track.ToString(), "")
                txtGenre.Text = String.Join("; ", t.Genres)
                txtLyrics.Text = If(t.Lyrics, "").Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
                _durationS = If(f.Properties IsNot Nothing, f.Properties.Duration.TotalSeconds, 0)
                Dim pic = t.Pictures.FirstOrDefault(Function(p) p.Type = TagLib.PictureType.FrontCover)
                If pic Is Nothing Then pic = t.Pictures.FirstOrDefault()
                _cover = pic?.Data?.Data
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, "Can't read the tags of this file:" & vbCrLf & ex.Message, "Edit tags", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            BeginInvoke(Sub() Close())
            Return
        End Try
        ShowCover()
    End Sub

    Private Sub ShowCover()
        Dim old = picCover.Image
        picCover.Image = Nothing
        old?.Dispose()
        If _cover Is Nothing OrElse _cover.Length = 0 Then
            lblCoverInfo.Text = "No cover"
            btnSquare.Enabled = False
            btnRemoveCover.Enabled = False
            Return
        End If
        Try
            Using ms As New MemoryStream(_cover), img = Image.FromStream(ms)
                picCover.Image = New Bitmap(img)
                lblCoverInfo.Text = $"{img.Width} × {img.Height}"
                btnSquare.Enabled = img.Width <> img.Height
            End Using
        Catch
            lblCoverInfo.Text = "Cover can't be shown"
            btnSquare.Enabled = True
        End Try
        btnRemoveCover.Enabled = True
    End Sub

    Private Sub btnCover_Click(sender As Object, e As EventArgs) Handles btnCover.Click
        Using ofd As New OpenFileDialog With {.Title = "Choose a cover picture", .Filter = "Pictures (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"}
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                ' Store as JPEG (best supported by players)
                Using img = Image.FromFile(ofd.FileName), ms As New MemoryStream()
                    img.Save(ms, Imaging.ImageFormat.Jpeg)
                    _cover = ms.ToArray()
                End Using
                _coverChanged = True
                ShowCover()
            Catch ex As Exception
                MessageBox.Show(Me, ex.Message, "Cover", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Async Sub btnSquare_Click(sender As Object, e As EventArgs) Handles btnSquare.Click
        If _cover Is Nothing Then Return
        btnSquare.Enabled = False
        Try
            Dim sq = Await AudioPostProcessor.MakeSquareJpegAsync(_ffmpeg, _cover, CancellationToken.None)
            If sq IsNot Nothing Then
                _cover = sq
                _coverChanged = True
            End If
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "Cover", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        If Not IsDisposed Then ShowCover()
    End Sub

    Private Sub btnRemoveCover_Click(sender As Object, e As EventArgs) Handles btnRemoveCover.Click
        _cover = Nothing
        _coverChanged = True
        ShowCover()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim year As UInteger, track As UInteger
        If txtYear.Text.Trim() <> "" AndAlso Not UInteger.TryParse(txtYear.Text.Trim(), year) Then
            txtYear.Focus()
            Return
        End If
        If txtTrack.Text.Trim() <> "" AndAlso Not UInteger.TryParse(txtTrack.Text.Trim(), track) Then
            txtTrack.Focus()
            Return
        End If
        Try
            Using f = TagLib.File.Create(_file)
                Dim t = f.Tag
                t.Title = NullIfEmpty(txtTitle.Text)
                t.Performers = SplitList(txtArtist.Text)
                t.Album = NullIfEmpty(txtAlbum.Text)
                t.AlbumArtists = SplitList(txtAlbumArtist.Text)
                t.Year = year
                t.Track = track
                t.Genres = SplitList(txtGenre.Text)
                t.Lyrics = NullIfEmpty(txtLyrics.Text)
                If _coverChanged Then
                    If _cover Is Nothing Then
                        t.Pictures = Array.Empty(Of TagLib.IPicture)()
                    Else
                        t.Pictures = {New TagLib.Picture(New TagLib.ByteVector(_cover)) With {
                            .Type = TagLib.PictureType.FrontCover, .MimeType = "image/jpeg", .Description = "Cover"}}
                    End If
                End If
                f.Save()
            End Using
            SavedTitle = txtTitle.Text.Trim()
            SavedArtist = String.Join(", ", SplitList(txtArtist.Text))
            DialogResult = DialogResult.OK
            Close()
        Catch ex As IOException
            MessageBox.Show(Me, "The file is in use (maybe a music player has it open). Close it and try again." & vbCrLf & vbCrLf & ex.Message,
                            "Edit tags", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show(Me, "Could not save the tags:" & vbCrLf & ex.Message, "Edit tags", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>Fills album, album artist, year, track, genre, cover and lyrics from iTunes / MusicBrainz / LRCLIB.
    ''' Nothing is saved until Save is pressed.</summary>
    Private Async Sub btnFindOnline_Click(sender As Object, e As EventArgs) Handles btnFindOnline.Click
        Dim sp = OnlineInfo.SplitArtistTitle(SplitList(txtArtist.Text).FirstOrDefault(), txtTitle.Text.Trim())
        If sp.Title = "" Then
            txtTitle.Focus()
            Return
        End If
        btnFindOnline.Enabled = False
        Dim oldText = btnFindOnline.Text
        btnFindOnline.Text = "Looking…"
        Dim found As New List(Of String)
        Try
            Dim info = Await OnlineInfo.FindSongInfoAsync(sp.Artist, sp.Title, _durationS, CancellationToken.None)
            If IsDisposed Then Return
            If info IsNot Nothing Then
                If info.Album <> "" Then txtAlbum.Text = info.Album
                If info.AlbumArtist <> "" Then txtAlbumArtist.Text = info.AlbumArtist
                If info.Year > 0 Then txtYear.Text = info.Year.ToString()
                If info.Track > 0 Then txtTrack.Text = info.Track.ToString()
                If info.Genre <> "" Then txtGenre.Text = info.Genre
                If txtArtist.Text.Trim() = "" AndAlso info.Artist <> "" Then txtArtist.Text = info.Artist
                found.Add($"album info ({info.Source})")
                Dim cover = Await OnlineInfo.DownloadImageAsync(info.CoverUrl, CancellationToken.None)
                If IsDisposed Then Return
                If cover IsNot Nothing Then
                    _cover = cover
                    _coverChanged = True
                    ShowCover()
                    found.Add("cover")
                End If
            End If
            Dim lyr = Await OnlineInfo.FindLyricsAsync(sp.Artist, sp.Title, txtAlbum.Text.Trim(), _durationS, CancellationToken.None)
            If IsDisposed Then Return
            If lyr IsNot Nothing AndAlso Not lyr.IsEmpty Then
                txtLyrics.Text = lyr.BestText.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
                found.Add(If(lyr.Synced <> "", "synced lyrics", "lyrics"))
            End If
        Catch ex As Exception
            If Not IsDisposed Then MessageBox.Show(Me, "The online look-up failed:" & vbCrLf & ex.Message, "Find online", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If Not IsDisposed Then
                btnFindOnline.Enabled = True
                btnFindOnline.Text = oldText
            End If
        End Try
        If IsDisposed Then Return
        If found.Count = 0 Then
            MessageBox.Show(Me, $"Nothing found for ""{sp.Artist} – {sp.Title}"". Check the title and artist and try again.",
                            "Find online", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            lblFile.Text = "Found " & String.Join(", ", found) & " – press Save to keep them."
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Shared Function SplitList(s As String) As String()
        Return s.Split(";"c).Select(Function(x) x.Trim()).Where(Function(x) x <> "").ToArray()
    End Function

    Private Shared Function NullIfEmpty(s As String) As String
        Return If(s.Trim() = "", Nothing, s.Trim())
    End Function

    Private Sub TagEditorForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        picCover.Image?.Dispose()
    End Sub
End Class
