Public Enum PreviewChoice
    DownloadSelected
    SkipLink
    CancelAll
End Enum

''' <summary>Shows the songs of a playlist with tick boxes. Result: <see cref="Choice"/> + <see cref="PlaylistItems"/>.</summary>
Public Class PlaylistPreviewForm

    Private ReadOnly _list As MediaList
    Private _choice As PreviewChoice = PreviewChoice.CancelAll

    Public ReadOnly Property Choice As PreviewChoice
        Get
            Return _choice
        End Get
    End Property

    ''' <summary>yt-dlp --playlist-items value; "" = all songs.</summary>
    <ComponentModel.Browsable(False), ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property PlaylistItems As String = ""

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(list As MediaList, url As String, Optional remainingLinks As Integer = 0)
        InitializeComponent()
        _list = list
        lblTitle.Text = If(list.Title <> "", list.Title, url)
        lblSub.Text = $"{list.Entries.Count} songs · untick the ones you don't want" &
                      If(remainingLinks > 0, $" · {remainingLinks} more link(s) after this", "")
        Dim hasThumbs = list.Entries.Any(Function(m) m.ThumbnailUrl <> "")
        lvItems.ShowThumbs = hasThumbs
        lvItems.BeginUpdate()
        For Each m In list.Entries
            lvItems.AddRow(New PickItem With {.Checked = True, .ThumbUrl = m.ThumbnailUrl, .Data = m},
                           "", m.Index.ToString(), m.Title, m.Uploader, m.DurationText).ToolTipText = m.Url
        Next
        lvItems.EndUpdate()
        UpdateCount()
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlList.BackColor = Palette.Input
    End Sub

    Private Sub PlaylistPreviewForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvItems.FitColumns()
        lvItems.LoadThumbnailsAsync()
        btnOk.Focus()
    End Sub

    Private Sub UpdateCount()
        Dim n = lvItems.CheckedPicks().Count
        lblCount.Text = $"{n} of {lvItems.Items.Count} selected"
        btnOk.Enabled = n > 0
    End Sub

    Private Sub lvItems_CheckChanged(sender As Object, e As EventArgs) Handles lvItems.CheckChanged
        UpdateCount()
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        lvItems.SetAllChecked(True)
    End Sub

    Private Sub btnNone_Click(sender As Object, e As EventArgs) Handles btnNone.Click
        lvItems.SetAllChecked(False)
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Dim all = lvItems.PickItems()
        Dim chosen = all.Where(Function(p) p.Checked).Select(Function(p) DirectCast(p.Data, MediaEntry).Index).ToList()
        PlaylistItems = If(chosen.Count = all.Count, "", CompactRanges(chosen))
        _choice = PreviewChoice.DownloadSelected
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnSkip_Click(sender As Object, e As EventArgs) Handles btnSkip.Click
        _choice = PreviewChoice.SkipLink
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        _choice = PreviewChoice.CancelAll
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    ''' <summary>1,2,3,5,7,8 -> "1-3,5,7-8" (keeps the yt-dlp command short for big playlists).</summary>
    Public Shared Function CompactRanges(indices As List(Of Integer)) As String
        Dim sorted = indices.Distinct().OrderBy(Function(n) n).ToList()
        Dim parts As New List(Of String)
        Dim i = 0
        While i < sorted.Count
            Dim start = sorted(i)
            Dim [end] = start
            While i + 1 < sorted.Count AndAlso sorted(i + 1) = [end] + 1
                i += 1
                [end] = sorted(i)
            End While
            parts.Add(If(start = [end], start.ToString(), $"{start}-{[end]}"))
            i += 1
        End While
        Return String.Join(",", parts)
    End Function
End Class
