''' <summary>Less-used options: square cover, SponsorBlock, skip owned songs, tray, notifications, followed-playlist interval, data folder.</summary>
Public Class SettingsForm

    Private ReadOnly _settings As AppSettings
    Private Shared ReadOnly Intervals As Integer() = {1, 3, 6, 12, 24}

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(settings As AppSettings)
        InitializeComponent()
        _settings = settings
        chkSquareCover.Checked = settings.SquareCover
        chkSponsorBlock.Checked = settings.SponsorBlock
        chkSkipOwned.Checked = settings.SkipOwned
        chkMinimizeToTray.Checked = settings.MinimizeToTray
        chkCloseToTray.Checked = settings.CloseToTray
        chkNotifications.Checked = settings.Notifications
        Dim i = Array.IndexOf(Intervals, settings.FollowedIntervalHours)
        cboInterval.SelectedIndex = If(i >= 0, i, 2)
        lblDataFolder.Text = "Settings, history and tools are kept in:" & vbCrLf & AppSettings.DataFolder &
            If(AppSettings.UsingFallbackFolder, vbCrLf & "(the app folder is read-only, so this fallback folder is used)", "")
    End Sub

    Private Sub btnOpenData_Click(sender As Object, e As EventArgs) Handles btnOpenData.Click
        ProcessRunner.OpenInExplorer(AppSettings.DataFolder)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        _settings.SquareCover = chkSquareCover.Checked
        _settings.SponsorBlock = chkSponsorBlock.Checked
        _settings.SkipOwned = chkSkipOwned.Checked
        _settings.MinimizeToTray = chkMinimizeToTray.Checked
        _settings.CloseToTray = chkCloseToTray.Checked
        _settings.Notifications = chkNotifications.Checked
        _settings.FollowedIntervalHours = Intervals(Math.Max(0, cboInterval.SelectedIndex))
        _settings.Save()
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
