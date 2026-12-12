''' <summary>Less-used options: square cover, SponsorBlock, skip owned songs, tray, notifications, followed-playlist interval, data folder.</summary>
Public Class SettingsForm

    Private ReadOnly _settings As AppSettings
    Private Shared ReadOnly Intervals As Integer() = {1, 3, 6, 12, 24}
    Private Shared ReadOnly ThemeModes As String() = {"System", "Light", "Dark"}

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
        chkAutoUpdate.Checked = settings.AutoUpdateTools
        chkOnlineTags.Checked = settings.OnlineTags
        chkLyrics.Checked = settings.Lyrics
        chkLrcFile.Checked = settings.LrcFile
        chkLrcFile.Enabled = settings.Lyrics
        cboTheme.SelectedIndex = Math.Max(0, Array.IndexOf(ThemeModes, settings.Theme))
        chkMinimizeToTray.Checked = settings.MinimizeToTray
        chkCloseToTray.Checked = settings.CloseToTray
        chkNotifications.Checked = settings.Notifications
        Dim i = Array.IndexOf(Intervals, settings.FollowedIntervalHours)
        cboInterval.SelectedIndex = If(i >= 0, i, 2)
        lblDataFolder.Text = "Settings, history and tools are kept in:" & vbCrLf & AppSettings.DataFolder &
            If(AppSettings.UsingFallbackFolder, vbCrLf & "(the app folder is read-only, so this fallback folder is used)", "")
    End Sub

    Private Sub chkLyrics_CheckedChanged(sender As Object, e As EventArgs) Handles chkLyrics.CheckedChanged
        chkLrcFile.Enabled = chkLyrics.Checked
    End Sub

    ' Try the theme right away; Cancel puts the old one back
    Private ReadOnly _oldTheme As String = Theme.Mode
    Private Sub cboTheme_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTheme.SelectedIndexChanged
        If _settings Is Nothing OrElse cboTheme.SelectedIndex < 0 OrElse Not IsHandleCreated Then Return
        If Theme.Mode = ThemeModes(cboTheme.SelectedIndex) Then Return
        Theme.Mode = ThemeModes(cboTheme.SelectedIndex)
        ApplyTheme()
        RaiseEvent ThemeChanged(Me, EventArgs.Empty)
    End Sub

    Public Event ThemeChanged As EventHandler

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If DialogResult <> DialogResult.OK AndAlso Theme.Mode <> _oldTheme Then
            Theme.Mode = _oldTheme
            RaiseEvent ThemeChanged(Me, EventArgs.Empty)
        End If
        MyBase.OnFormClosed(e)
    End Sub

    Private Sub btnWhatsNew_Click(sender As Object, e As EventArgs) Handles btnWhatsNew.Click
        WhatsNewForm.ShowChangelog(Me, Changelog.Embedded(), "What's new in Music Downloader", maxVersions:=6)
    End Sub

    Private Sub btnOpenData_Click(sender As Object, e As EventArgs) Handles btnOpenData.Click
        ProcessRunner.OpenInExplorer(AppSettings.DataFolder)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        _settings.SquareCover = chkSquareCover.Checked
        _settings.SponsorBlock = chkSponsorBlock.Checked
        _settings.SkipOwned = chkSkipOwned.Checked
        _settings.AutoUpdateTools = chkAutoUpdate.Checked
        _settings.OnlineTags = chkOnlineTags.Checked
        _settings.Lyrics = chkLyrics.Checked
        _settings.LrcFile = chkLrcFile.Checked
        _settings.Theme = ThemeModes(Math.Max(0, cboTheme.SelectedIndex))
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
