Imports System.Threading

''' <summary>
''' Search YouTube and pick songs. Shows the first 50 results after ~2 s, then loads all the
''' others in the background (YouTube gives a few hundred). Result: <see cref="SelectedUrls"/>
''' and <see cref="DownloadNow"/>.
''' </summary>
Public Class SearchForm

    Private Const FirstPage As Integer = 50

    Private ReadOnly _options As DownloadOptions
    Private ReadOnly _query As New MediaQuery()
    Private _cts As CancellationTokenSource
    Private _searching As Boolean
    Private ReadOnly _shownIds As New HashSet(Of String)(StringComparer.Ordinal)
    Private _downloadNow As Boolean

    Public ReadOnly Property SelectedUrls As New List(Of String)

    Public ReadOnly Property DownloadNow As Boolean
        Get
            Return _downloadNow
        End Get
    End Property

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(options As DownloadOptions, settings As AppSettings, ffplayPath As String, Optional initialQuery As String = "")
        InitializeComponent()
        _options = options
        txtQuery.Text = initialQuery
        pnlPlayer.Player = New PreviewPlayer(options, ffplayPath)
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlList.BackColor = Palette.Input
        lblEmpty.BackColor = Palette.Input
    End Sub

    Private Sub SearchForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvResults.FitColumns()
        txtQuery.Focus()
        If txtQuery.Text.Trim() <> "" Then btnSearch.PerformClick()
    End Sub

    ' The button is "Search" when idle and "Stop" while results are loading
    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If _searching Then
            _cts?.Cancel()
            Return
        End If
        Dim q = txtQuery.Text.Trim()
        If q = "" OrElse _options Is Nothing Then Return

        _cts = New CancellationTokenSource()
        Dim ct = _cts.Token
        SetSearching(True)
        lvResults.Items.Clear()
        _shownIds.Clear()
        ShowEmpty("Searching…")
        UpdateInfo()
        Try
            ' 1) First page – quick
            Dim first = Await _query.SearchAsync(q, FirstPage, _options, ct)
            If ct.IsCancellationRequested OrElse IsDisposed Then Return
            AddResults(first.Entries)
            ShowEmpty(If(first.Entries.Count = 0, "Nothing found.", Nothing))
            If first.Entries.Count > 0 Then pnlPlayer.Prefetch(first.Entries(0)) ' the top result is the likeliest to be played
            If first.Entries.Count < FirstPage Then Return ' that was everything

            ' 2) Everything else – YouTube only answers once it has collected all pages
            lblInfo.Text = $"{lvResults.Items.Count} shown · loading the rest…"
            Dim all = Await _query.SearchAllAsync(q, _options, ct)
            If ct.IsCancellationRequested OrElse IsDisposed Then Return
            AddResults(all.Entries)
        Catch ex As OperationCanceledException
        Catch ex As Exception
            If IsDisposed Then Return
            If lvResults.Items.Count = 0 Then
                ShowEmpty("Search failed: " & ex.Message)
            Else
                lblInfo.Text = "Could not load more results: " & ex.Message
            End If
        Finally
            If Not IsDisposed Then
                SetSearching(False)
                UpdateInfo()
            End If
        End Try
    End Sub

    ''' <summary>Adds results that are not shown yet (keeps YouTube's order).</summary>
    Private Sub AddResults(entries As IEnumerable(Of MediaEntry))
        Dim fresh = MediaQuery.OnlyNew(entries, _shownIds)
        If fresh.Count = 0 Then Return
        lvResults.BeginUpdate()
        For Each m In fresh
            lvResults.AddRow(New PickItem With {.ThumbUrl = m.ThumbnailUrl, .Data = m}, "", m.Title, m.Uploader, m.DurationText).ToolTipText = m.Url
        Next
        lvResults.EndUpdate()
        MarkOwnedAsync()
    End Sub

    ''' <summary>Greys out results that are already in the Save-to folder.</summary>
    Private Async Sub MarkOwnedAsync()
        If _options Is Nothing OrElse Not _options.SkipOwned Then Return
        Dim library = Await LibraryIndex.BuildAsync(_options.OutputDirectory)
        If IsDisposed Then Return
        lvResults.MarkOwned(library, 1)
    End Sub

    ' Selecting a song starts its look-up in the background (after a short pause, so arrowing
    ' through the list doesn't start dozens of look-ups) – double-click / Play then starts quickly.
    Private WithEvents _prefetchTimer As New System.Windows.Forms.Timer With {.Interval = 350}

    Private Sub lvResults_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvResults.SelectedIndexChanged
        _prefetchTimer.Stop()
        _prefetchTimer.Start()
    End Sub

    Private Sub _prefetchTimer_Tick(sender As Object, e As EventArgs) Handles _prefetchTimer.Tick
        _prefetchTimer.Stop()
        ' The selected song and the one after it
        Dim sel = lvResults.SelectedItems.Cast(Of ListViewItem)().FirstOrDefault()
        If sel Is Nothing Then Return
        For i = sel.Index To Math.Min(sel.Index + 1, lvResults.Items.Count - 1)
            Dim p = TryCast(lvResults.Items(i).Tag, PickItem)
            If p IsNot Nothing Then pnlPlayer.Prefetch(DirectCast(p.Data, MediaEntry))
        Next
    End Sub

    Private Sub SetSearching(value As Boolean)
        _searching = value
        btnSearch.Text = If(value, "Stop", "Search")
        btnSearch.Tag = If(value, Nothing, "primary")
        btnSearch.Invalidate()
        txtQuery.ReadOnly = value
    End Sub

    Private Sub ShowEmpty(text As String)
        If text Is Nothing Then
            lblEmpty.Visible = False
            lvResults.BringToFront()
        Else
            lblEmpty.Text = text
            lblEmpty.Visible = True
            lblEmpty.BringToFront()
        End If
    End Sub

    Private Sub lvResults_CheckChanged(sender As Object, e As EventArgs) Handles lvResults.CheckChanged
        UpdateInfo()
    End Sub

    ' Double-click (or Enter) = listen; ticking is done with the box or Space
    Private Async Sub lvResults_DoubleClick(sender As Object, e As EventArgs) Handles lvResults.DoubleClick
        Await PlaySelectedAsync()
    End Sub

    Private Async Sub lvResults_KeyDown(sender As Object, e As KeyEventArgs) Handles lvResults.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await PlaySelectedAsync()
        End If
    End Sub

    Private Async Sub pnlPlayer_PlayRequested(sender As Object, e As EventArgs) Handles pnlPlayer.PlayRequested
        Await PlaySelectedAsync()
    End Sub

    Private Async Function PlaySelectedAsync() As Task
        Dim p = lvResults.SelectedPickItems().FirstOrDefault()
        If p Is Nothing Then p = lvResults.CheckedPicks().FirstOrDefault()
        If p Is Nothing Then p = lvResults.PickItems().FirstOrDefault()
        If p Is Nothing Then Return
        Await pnlPlayer.PlayAsync(DirectCast(p.Data, MediaEntry))
    End Function

    Private Sub UpdateInfo()
        Dim n = lvResults.CheckedPicks().Count
        btnAdd.Enabled = n > 0
        btnDownload.Enabled = n > 0
        If _searching AndAlso lvResults.Items.Count > 0 Then
            lblInfo.Text = $"{lvResults.Items.Count} shown · loading the rest…" & If(n > 0, $" · {n} selected", "")
        ElseIf lvResults.Items.Count > 0 Then
            lblInfo.Text = $"{lvResults.Items.Count} results" & If(n > 0, $" · {n} selected", " · click the box or press Space to select")
        Else
            lblInfo.Text = "Tip: click the box or press Space to select."
        End If
    End Sub

    Private Sub Finish(startNow As Boolean)
        SelectedUrls.Clear()
        SelectedUrls.AddRange(lvResults.CheckedPicks().Select(Function(p) DirectCast(p.Data, MediaEntry).Url).Where(Function(u) u <> ""))
        _downloadNow = startNow
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Finish(False)
    End Sub

    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        Finish(True)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub SearchForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        _cts?.Cancel()
        _prefetchTimer.Stop()
        pnlPlayer.StopPlayback()
    End Sub
End Class
