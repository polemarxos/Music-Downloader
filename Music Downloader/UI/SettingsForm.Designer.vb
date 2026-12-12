<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SettingsForm
    Inherits ThemedDialog

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tlpRoot = New TableLayoutPanel()
        lblMusic = New Label()
        flowMusic = New FlowLayoutPanel()
        chkSquareCover = New ThemedCheckBox()
        chkSponsorBlock = New ThemedCheckBox()
        chkSkipOwned = New ThemedCheckBox()
        chkOnlineTags = New ThemedCheckBox()
        chkLyrics = New ThemedCheckBox()
        chkLrcFile = New ThemedCheckBox()
        tlpTheme = New TableLayoutPanel()
        lblTheme = New Label()
        cboTheme = New ThemedComboBox()
        btnWhatsNew = New ThemedButton()
        lblWindow = New Label()
        chkMinimizeToTray = New ThemedCheckBox()
        chkCloseToTray = New ThemedCheckBox()
        chkNotifications = New ThemedCheckBox()
        chkAutoUpdate = New ThemedCheckBox()
        lblFollowed = New Label()
        tlpInterval = New TableLayoutPanel()
        lblInterval = New Label()
        cboInterval = New ThemedComboBox()
        lblFiles = New Label()
        lblDataFolder = New Label()
        btnOpenData = New ThemedButton()
        tlpBottom = New TableLayoutPanel()
        btnSave = New ThemedButton()
        btnCancel = New ThemedButton()
        tlpRoot.SuspendLayout()
        flowMusic.SuspendLayout()
        tlpInterval.SuspendLayout()
        tlpTheme.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(lblMusic, 0, 0)
        tlpRoot.Controls.Add(flowMusic, 0, 1)
        tlpRoot.Controls.Add(lblWindow, 0, 2)
        tlpRoot.Controls.Add(tlpTheme, 0, 3)
        tlpRoot.Controls.Add(chkMinimizeToTray, 0, 4)
        tlpRoot.Controls.Add(chkCloseToTray, 0, 5)
        tlpRoot.Controls.Add(chkNotifications, 0, 6)
        tlpRoot.Controls.Add(chkAutoUpdate, 0, 7)
        tlpRoot.Controls.Add(lblFollowed, 0, 8)
        tlpRoot.Controls.Add(tlpInterval, 0, 9)
        tlpRoot.Controls.Add(lblFiles, 0, 10)
        tlpRoot.Controls.Add(lblDataFolder, 0, 11)
        tlpRoot.Controls.Add(btnOpenData, 0, 12)
        tlpRoot.Controls.Add(tlpBottom, 0, 14)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(16, 12, 16, 12)
        tlpRoot.RowCount = 15
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' lblMusic
        '
        lblMusic.AutoSize = True
        lblMusic.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblMusic.Margin = New Padding(0, 0, 0, 4)
        lblMusic.Name = "lblMusic"
        lblMusic.Text = "Music files"
        '
        ' chkSquareCover
        '
        chkSquareCover.AutoSize = True
        chkSquareCover.Margin = New Padding(0, 2, 0, 3)
        chkSquareCover.Name = "chkSquareCover"
        chkSquareCover.TabIndex = 0
        chkSquareCover.Text = "Crop cover art to a square (like an album cover)"
        '
        ' chkSponsorBlock
        '
        chkSponsorBlock.AutoSize = True
        chkSponsorBlock.Margin = New Padding(0, 3, 0, 3)
        chkSponsorBlock.Name = "chkSponsorBlock"
        chkSponsorBlock.TabIndex = 1
        chkSponsorBlock.Text = "Cut non-music parts of music videos (intros, skits – SponsorBlock)"
        '
        ' chkSkipOwned
        '
        chkSkipOwned.AutoSize = True
        chkSkipOwned.Margin = New Padding(0, 3, 0, 3)
        chkSkipOwned.Name = "chkSkipOwned"
        chkSkipOwned.TabIndex = 2
        chkSkipOwned.Text = "Skip songs I already have in the Save-to folder (same artist and title)"
        '
        ' chkOnlineTags
        '
        chkOnlineTags.AutoSize = True
        chkOnlineTags.Margin = New Padding(0, 3, 0, 3)
        chkOnlineTags.Name = "chkOnlineTags"
        chkOnlineTags.TabIndex = 3
        chkOnlineTags.Text = "Add album, year, track number and a sharp album cover (iTunes / MusicBrainz)"
        '
        ' chkLyrics
        '
        chkLyrics.AutoSize = True
        chkLyrics.Margin = New Padding(0, 3, 0, 3)
        chkLyrics.Name = "chkLyrics"
        chkLyrics.TabIndex = 4
        chkLyrics.Text = "Add lyrics to the songs (LRCLIB) – time-synced when available"
        '
        ' chkLrcFile
        '
        chkLrcFile.AutoSize = True
        chkLrcFile.Margin = New Padding(24, 3, 0, 3)
        chkLrcFile.Name = "chkLrcFile"
        chkLrcFile.TabIndex = 5
        chkLrcFile.Text = "Also save synced lyrics as a .lrc file next to the song"
        '
        ' flowMusic
        '
        flowMusic.AutoSize = True
        flowMusic.Controls.Add(chkSquareCover)
        flowMusic.Controls.Add(chkSponsorBlock)
        flowMusic.Controls.Add(chkSkipOwned)
        flowMusic.Controls.Add(chkOnlineTags)
        flowMusic.Controls.Add(chkLyrics)
        flowMusic.Controls.Add(chkLrcFile)
        flowMusic.Dock = DockStyle.Fill
        flowMusic.FlowDirection = FlowDirection.TopDown
        flowMusic.Margin = New Padding(0, 0, 0, 10)
        flowMusic.Name = "flowMusic"
        flowMusic.TabIndex = 0
        flowMusic.WrapContents = False
        '
        ' lblWindow
        '
        lblWindow.AutoSize = True
        lblWindow.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblWindow.Margin = New Padding(0, 0, 0, 4)
        lblWindow.Name = "lblWindow"
        lblWindow.Text = "Look && window"
        '
        ' tlpTheme
        '
        tlpTheme.AutoSize = True
        tlpTheme.ColumnCount = 2
        tlpTheme.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTheme.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTheme.Controls.Add(lblTheme, 0, 0)
        tlpTheme.Controls.Add(cboTheme, 1, 0)
        tlpTheme.Margin = New Padding(0, 0, 0, 6)
        tlpTheme.Name = "tlpTheme"
        tlpTheme.RowCount = 1
        tlpTheme.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTheme.TabIndex = 1
        '
        ' lblTheme
        '
        lblTheme.Anchor = AnchorStyles.Left
        lblTheme.AutoSize = True
        lblTheme.Margin = New Padding(0, 0, 8, 0)
        lblTheme.Name = "lblTheme"
        lblTheme.Text = "Theme"
        '
        ' cboTheme
        '
        cboTheme.Anchor = AnchorStyles.Left
        cboTheme.Items.AddRange(New Object() {"Like Windows", "Light", "Dark"})
        cboTheme.Margin = New Padding(0)
        cboTheme.Name = "cboTheme"
        cboTheme.Size = New Size(150, 26)
        cboTheme.TabIndex = 0
        '
        ' chkMinimizeToTray
        '
        chkMinimizeToTray.AutoSize = True
        chkMinimizeToTray.Margin = New Padding(0, 2, 0, 2)
        chkMinimizeToTray.Name = "chkMinimizeToTray"
        chkMinimizeToTray.TabIndex = 1
        chkMinimizeToTray.Text = "Minimizing hides the window to the tray (next to the clock)"
        '
        ' chkCloseToTray
        '
        chkCloseToTray.AutoSize = True
        chkCloseToTray.Margin = New Padding(0, 2, 0, 2)
        chkCloseToTray.Name = "chkCloseToTray"
        chkCloseToTray.TabIndex = 2
        chkCloseToTray.Text = "Closing the window keeps the app running in the tray"
        '
        ' chkNotifications
        '
        chkNotifications.AutoSize = True
        chkNotifications.Margin = New Padding(0, 2, 0, 12)
        chkNotifications.Name = "chkNotifications"
        chkNotifications.TabIndex = 3
        chkNotifications.Text = "Show a Windows notification when downloads finish"
        '
        ' chkAutoUpdate
        '
        chkAutoUpdate.AutoSize = True
        chkAutoUpdate.Margin = New Padding(0, 3, 0, 3)
        chkAutoUpdate.Name = "chkAutoUpdate"
        chkAutoUpdate.TabIndex = 7
        chkAutoUpdate.Text = "Update the app and its tools automatically (at start-up and every 6 hours)"
        '
        ' lblFollowed
        '
        lblFollowed.AutoSize = True
        lblFollowed.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblFollowed.Margin = New Padding(0, 0, 0, 4)
        lblFollowed.Name = "lblFollowed"
        lblFollowed.Text = "Followed playlists"
        '
        ' tlpInterval
        '
        tlpInterval.AutoSize = True
        tlpInterval.ColumnCount = 2
        tlpInterval.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpInterval.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpInterval.Controls.Add(lblInterval, 0, 0)
        tlpInterval.Controls.Add(cboInterval, 1, 0)
        tlpInterval.Margin = New Padding(0, 0, 0, 12)
        tlpInterval.Name = "tlpInterval"
        tlpInterval.RowCount = 1
        tlpInterval.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInterval.TabIndex = 4
        '
        ' lblInterval
        '
        lblInterval.Anchor = AnchorStyles.Left
        lblInterval.AutoSize = True
        lblInterval.Margin = New Padding(0, 0, 8, 0)
        lblInterval.Name = "lblInterval"
        lblInterval.Text = "Check for new songs every"
        '
        ' cboInterval
        '
        cboInterval.Anchor = AnchorStyles.Left
        cboInterval.Items.AddRange(New Object() {"1 hour", "3 hours", "6 hours", "12 hours", "24 hours"})
        cboInterval.Margin = New Padding(0)
        cboInterval.Name = "cboInterval"
        cboInterval.Size = New Size(110, 26)
        cboInterval.TabIndex = 0
        '
        ' lblFiles
        '
        lblFiles.AutoSize = True
        lblFiles.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblFiles.Margin = New Padding(0, 0, 0, 4)
        lblFiles.Name = "lblFiles"
        lblFiles.Text = "App files"
        '
        ' lblDataFolder
        '
        lblDataFolder.AutoSize = True
        lblDataFolder.Margin = New Padding(0, 0, 0, 6)
        lblDataFolder.MaximumSize = New Size(520, 0)
        lblDataFolder.Name = "lblDataFolder"
        lblDataFolder.Tag = "muted"
        lblDataFolder.Text = "Settings, history and tools are kept in:"
        '
        ' btnOpenData
        '
        btnOpenData.Margin = New Padding(0)
        btnOpenData.Name = "btnOpenData"
        btnOpenData.Size = New Size(150, 32)
        btnOpenData.TabIndex = 5
        btnOpenData.Text = "Open this folder"
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 3
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnWhatsNew, 0, 0)
        tlpBottom.Controls.Add(btnSave, 1, 0)
        tlpBottom.Controls.Add(btnCancel, 2, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 6
        '
        ' btnWhatsNew
        '
        btnWhatsNew.Anchor = AnchorStyles.Left
        btnWhatsNew.Margin = New Padding(0)
        btnWhatsNew.Name = "btnWhatsNew"
        btnWhatsNew.Size = New Size(130, 34)
        btnWhatsNew.TabIndex = 2
        btnWhatsNew.Text = "What's new…"
        '
        ' btnSave
        '
        btnSave.Margin = New Padding(8, 0, 0, 0)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(110, 34)
        btnSave.TabIndex = 0
        btnSave.Tag = "primary"
        btnSave.Text = "Save"
        '
        ' btnCancel
        '
        btnCancel.Margin = New Padding(8, 0, 0, 0)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(90, 34)
        btnCancel.TabIndex = 1
        btnCancel.Text = "Cancel"
        '
        ' SettingsForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(620, 710)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "SettingsForm"
        Text = "Settings"
        flowMusic.ResumeLayout(False)
        flowMusic.PerformLayout()
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        tlpInterval.ResumeLayout(False)
        tlpTheme.ResumeLayout(False)
        tlpTheme.PerformLayout()
        tlpInterval.PerformLayout()
        tlpBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblMusic As Label
    Friend WithEvents flowMusic As FlowLayoutPanel
    Friend WithEvents chkSquareCover As ThemedCheckBox
    Friend WithEvents chkSponsorBlock As ThemedCheckBox
    Friend WithEvents chkSkipOwned As ThemedCheckBox
    Friend WithEvents chkOnlineTags As ThemedCheckBox
    Friend WithEvents chkLyrics As ThemedCheckBox
    Friend WithEvents chkLrcFile As ThemedCheckBox
    Friend WithEvents tlpTheme As TableLayoutPanel
    Friend WithEvents lblTheme As Label
    Friend WithEvents cboTheme As ThemedComboBox
    Friend WithEvents btnWhatsNew As ThemedButton
    Friend WithEvents lblWindow As Label
    Friend WithEvents chkMinimizeToTray As ThemedCheckBox
    Friend WithEvents chkCloseToTray As ThemedCheckBox
    Friend WithEvents chkNotifications As ThemedCheckBox
    Friend WithEvents chkAutoUpdate As ThemedCheckBox
    Friend WithEvents lblFollowed As Label
    Friend WithEvents tlpInterval As TableLayoutPanel
    Friend WithEvents lblInterval As Label
    Friend WithEvents cboInterval As ThemedComboBox
    Friend WithEvents lblFiles As Label
    Friend WithEvents lblDataFolder As Label
    Friend WithEvents btnOpenData As ThemedButton
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnSave As ThemedButton
    Friend WithEvents btnCancel As ThemedButton
End Class
