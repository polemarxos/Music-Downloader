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

    ''' <summary>The ticked songs (Spotify lists are downloaded song by song).</summary>
    <ComponentModel.Browsable(False), ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property ChosenEntries As New List(Of MediaEntry)

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Private _options As DownloadOptions

    Public Sub New(list As MediaList, url As String, remainingLinks As Integer, options As DownloadOptions, ffplayPath As String)
        InitializeComponent()
        pnlPlayer.Player = New PreviewPlayer(options, ffplayPath)
        _list = list
        _options = options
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

    Private Async Sub PlaylistPreviewForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvItems.FitColumns()
        btnOk.Focus()
        ' Get the first two songs ready right away, so the first Play starts quickly
        For Each p In lvItems.PickItems().Take(2)
            pnlPlayer.Prefetch(DirectCast(p.Data, MediaEntry))
        Next
        ' Untick the songs that are already in the Save-to folder
        If _options Is Nothing OrElse Not _options.SkipOwned Then Return
        Dim library = Await LibraryIndex.BuildAsync(_options.OutputDirectory)
        If IsDisposed Then Return
        Dim owned = lvItems.MarkOwned(library, 2)
        If owned > 0 Then
            lblSub.Text &= $" · {owned} already in your folder (unticked)"
            UpdateCount()
        End If
    End Sub

    Private Async Sub lvItems_DoubleClick(sender As Object, e As EventArgs) Handles lvItems.DoubleClick
        Await PlaySelectedAsync()
    End Sub

    Private Async Sub lvItems_KeyDown(sender As Object, e As KeyEventArgs) Handles lvItems.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await PlaySelectedAsync()
        End If
    End Sub

    Private Async Sub pnlPlayer_PlayRequested(sender As Object, e As EventArgs) Handles pnlPlayer.PlayRequested
        Await PlaySelectedAsync()
    End Sub

    Private Async Function PlaySelectedAsync() As Task
        Dim p = lvItems.SelectedPickItems().FirstOrDefault()
        If p Is Nothing Then p = lvItems.PickItems().FirstOrDefault()
        If p Is Nothing Then Return
        Await pnlPlayer.PlayAsync(DirectCast(p.Data, MediaEntry))
    End Function

    Private Sub PlaylistPreviewForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        _prefetchTimer.Stop()
        pnlPlayer.StopPlayback()
    End Sub

    ' Selecting a song starts its look-up in the background (after a short pause, so arrowing
    ' through the list doesn't start dozens of look-ups) – double-click / Play then starts quickly.
    Private WithEvents _prefetchTimer As New System.Windows.Forms.Timer With {.Interval = 350}

    Private Sub lvItems_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvItems.SelectedIndexChanged
        _prefetchTimer.Stop()
        _prefetchTimer.Start()
    End Sub

    Private Sub _prefetchTimer_Tick(sender As Object, e As EventArgs) Handles _prefetchTimer.Tick
        _prefetchTimer.Stop()
        ' The selected song and the one after it (people often play the list in order)
        Dim sel = lvItems.SelectedItems.Cast(Of ListViewItem)().FirstOrDefault()
        If sel Is Nothing Then Return
        For i = sel.Index To Math.Min(sel.Index + 1, lvItems.Items.Count - 1)
            Dim p = TryCast(lvItems.Items(i).Tag, PickItem)
            If p IsNot Nothing Then pnlPlayer.Prefetch(DirectCast(p.Data, MediaEntry))
        Next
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
        PlaylistItems = If(chosen.Count = all.Count, "", FormatHelper.CompactRanges(chosen))
        ChosenEntries.Clear()
        ChosenEntries.AddRange(all.Where(Function(p) p.Checked).Select(Function(p) DirectCast(p.Data, MediaEntry)))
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

End Class
