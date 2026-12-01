Imports System.Threading

''' <summary>Manage followed playlists / albums / channels. "Check now" is done by the main window (<see cref="CheckNowRequested"/>).</summary>
Public Class FollowedForm

    Private ReadOnly _store As FollowedStore
    Private ReadOnly _options As DownloadOptions
    Private ReadOnly _query As New MediaQuery()
    Private _cts As CancellationTokenSource
    Private _checkNow As Boolean

    Public ReadOnly Property CheckNowRequested As Boolean
        Get
            Return _checkNow
        End Get
    End Property

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(store As FollowedStore, options As DownloadOptions, intervalHours As Integer, canCheck As Boolean)
        InitializeComponent()
        _store = store
        _options = options
        lblInfo.Text = $"Checked every {intervalHours} hour(s) while the app is running (change in Settings)."
        btnCheck.Enabled = canCheck
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlList.BackColor = Palette.Input
        lblEmpty.BackColor = Palette.Input
    End Sub

    Private Sub FollowedForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _store IsNot Nothing Then Fill()
    End Sub

    Private Sub FollowedForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvFollowed.FitColumns()
        txtUrl.Focus()
    End Sub

    Private Sub Fill()
        lvFollowed.BeginUpdate()
        lvFollowed.Items.Clear()
        For Each f In _store.Items
            Dim lvi = lvFollowed.AddRow(New PickItem With {.Checked = f.Enabled, .Data = f, .Dimmed = Not f.Enabled},
                                        "", If(f.Title <> "", f.Title, f.Url),
                                        If(f.LastCheckedUtc = DateTime.MinValue, "never", f.LastCheckedUtc.ToLocalTime().ToString("g")),
                                        If(f.LastCheckedUtc = DateTime.MinValue, "", f.LastNewCount.ToString()),
                                        f.TotalDownloaded.ToString())
            lvi.ToolTipText = f.Url
        Next
        lvFollowed.EndUpdate()
        lblEmpty.Visible = _store.Items.Count = 0
        If lblEmpty.Visible Then lblEmpty.BringToFront() Else lvFollowed.BringToFront()
        btnRemove.Enabled = lvFollowed.SelectedItems.Count > 0
    End Sub

    Private Sub lvFollowed_CheckChanged(sender As Object, e As EventArgs) Handles lvFollowed.CheckChanged
        For Each p In lvFollowed.PickItems()
            Dim f = DirectCast(p.Data, FollowedPlaylist)
            f.Enabled = p.Checked
            p.Dimmed = Not p.Checked
        Next
        _store.Save()
        lvFollowed.Invalidate()
    End Sub

    Private Sub lvFollowed_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvFollowed.SelectedIndexChanged
        btnRemove.Enabled = lvFollowed.SelectedItems.Count > 0
    End Sub

    Private Async Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim url = txtUrl.Text.Trim()
        If url = "" OrElse _options Is Nothing Then Return
        If _store.Contains(url) Then
            MessageBox.Show(Me, "You already follow this link.", "Follow", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        btnAdd.Enabled = False
        btnAdd.Text = "Reading…"
        _cts = New CancellationTokenSource()
        Try
            Dim list = Await _query.GetListAsync(url, _options, _cts.Token)
            If IsDisposed Then Return
            If Not list.IsPlaylist Then
                MessageBox.Show(Me, "This link is a single song, not a playlist, album or channel.", "Follow",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim f As New FollowedPlaylist With {.Url = url, .Title = If(list.Title <> "", list.Title, url)}
            If Not chkExisting.Checked Then
                ' Mark what is there now as downloaded, so only new songs come in
                DownloadArchive.Add(list.Entries.Where(Function(m) m.Id <> "" AndAlso m.IeKey <> "").
                                    Select(Function(m) DownloadArchive.LineFor(m.IeKey, m.Id)))
                f.LastCheckedUtc = DateTime.UtcNow
            End If
            _store.Items.Add(f)
            _store.Save()
            txtUrl.Clear()
            Fill()
            If chkExisting.Checked Then
                _checkNow = MessageBox.Show(Me, $"Now following '{f.Title}' ({list.Entries.Count} songs)." & vbCrLf &
                                            "Download its songs now?", "Follow", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                If _checkNow Then
                    DialogResult = DialogResult.OK
                    Close()
                End If
            End If
        Catch ex As OperationCanceledException
        Catch ex As Exception
            If Not IsDisposed Then MessageBox.Show(Me, "Could not read this link:" & vbCrLf & ex.Message, "Follow", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If Not IsDisposed Then
                btnAdd.Enabled = True
                btnAdd.Text = "Follow"
            End If
        End Try
    End Sub

    Private Sub txtUrl_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUrl.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnAdd.PerformClick()
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Dim sel = lvFollowed.SelectedPickItems().Select(Function(p) DirectCast(p.Data, FollowedPlaylist)).ToList()
        If sel.Count = 0 Then Return
        If MessageBox.Show(Me, $"Stop following {sel.Count} item(s)? Songs already downloaded are kept.", "Unfollow",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Question) <> DialogResult.OK Then Return
        For Each f In sel
            _store.Items.Remove(f)
        Next
        _store.Save()
        Fill()
    End Sub

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        _checkNow = True
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FollowedForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        _cts?.Cancel()
    End Sub
End Class
