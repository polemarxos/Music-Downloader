Imports System.Threading

''' <summary>Search YouTube and pick songs. Result: <see cref="SelectedUrls"/> and <see cref="DownloadNow"/>.</summary>
Public Class SearchForm

    Private ReadOnly _options As DownloadOptions
    Private ReadOnly _settings As AppSettings
    Private ReadOnly _query As New MediaQuery()
    Private _cts As CancellationTokenSource
    Private Shared ReadOnly Counts As Integer() = {10, 20, 30, 50}

    Public ReadOnly Property SelectedUrls As New List(Of String)
    Public ReadOnly Property DownloadNow As Boolean
        Get
            Return _downloadNow
        End Get
    End Property
    Private _downloadNow As Boolean

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(options As DownloadOptions, settings As AppSettings, Optional initialQuery As String = "")
        InitializeComponent()
        _options = options
        _settings = settings
        txtQuery.Text = initialQuery
        cboCount.SelectedIndex = Math.Max(0, Array.IndexOf(Counts, settings.SearchResultCount))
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

    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim q = txtQuery.Text.Trim()
        If q = "" OrElse _options Is Nothing Then Return
        _cts?.Cancel()
        _cts = New CancellationTokenSource()
        Dim ct = _cts.Token
        Dim count = Counts(Math.Max(0, cboCount.SelectedIndex))
        _settings.SearchResultCount = count

        btnSearch.Enabled = False
        lvResults.Items.Clear()
        ShowEmpty("Searching…")
        Try
            Dim result = Await _query.SearchAsync(q, count, _options, ct)
            If ct.IsCancellationRequested OrElse IsDisposed Then Return
            lvResults.BeginUpdate()
            For Each m In result.Entries
                lvResults.AddRow(New PickItem With {.ThumbUrl = m.ThumbnailUrl, .Data = m}, "", m.Title, m.Uploader, m.DurationText).ToolTipText = m.Url
            Next
            lvResults.EndUpdate()
            ShowEmpty(If(result.Entries.Count = 0, "Nothing found.", Nothing))
            lvResults.LoadThumbnailsAsync()
            UpdateInfo()
        Catch ex As OperationCanceledException
        Catch ex As Exception
            ShowEmpty("Search failed: " & ex.Message)
        Finally
            If Not IsDisposed Then btnSearch.Enabled = True
        End Try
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

    Private Sub lvResults_DoubleClick(sender As Object, e As EventArgs) Handles lvResults.DoubleClick
        ' Double-click a title = tick it
        For Each p In lvResults.SelectedPickItems()
            p.Checked = True
        Next
        lvResults.Invalidate()
        UpdateInfo()
    End Sub

    Private Sub UpdateInfo()
        Dim n = lvResults.CheckedPicks().Count
        btnAdd.Enabled = n > 0
        btnDownload.Enabled = n > 0
        lblInfo.Text = If(n = 0, "Tip: click the box or press Space to select.", $"{n} selected")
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
    End Sub
End Class
