Imports System.IO

''' <summary>Everything downloaded so far: search, play, show, edit tags, download again, remove.</summary>
Public Class HistoryForm

    Private ReadOnly _history As HistoryStore
    Private ReadOnly _ffmpeg As String

    ''' <summary>Links the user wants to download again (added to the main list by the caller).</summary>
    Public ReadOnly Property RedownloadUrls As New List(Of String)

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(history As HistoryStore, ffmpegPath As String)
        InitializeComponent()
        _history = history
        _ffmpeg = ffmpegPath
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlList.BackColor = Palette.Input
        lblEmpty.BackColor = Palette.Input
    End Sub

    Private Sub HistoryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _history IsNot Nothing Then Fill()
    End Sub

    Private Sub HistoryForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvHistory.FitColumns()
        txtFilter.Focus()
    End Sub

    Private Sub Fill()
        Dim f = txtFilter.Text.Trim()
        Dim rows = _history.Entries.Where(Function(h) f = "" OrElse
                                              h.Title.Contains(f, StringComparison.CurrentCultureIgnoreCase) OrElse
                                              h.Artist.Contains(f, StringComparison.CurrentCultureIgnoreCase) OrElse
                                              h.FilePath.Contains(f, StringComparison.CurrentCultureIgnoreCase)).ToList()
        lvHistory.BeginUpdate()
        lvHistory.Items.Clear()
        For Each h In rows
            Dim missing = Not File.Exists(h.FilePath)
            Dim lvi = lvHistory.AddRow(New PickItem With {.Data = h, .Dimmed = missing},
                                       h.DateUtc.ToLocalTime().ToString("g"),
                                       If(missing, h.Title & "  (file missing)", h.Title),
                                       h.Artist, h.Format)
            lvi.ToolTipText = h.FilePath
        Next
        lvHistory.EndUpdate()
        lblCount.Text = If(f = "", $"{_history.Entries.Count} songs", $"{rows.Count} of {_history.Entries.Count} songs")
        lblEmpty.Visible = rows.Count = 0
        lblEmpty.Text = If(_history.Entries.Count = 0, "Songs you download will be listed here.", "No matches.")
        If lblEmpty.Visible Then lblEmpty.BringToFront() Else lvHistory.BringToFront()
        UpdateButtons()
    End Sub

    Private Function Selected() As List(Of HistoryEntry)
        Return lvHistory.SelectedPickItems().Select(Function(p) DirectCast(p.Data, HistoryEntry)).ToList()
    End Function

    Private Sub UpdateButtons()
        Dim sel = Selected()
        Dim oneExisting = sel.Count = 1 AndAlso File.Exists(sel(0).FilePath)
        btnPlay.Enabled = oneExisting
        btnFolder.Enabled = oneExisting
        btnTags.Enabled = oneExisting
        btnAgain.Enabled = sel.Any(Function(h) h.Url <> "")
        btnRemove.Enabled = sel.Count > 0
        btnClear.Enabled = _history.Entries.Count > 0
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Fill()
    End Sub

    Private Sub lvHistory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvHistory.SelectedIndexChanged
        UpdateButtons()
    End Sub

    Private Sub lvHistory_DoubleClick(sender As Object, e As EventArgs) Handles lvHistory.DoubleClick
        If btnPlay.Enabled Then btnPlay.PerformClick()
    End Sub

    Private Sub lvHistory_KeyDown(sender As Object, e As KeyEventArgs) Handles lvHistory.KeyDown
        If e.KeyCode = Keys.Delete AndAlso btnRemove.Enabled Then btnRemove.PerformClick()
        If e.KeyCode = Keys.Enter AndAlso btnPlay.Enabled Then btnPlay.PerformClick()
    End Sub

    Private Sub btnPlay_Click(sender As Object, e As EventArgs) Handles btnPlay.Click
        Dim h = Selected().FirstOrDefault()
        If h IsNot Nothing Then ProcessRunner.OpenFile(h.FilePath)
    End Sub

    Private Sub btnFolder_Click(sender As Object, e As EventArgs) Handles btnFolder.Click
        Dim h = Selected().FirstOrDefault()
        If h IsNot Nothing Then ProcessRunner.OpenInExplorer(h.FilePath, selectFile:=True)
    End Sub

    Private Sub btnTags_Click(sender As Object, e As EventArgs) Handles btnTags.Click
        Dim h = Selected().FirstOrDefault()
        If h Is Nothing Then Return
        Using dlg As New TagEditorForm(h.FilePath, _ffmpeg)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                If dlg.SavedTitle <> "" Then h.Title = If(dlg.SavedArtist <> "", $"{dlg.SavedArtist} - {dlg.SavedTitle}", dlg.SavedTitle)
                h.Artist = dlg.SavedArtist
                _history.Save()
                Fill()
            End If
        End Using
    End Sub

    Private Sub btnAgain_Click(sender As Object, e As EventArgs) Handles btnAgain.Click
        Dim sel = Selected().Where(Function(h) h.Url <> "").ToList()
        If sel.Count = 0 Then Return
        ' They must be allowed past "Skip songs downloaded before"
        DownloadArchive.Remove(sel.Select(Function(h) (h.ExtractorKey, h.VideoId)))
        RedownloadUrls.AddRange(sel.Select(Function(h) h.Url))
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Dim sel = Selected()
        If sel.Count = 0 Then Return
        Dim r = MessageBox.Show(Me, $"Remove {sel.Count} song(s) from the history?" & vbCrLf & vbCrLf &
                                "Yes = remove and allow downloading them again" & vbCrLf &
                                "No = remove from this list only" & vbCrLf & vbCrLf &
                                "(The music files themselves are not deleted.)",
                                "Remove from history", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
        If r = DialogResult.Cancel Then Return
        _history.Remove(sel, alsoAllowRedownload:=(r = DialogResult.Yes))
        Fill()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If MessageBox.Show(Me, "Clear the whole history list?" & vbCrLf & "(Files are not deleted, and songs stay marked as downloaded.)",
                           "Clear history", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) <> DialogResult.OK Then Return
        _history.Clear()
        Fill()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
