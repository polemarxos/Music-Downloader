<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        tlpRoot = New TableLayoutPanel()
        tlpCard = New TableLayoutPanel()
        tlpHeader = New TableLayoutPanel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        tlpLinks = New TableLayoutPanel()
        txtUrls = New TextBox()
        flowLinkButtons = New FlowLayoutPanel()
        btnPaste = New ThemedButton()
        btnClearUrls = New ThemedButton()
        tlpOptions = New TableLayoutPanel()
        lblFormat = New Label()
        cboFormat = New ThemedComboBox()
        lblQuality = New Label()
        cboQuality = New ThemedComboBox()
        lblTemplate = New Label()
        cboTemplate = New ThemedComboBox()
        lblParallel = New Label()
        cboParallel = New ThemedComboBox()
        flowChecks = New FlowLayoutPanel()
        chkEmbedThumb = New ThemedCheckBox()
        chkAddMetadata = New ThemedCheckBox()
        chkPlaylistFolder = New ThemedCheckBox()
        chkSkipDownloaded = New ThemedCheckBox()
        lblCookies = New Label()
        cboCookies = New ThemedComboBox()
        tlpFolder = New TableLayoutPanel()
        lblOutputDir = New Label()
        txtOutputDir = New TextBox()
        btnBrowse = New ThemedButton()
        btnOpenFolder = New ThemedButton()
        tlpActions = New TableLayoutPanel()
        btnDownload = New ThemedButton()
        btnCancel = New ThemedButton()
        btnRetryFailed = New ThemedButton()
        btnClearList = New ThemedButton()
        btnUpdateTools = New ThemedButton()
        pnlQueue = New Panel()
        lblEmpty = New Label()
        lvQueue = New QueueListView()
        colNum = New ColumnHeader()
        colTitle = New ColumnHeader()
        colStatus = New ColumnHeader()
        colProgress = New ColumnHeader()
        colSpeed = New ColumnHeader()
        colEta = New ColumnHeader()
        cmsQueue = New ContextMenuStrip(components)
        miOpenFile = New ToolStripMenuItem()
        miShowInFolder = New ToolStripMenuItem()
        miCopyLink = New ToolStripMenuItem()
        miShowError = New ToolStripMenuItem()
        miSep1 = New ToolStripSeparator()
        miRetryItem = New ToolStripMenuItem()
        miRemoveItem = New ToolStripMenuItem()
        tlpOverall = New TableLayoutPanel()
        lblOverall = New Label()
        lnkToggleLog = New LinkLabel()
        prgOverall = New SlimProgressBar()
        rtbLog = New RichTextBox()
        ssMain = New StatusStrip()
        lblStatus = New ToolStripStatusLabel()
        lblTools = New ToolStripStatusLabel()
        tipMain = New ToolTip(components)
        flowNav = New FlowLayoutPanel()
        btnSearch = New ThemedButton()
        btnHistory = New ThemedButton()
        btnFollowed = New ThemedButton()
        btnDuplicates = New ThemedButton()
        btnSettings = New ThemedButton()
        chkTrimSilence = New ThemedCheckBox()
        chkSplitChapters = New ThemedCheckBox()
        chkPreviewPlaylists = New ThemedCheckBox()
        miEditTags = New ToolStripMenuItem()
        niTray = New NotifyIcon(components)
        cmsTray = New ContextMenuStrip(components)
        miTrayShow = New ToolStripMenuItem()
        miTrayCheck = New ToolStripMenuItem()
        miTraySep = New ToolStripSeparator()
        miTrayExit = New ToolStripMenuItem()
        flowNav.SuspendLayout()
        cmsTray.SuspendLayout()
        tlpRoot.SuspendLayout()
        tlpCard.SuspendLayout()
        tlpHeader.SuspendLayout()
        tlpLinks.SuspendLayout()
        flowLinkButtons.SuspendLayout()
        tlpOptions.SuspendLayout()
        flowChecks.SuspendLayout()
        tlpFolder.SuspendLayout()
        tlpActions.SuspendLayout()
        pnlQueue.SuspendLayout()
        cmsQueue.SuspendLayout()
        tlpOverall.SuspendLayout()
        ssMain.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(tlpHeader, 0, 0)
        tlpRoot.Controls.Add(tlpLinks, 0, 1)
        tlpRoot.Controls.Add(tlpCard, 0, 2)
        tlpRoot.Controls.Add(tlpActions, 0, 3)
        tlpRoot.Controls.Add(pnlQueue, 0, 4)
        tlpRoot.Controls.Add(tlpOverall, 0, 5)
        tlpRoot.Controls.Add(prgOverall, 0, 6)
        tlpRoot.Controls.Add(rtbLog, 0, 7)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Location = New Point(0, 0)
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(14, 10, 14, 8)
        tlpRoot.RowCount = 8
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 104F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 16F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 0F))
        tlpRoot.Size = New Size(904, 666)
        tlpRoot.TabIndex = 0
        '
        ' tlpCard
        '
        tlpCard.AutoSize = True
        tlpCard.ColumnCount = 1
        tlpCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpCard.Controls.Add(tlpOptions, 0, 0)
        tlpCard.Controls.Add(flowChecks, 0, 1)
        tlpCard.Controls.Add(tlpFolder, 0, 2)
        tlpCard.Dock = DockStyle.Fill
        tlpCard.Margin = New Padding(0, 0, 0, 10)
        tlpCard.Name = "tlpCard"
        tlpCard.Padding = New Padding(10, 10, 10, 8)
        tlpCard.RowCount = 3
        tlpCard.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCard.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCard.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCard.TabIndex = 2
        tlpCard.Tag = "card"
        '
        ' tlpHeader
        '
        tlpHeader.AutoSize = True
        tlpHeader.ColumnCount = 2
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpHeader.Controls.Add(lblTitle, 0, 0)
        tlpHeader.Controls.Add(lblSubtitle, 0, 1)
        tlpHeader.Controls.Add(flowNav, 1, 0)
        tlpHeader.SetRowSpan(flowNav, 2)
        tlpHeader.Dock = DockStyle.Fill
        tlpHeader.Margin = New Padding(0, 0, 0, 6)
        tlpHeader.Name = "tlpHeader"
        tlpHeader.RowCount = 2
        tlpHeader.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpHeader.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpHeader.TabIndex = 0
        '
        ' flowNav
        ' 
        flowNav.Anchor = AnchorStyles.Right
        flowNav.AutoSize = True
        flowNav.Controls.Add(btnSearch)
        flowNav.Controls.Add(btnHistory)
        flowNav.Controls.Add(btnFollowed)
        flowNav.Controls.Add(btnDuplicates)
        flowNav.Controls.Add(btnSettings)
        flowNav.Margin = New Padding(12, 0, 0, 0)
        flowNav.Name = "flowNav"
        flowNav.TabIndex = 2
        flowNav.WrapContents = False
        ' 
        ' btnSearch
        ' 
        btnSearch.Margin = New Padding(0, 0, 2, 0)
        btnSearch.Glyph = ChrW(&HE721)
        btnSearch.Name = "btnSearch"
        btnSearch.Tag = "subtle"
        btnSearch.Size = New Size(96, 34)
        btnSearch.TabIndex = 0
        btnSearch.Text = "Search"
        tipMain.SetToolTip(btnSearch, "Search YouTube and pick songs (Ctrl+F)")
        ' 
        ' btnHistory
        ' 
        btnHistory.Margin = New Padding(0, 0, 2, 0)
        btnHistory.Glyph = ChrW(&HE81C)
        btnHistory.Name = "btnHistory"
        btnHistory.Tag = "subtle"
        btnHistory.Size = New Size(96, 34)
        btnHistory.TabIndex = 1
        btnHistory.Text = "History"
        tipMain.SetToolTip(btnHistory, "Everything you downloaded (Ctrl+H)")
        ' 
        ' btnFollowed
        ' 
        btnFollowed.Margin = New Padding(0, 0, 2, 0)
        btnFollowed.Glyph = ChrW(&HE895)
        btnFollowed.Name = "btnFollowed"
        btnFollowed.Tag = "subtle"
        btnFollowed.Size = New Size(106, 34)
        btnFollowed.TabIndex = 2
        btnFollowed.Text = "Followed"
        tipMain.SetToolTip(btnFollowed, "Playlists and channels that download new songs automatically")
        '
        ' btnDuplicates
        '
        btnDuplicates.Margin = New Padding(0, 0, 2, 0)
        btnDuplicates.Glyph = ChrW(&HE8C8)
        btnDuplicates.Name = "btnDuplicates"
        btnDuplicates.Tag = "subtle"
        btnDuplicates.Size = New Size(118, 34)
        btnDuplicates.TabIndex = 3
        btnDuplicates.Text = "Duplicates"
        tipMain.SetToolTip(btnDuplicates, "Find songs you have more than once in the Save-to folder")
        ' 
        ' btnSettings
        ' 
        btnSettings.Margin = New Padding(0)
        btnSettings.Glyph = ChrW(&HE713)
        btnSettings.Name = "btnSettings"
        btnSettings.Tag = "subtle"
        btnSettings.Size = New Size(100, 34)
        btnSettings.TabIndex = 4
        btnSettings.Text = "Settings"
        ' 
        ' lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI Semibold", 15F, FontStyle.Bold)
        lblTitle.Margin = New Padding(0)
        lblTitle.Name = "lblTitle"
        lblTitle.TabIndex = 0
        lblTitle.Text = "Music Downloader"
        '
        ' lblSubtitle
        '
        lblSubtitle.AutoSize = True
        lblSubtitle.Margin = New Padding(1, 0, 0, 0)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.TabIndex = 1
        lblSubtitle.Tag = "muted"
        lblSubtitle.Text = "Paste links or song names, one per line — or use Search."
        '
        ' tlpLinks
        '
        tlpLinks.ColumnCount = 2
        tlpLinks.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpLinks.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpLinks.Controls.Add(txtUrls, 0, 0)
        tlpLinks.Controls.Add(flowLinkButtons, 1, 0)
        tlpLinks.Dock = DockStyle.Fill
        tlpLinks.Margin = New Padding(0, 0, 0, 6)
        tlpLinks.Name = "tlpLinks"
        tlpLinks.RowCount = 1
        tlpLinks.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpLinks.TabIndex = 1
        '
        ' txtUrls
        '
        txtUrls.AcceptsReturn = True
        txtUrls.AllowDrop = True
        txtUrls.BorderStyle = BorderStyle.FixedSingle
        txtUrls.Dock = DockStyle.Fill
        txtUrls.Font = New Font("Segoe UI", 9.75F)
        txtUrls.Margin = New Padding(0, 0, 8, 0)
        txtUrls.Multiline = True
        txtUrls.Name = "txtUrls"
        txtUrls.PlaceholderText = "Paste links from YouTube, YouTube Music, SoundCloud or Spotify – or type song names, one per line"
        txtUrls.ScrollBars = ScrollBars.Vertical
        txtUrls.TabIndex = 0
        txtUrls.WordWrap = False
        '
        ' flowLinkButtons
        '
        flowLinkButtons.AutoSize = True
        flowLinkButtons.Controls.Add(btnPaste)
        flowLinkButtons.Controls.Add(btnClearUrls)
        flowLinkButtons.Dock = DockStyle.Fill
        flowLinkButtons.FlowDirection = FlowDirection.TopDown
        flowLinkButtons.Margin = New Padding(0)
        flowLinkButtons.Name = "flowLinkButtons"
        flowLinkButtons.TabIndex = 1
        flowLinkButtons.WrapContents = False
        '
        ' btnPaste
        '
        btnPaste.Glyph = ChrW(&HE77F)
        btnPaste.Margin = New Padding(0, 0, 0, 6)
        btnPaste.Name = "btnPaste"
        btnPaste.Size = New Size(110, 32)
        btnPaste.TabIndex = 0
        btnPaste.Text = "Paste"
        tipMain.SetToolTip(btnPaste, "Paste links from the clipboard")
        '
        ' btnClearUrls
        '
        btnClearUrls.Glyph = ChrW(&HE894)
        btnClearUrls.Margin = New Padding(0)
        btnClearUrls.Name = "btnClearUrls"
        btnClearUrls.Size = New Size(110, 32)
        btnClearUrls.TabIndex = 1
        btnClearUrls.Text = "Clear"
        tipMain.SetToolTip(btnClearUrls, "Empty the box")
        '
        ' tlpOptions
        '
        tlpOptions.AutoSize = True
        tlpOptions.ColumnCount = 11
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpOptions.Controls.Add(lblFormat, 0, 0)
        tlpOptions.Controls.Add(cboFormat, 1, 0)
        tlpOptions.Controls.Add(lblQuality, 2, 0)
        tlpOptions.Controls.Add(cboQuality, 3, 0)
        tlpOptions.Controls.Add(lblTemplate, 4, 0)
        tlpOptions.Controls.Add(cboTemplate, 5, 0)
        tlpOptions.Controls.Add(lblParallel, 6, 0)
        tlpOptions.Controls.Add(cboParallel, 7, 0)
        tlpOptions.Controls.Add(lblCookies, 8, 0)
        tlpOptions.Controls.Add(cboCookies, 9, 0)
        tlpOptions.Dock = DockStyle.Fill
        tlpOptions.Margin = New Padding(0, 2, 0, 4)
        tlpOptions.Name = "tlpOptions"
        tlpOptions.RowCount = 1
        tlpOptions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpOptions.TabIndex = 2
        '
        ' lblFormat
        '
        lblFormat.Anchor = AnchorStyles.Left
        lblFormat.AutoSize = True
        lblFormat.Margin = New Padding(0, 0, 6, 0)
        lblFormat.Name = "lblFormat"
        lblFormat.TabIndex = 0
        lblFormat.Text = "Format"
        '
        ' cboFormat
        '
        cboFormat.Anchor = AnchorStyles.Left
        cboFormat.DropDownStyle = ComboBoxStyle.DropDownList
        cboFormat.Margin = New Padding(0, 3, 12, 3)
        cboFormat.Name = "cboFormat"
        cboFormat.Size = New Size(84, 26)
        cboFormat.TabIndex = 1
        tipMain.SetToolTip(cboFormat, "mp3 / m4a / opus = small files, flac / wav = lossless, best = keep original (no re-encode)")
        '
        ' lblQuality
        '
        lblQuality.Anchor = AnchorStyles.Left
        lblQuality.AutoSize = True
        lblQuality.Margin = New Padding(0, 0, 6, 0)
        lblQuality.Name = "lblQuality"
        lblQuality.TabIndex = 2
        lblQuality.Text = "Quality"
        '
        ' cboQuality
        '
        cboQuality.Anchor = AnchorStyles.Left
        cboQuality.DropDownStyle = ComboBoxStyle.DropDownList
        cboQuality.Margin = New Padding(0, 3, 12, 3)
        cboQuality.Name = "cboQuality"
        cboQuality.Size = New Size(120, 26)
        cboQuality.TabIndex = 3
        '
        ' lblTemplate
        '
        lblTemplate.Anchor = AnchorStyles.Left
        lblTemplate.AutoSize = True
        lblTemplate.Margin = New Padding(0, 0, 6, 0)
        lblTemplate.Name = "lblTemplate"
        lblTemplate.TabIndex = 4
        lblTemplate.Text = "File name"
        '
        ' cboTemplate
        '
        cboTemplate.Anchor = AnchorStyles.Left
        cboTemplate.DropDownStyle = ComboBoxStyle.DropDownList
        cboTemplate.Margin = New Padding(0, 3, 12, 3)
        cboTemplate.Name = "cboTemplate"
        cboTemplate.Size = New Size(120, 26)
        cboTemplate.TabIndex = 5
        '
        ' lblParallel
        '
        lblParallel.Anchor = AnchorStyles.Left
        lblParallel.AutoSize = True
        lblParallel.Margin = New Padding(0, 0, 6, 0)
        lblParallel.Name = "lblParallel"
        lblParallel.TabIndex = 6
        lblParallel.Text = "At once"
        ' 
        ' cboParallel
        ' 
        cboParallel.Anchor = AnchorStyles.Left
        cboParallel.Items.AddRange(New Object() {"1", "2", "3", "4"})
        cboParallel.Margin = New Padding(0, 3, 12, 3)
        cboParallel.Name = "cboParallel"
        cboParallel.Size = New Size(52, 26)
        cboParallel.TabIndex = 7
        tipMain.SetToolTip(cboParallel, "How many links are downloaded at the same time")
        '
        ' flowChecks
        '
        flowChecks.AutoSize = True
        flowChecks.Controls.Add(chkEmbedThumb)
        flowChecks.Controls.Add(chkAddMetadata)
        flowChecks.Controls.Add(chkTrimSilence)
        flowChecks.Controls.Add(chkSplitChapters)
        flowChecks.Controls.Add(chkPlaylistFolder)
        flowChecks.Controls.Add(chkPreviewPlaylists)
        flowChecks.Controls.Add(chkSkipDownloaded)
        flowChecks.Dock = DockStyle.Fill
        flowChecks.Margin = New Padding(0, 0, 0, 6)
        flowChecks.Name = "flowChecks"
        flowChecks.TabIndex = 3
        '
        ' chkEmbedThumb
        '
        chkEmbedThumb.AutoSize = True
        chkEmbedThumb.Margin = New Padding(0, 3, 16, 3)
        chkEmbedThumb.Name = "chkEmbedThumb"
        chkEmbedThumb.TabIndex = 0
        chkEmbedThumb.Text = "Cover art"
        tipMain.SetToolTip(chkEmbedThumb, "Embed the video thumbnail as album art (not possible for wav)")
        '
        ' chkAddMetadata
        '
        tipMain.SetToolTip(chkAddMetadata, "Title, artist and album tags. 'Artist - Song (Official Video)' becomes artist 'Artist', title 'Song'")
        chkAddMetadata.AutoSize = True
        chkAddMetadata.Margin = New Padding(0, 3, 16, 3)
        chkAddMetadata.Name = "chkAddMetadata"
        chkAddMetadata.TabIndex = 1
        chkAddMetadata.Text = "Clean tags"
        '
        ' chkPlaylistFolder
        '
        chkPlaylistFolder.AutoSize = True
        chkPlaylistFolder.Margin = New Padding(0, 3, 16, 3)
        chkPlaylistFolder.Name = "chkPlaylistFolder"
        chkPlaylistFolder.TabIndex = 2
        chkPlaylistFolder.Text = "Playlist folders"
        '
        ' chkSkipDownloaded
        '
        chkSkipDownloaded.AutoSize = True
        chkSkipDownloaded.Margin = New Padding(0, 3, 0, 3)
        ' 
        ' chkTrimSilence
        ' 
        chkTrimSilence.AutoSize = True
        chkTrimSilence.Margin = New Padding(0, 3, 16, 3)
        chkTrimSilence.Name = "chkTrimSilence"
        chkTrimSilence.TabIndex = 5
        chkTrimSilence.Text = "Trim silence"
        tipMain.SetToolTip(chkTrimSilence, "Remove silence at the start and end of each song (lossless, no re-encoding)")
        ' 
        ' chkSplitChapters
        ' 
        chkSplitChapters.AutoSize = True
        chkSplitChapters.Margin = New Padding(0, 3, 16, 3)
        chkSplitChapters.Name = "chkSplitChapters"
        chkSplitChapters.TabIndex = 5
        chkSplitChapters.Text = "Split chapters"
        tipMain.SetToolTip(chkSplitChapters, "Full albums and mixes with chapters are split into one file per track (lossless)")
        ' 
        ' chkPreviewPlaylists
        ' 
        chkPreviewPlaylists.AutoSize = True
        chkPreviewPlaylists.Margin = New Padding(0, 3, 16, 3)
        chkPreviewPlaylists.Name = "chkPreviewPlaylists"
        chkPreviewPlaylists.TabIndex = 6
        chkPreviewPlaylists.Text = "Preview playlists"
        tipMain.SetToolTip(chkPreviewPlaylists, "Show the songs of a playlist first so you can untick the ones you don't want")
        chkSkipDownloaded.Name = "chkSkipDownloaded"
        chkSkipDownloaded.TabIndex = 3
        chkSkipDownloaded.Text = "Skip downloaded"
        tipMain.SetToolTip(chkSkipDownloaded, "Remembers every downloaded song so it is not downloaded twice")
        '
        ' lblCookies
        ' 
        lblCookies.Anchor = AnchorStyles.Left
        lblCookies.AutoSize = True
        lblCookies.Margin = New Padding(0, 0, 6, 0)
        lblCookies.Name = "lblCookies"
        lblCookies.TabIndex = 8
        lblCookies.Text = "Login"
        ' 
        ' cboCookies
        ' 
        cboCookies.Anchor = AnchorStyles.Left
        cboCookies.Margin = New Padding(0, 3, 0, 3)
        cboCookies.Name = "cboCookies"
        cboCookies.Size = New Size(140, 26)
        cboCookies.TabIndex = 9
        tipMain.SetToolTip(cboCookies, "Use your login from a browser – needed for personalized SoundCloud mixes, private or age-restricted videos." & vbCrLf & "Firefox works best. Chrome/Edge must be fully closed and may still refuse; then use a cookies.txt file.")
        ' 
        ' tlpFolder
        '
        tlpFolder.AutoSize = True
        tlpFolder.ColumnCount = 4
        tlpFolder.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFolder.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpFolder.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFolder.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFolder.Controls.Add(lblOutputDir, 0, 0)
        tlpFolder.Controls.Add(txtOutputDir, 1, 0)
        tlpFolder.Controls.Add(btnBrowse, 2, 0)
        tlpFolder.Controls.Add(btnOpenFolder, 3, 0)
        tlpFolder.Dock = DockStyle.Fill
        tlpFolder.Margin = New Padding(0, 0, 0, 8)
        tlpFolder.Name = "tlpFolder"
        tlpFolder.RowCount = 1
        tlpFolder.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFolder.TabIndex = 4
        '
        ' lblOutputDir
        '
        lblOutputDir.Anchor = AnchorStyles.Left
        lblOutputDir.AutoSize = True
        lblOutputDir.Margin = New Padding(0, 0, 6, 0)
        lblOutputDir.Name = "lblOutputDir"
        lblOutputDir.TabIndex = 0
        lblOutputDir.Text = "Save to"
        '
        ' txtOutputDir
        '
        txtOutputDir.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtOutputDir.BorderStyle = BorderStyle.FixedSingle
        txtOutputDir.Margin = New Padding(0, 0, 8, 0)
        txtOutputDir.Name = "txtOutputDir"
        txtOutputDir.Size = New Size(500, 23)
        txtOutputDir.TabIndex = 1
        '
        ' btnBrowse
        '
        btnBrowse.Margin = New Padding(0, 0, 6, 0)
        btnBrowse.Glyph = ChrW(&HE8B7)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(100, 30)
        btnBrowse.TabIndex = 2
        btnBrowse.Text = "Browse…"
        '
        ' btnOpenFolder
        '
        btnOpenFolder.Margin = New Padding(0)
        btnOpenFolder.Glyph = ChrW(&HE838)
        btnOpenFolder.Name = "btnOpenFolder"
        btnOpenFolder.Size = New Size(110, 30)
        btnOpenFolder.TabIndex = 3
        btnOpenFolder.Text = "Open folder"
        '
        ' tlpActions
        '
        tlpActions.AutoSize = True
        tlpActions.ColumnCount = 7
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpActions.Controls.Add(btnDownload, 0, 0)
        tlpActions.Controls.Add(btnCancel, 1, 0)
        tlpActions.Controls.Add(btnRetryFailed, 2, 0)
        tlpActions.Controls.Add(btnClearList, 3, 0)
        tlpActions.Controls.Add(btnUpdateTools, 6, 0)
        tlpActions.Dock = DockStyle.Fill
        tlpActions.Margin = New Padding(0, 0, 0, 8)
        tlpActions.Name = "tlpActions"
        tlpActions.RowCount = 1
        tlpActions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpActions.TabIndex = 5
        '
        ' btnDownload
        '
        btnDownload.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        btnDownload.Margin = New Padding(0, 0, 8, 0)
        btnDownload.Glyph = ChrW(&HE896)
        btnDownload.Name = "btnDownload"
        btnDownload.Size = New Size(170, 36)
        btnDownload.TabIndex = 0
        btnDownload.Tag = "primary"
        btnDownload.Text = "Download"
        tipMain.SetToolTip(btnDownload, "Start downloading (Ctrl+Enter)")
        '
        ' btnCancel
        '
        btnCancel.Enabled = False
        btnCancel.Margin = New Padding(0, 0, 8, 0)
        btnCancel.Glyph = ChrW(&HE711)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(110, 36)
        btnCancel.TabIndex = 1
        btnCancel.Text = "Cancel"
        '
        ' btnRetryFailed
        '
        btnRetryFailed.Enabled = False
        btnRetryFailed.Margin = New Padding(0, 0, 8, 0)
        btnRetryFailed.Glyph = ChrW(&HE72C)
        btnRetryFailed.Name = "btnRetryFailed"
        btnRetryFailed.Size = New Size(130, 36)
        btnRetryFailed.TabIndex = 2
        btnRetryFailed.Text = "Retry failed"
        '
        ' btnClearList
        '
        btnClearList.Margin = New Padding(0)
        btnClearList.Glyph = ChrW(&HE74D)
        btnClearList.Name = "btnClearList"
        btnClearList.Size = New Size(116, 36)
        btnClearList.TabIndex = 3
        btnClearList.Text = "Clear list"
        '
        ' btnUpdateTools
        '
        btnUpdateTools.Margin = New Padding(0)
        btnUpdateTools.Glyph = ChrW(&HE895)
        btnUpdateTools.Name = "btnUpdateTools"
        btnUpdateTools.Size = New Size(176, 36)
        btnUpdateTools.TabIndex = 4
        btnUpdateTools.Text = "Check for updates"
        tipMain.SetToolTip(btnUpdateTools, "Check and install new versions of Music Downloader, yt-dlp, ffmpeg and Deno")
        '
        ' pnlQueue
        '
        pnlQueue.BorderStyle = BorderStyle.FixedSingle
        pnlQueue.Controls.Add(lblEmpty)
        pnlQueue.Controls.Add(lvQueue)
        pnlQueue.Dock = DockStyle.Fill
        pnlQueue.Margin = New Padding(0, 0, 0, 8)
        pnlQueue.Name = "pnlQueue"
        pnlQueue.TabIndex = 6
        '
        ' lblEmpty
        '
        lblEmpty.Dock = DockStyle.Fill
        lblEmpty.Name = "lblEmpty"
        lblEmpty.TabIndex = 1
        lblEmpty.Tag = "muted"
        lblEmpty.Text = "Your downloads will appear here." & vbCrLf & "Paste some links above and press Download."
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lvQueue
        '
        lvQueue.Columns.AddRange(New ColumnHeader() {colNum, colTitle, colStatus, colProgress, colSpeed, colEta})
        lvQueue.ContextMenuStrip = cmsQueue
        lvQueue.Dock = DockStyle.Fill
        lvQueue.Name = "lvQueue"
        lvQueue.TabIndex = 0
        lvQueue.UseCompatibleStateImageBehavior = False
        '
        ' colNum
        '
        colNum.Text = "#"
        colNum.Width = 40
        '
        ' colTitle
        '
        colTitle.Text = "Title"
        colTitle.Width = 300
        '
        ' colStatus
        '
        colStatus.Text = "Status"
        colStatus.Width = 190
        '
        ' colProgress
        '
        colProgress.Text = "Progress"
        colProgress.Width = 150
        '
        ' colSpeed
        '
        colSpeed.Text = "Speed"
        colSpeed.Width = 85
        '
        ' colEta
        '
        colEta.Text = "Time left"
        colEta.Width = 70
        '
        ' cmsQueue
        '
        cmsQueue.Items.AddRange(New ToolStripItem() {miOpenFile, miShowInFolder, miEditTags, miCopyLink, miShowError, miSep1, miRetryItem, miRemoveItem})
        cmsQueue.Name = "cmsQueue"
        '
        ' miOpenFile
        '
        miOpenFile.Name = "miOpenFile"
        miOpenFile.Text = "Play file"
        '
        ' miShowInFolder
        '
        miShowInFolder.Name = "miShowInFolder"
        miShowInFolder.Text = "Show in folder"
        '
        ' miCopyLink
        '
        miCopyLink.Name = "miCopyLink"
        miCopyLink.Text = "Copy link"
        '
        ' miShowError
        '
        miShowError.Name = "miShowError"
        miShowError.Text = "Show error…"
        '
        ' miSep1
        '
        miSep1.Name = "miSep1"
        '
        ' miRetryItem
        '
        miRetryItem.Name = "miRetryItem"
        miRetryItem.Text = "Retry"
        '
        ' miRemoveItem
        '
        miRemoveItem.Name = "miRemoveItem"
        miRemoveItem.ShortcutKeyDisplayString = "Del"
        miRemoveItem.Text = "Remove from list"
        ' 
        ' miEditTags
        ' 
        miEditTags.Name = "miEditTags"
        miEditTags.Text = "Edit tags…"
        ' 
        ' niTray
        ' 
        niTray.ContextMenuStrip = cmsTray
        niTray.Text = "Music Downloader"
        ' 
        ' cmsTray
        ' 
        cmsTray.Items.AddRange(New ToolStripItem() {miTrayShow, miTrayCheck, miTraySep, miTrayExit})
        cmsTray.Name = "cmsTray"
        ' 
        ' miTrayShow
        ' 
        miTrayShow.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        miTrayShow.Name = "miTrayShow"
        miTrayShow.Text = "Show Music Downloader"
        ' 
        ' miTrayCheck
        ' 
        miTrayCheck.Name = "miTrayCheck"
        miTrayCheck.Text = "Check followed playlists now"
        ' 
        ' miTraySep
        ' 
        miTraySep.Name = "miTraySep"
        ' 
        ' miTrayExit
        ' 
        miTrayExit.Name = "miTrayExit"
        miTrayExit.Text = "Exit"
        '
        ' tlpOverall
        '
        tlpOverall.AutoSize = True
        tlpOverall.ColumnCount = 2
        tlpOverall.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpOverall.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpOverall.Controls.Add(lblOverall, 0, 0)
        tlpOverall.Controls.Add(lnkToggleLog, 1, 0)
        tlpOverall.Dock = DockStyle.Fill
        tlpOverall.Margin = New Padding(0, 0, 0, 2)
        tlpOverall.Name = "tlpOverall"
        tlpOverall.RowCount = 1
        tlpOverall.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpOverall.TabIndex = 7
        '
        ' lblOverall
        '
        lblOverall.Anchor = AnchorStyles.Left
        lblOverall.AutoSize = True
        lblOverall.Margin = New Padding(0)
        lblOverall.Name = "lblOverall"
        lblOverall.TabIndex = 0
        lblOverall.Tag = "muted"
        lblOverall.Text = "Nothing downloading"
        '
        ' lnkToggleLog
        '
        lnkToggleLog.Anchor = AnchorStyles.Right
        lnkToggleLog.AutoSize = True
        lnkToggleLog.LinkBehavior = LinkBehavior.HoverUnderline
        lnkToggleLog.Margin = New Padding(0)
        lnkToggleLog.Name = "lnkToggleLog"
        lnkToggleLog.TabIndex = 1
        lnkToggleLog.TabStop = True
        lnkToggleLog.Text = "Show log ▾"
        '
        ' prgOverall
        '
        prgOverall.Dock = DockStyle.Fill
        prgOverall.Margin = New Padding(0, 4, 0, 4)
        prgOverall.Name = "prgOverall"
        prgOverall.TabIndex = 8
        '
        ' rtbLog
        '
        rtbLog.BorderStyle = BorderStyle.None
        rtbLog.DetectUrls = False
        rtbLog.Dock = DockStyle.Fill
        rtbLog.Font = New Font("Consolas", 9F)
        rtbLog.HideSelection = False
        rtbLog.Margin = New Padding(0, 4, 0, 0)
        rtbLog.Name = "rtbLog"
        rtbLog.ReadOnly = True
        rtbLog.TabIndex = 9
        rtbLog.Text = ""
        rtbLog.Visible = False
        rtbLog.WordWrap = False
        '
        ' ssMain
        '
        ssMain.Items.AddRange(New ToolStripItem() {lblStatus, lblTools})
        ssMain.Name = "ssMain"
        ssMain.SizingGrip = True
        ssMain.TabIndex = 1
        '
        ' lblStatus
        '
        lblStatus.Name = "lblStatus"
        lblStatus.Spring = True
        lblStatus.Text = "Starting…"
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblTools
        '
        lblTools.Name = "lblTools"
        lblTools.Text = ""
        '
        ' Form1
        '
        AllowDrop = True
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(940, 700)
        Controls.Add(tlpRoot)
        Controls.Add(ssMain)
        Font = New Font("Segoe UI", 9F)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        KeyPreview = True
        MinimumSize = New Size(920, 620)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Music Downloader"
        tlpCard.ResumeLayout(False)
        tlpCard.PerformLayout()
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        flowNav.ResumeLayout(False)
        cmsTray.ResumeLayout(False)
        tlpHeader.ResumeLayout(False)
        tlpHeader.PerformLayout()
        tlpLinks.ResumeLayout(False)
        tlpLinks.PerformLayout()
        flowLinkButtons.ResumeLayout(False)
        tlpOptions.ResumeLayout(False)
        tlpOptions.PerformLayout()
        flowChecks.ResumeLayout(False)
        flowChecks.PerformLayout()
        tlpFolder.ResumeLayout(False)
        tlpFolder.PerformLayout()
        tlpActions.ResumeLayout(False)
        pnlQueue.ResumeLayout(False)
        cmsQueue.ResumeLayout(False)
        tlpOverall.ResumeLayout(False)
        tlpOverall.PerformLayout()
        ssMain.ResumeLayout(False)
        ssMain.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents tlpCard As TableLayoutPanel
    Friend WithEvents tlpHeader As TableLayoutPanel
    Friend WithEvents flowNav As FlowLayoutPanel
    Friend WithEvents btnSearch As ThemedButton
    Friend WithEvents btnHistory As ThemedButton
    Friend WithEvents btnFollowed As ThemedButton
    Friend WithEvents btnDuplicates As ThemedButton
    Friend WithEvents btnSettings As ThemedButton
    Friend WithEvents chkTrimSilence As ThemedCheckBox
    Friend WithEvents chkSplitChapters As ThemedCheckBox
    Friend WithEvents chkPreviewPlaylists As ThemedCheckBox
    Friend WithEvents miEditTags As ToolStripMenuItem
    Friend WithEvents niTray As NotifyIcon
    Friend WithEvents cmsTray As ContextMenuStrip
    Friend WithEvents miTrayShow As ToolStripMenuItem
    Friend WithEvents miTrayCheck As ToolStripMenuItem
    Friend WithEvents miTraySep As ToolStripSeparator
    Friend WithEvents miTrayExit As ToolStripMenuItem
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents tlpLinks As TableLayoutPanel
    Friend WithEvents txtUrls As TextBox
    Friend WithEvents flowLinkButtons As FlowLayoutPanel
    Friend WithEvents btnPaste As ThemedButton
    Friend WithEvents btnClearUrls As ThemedButton
    Friend WithEvents tlpOptions As TableLayoutPanel
    Friend WithEvents lblFormat As Label
    Friend WithEvents cboFormat As ThemedComboBox
    Friend WithEvents lblQuality As Label
    Friend WithEvents cboQuality As ThemedComboBox
    Friend WithEvents lblTemplate As Label
    Friend WithEvents cboTemplate As ThemedComboBox
    Friend WithEvents lblParallel As Label
    Friend WithEvents cboParallel As ThemedComboBox
    Friend WithEvents flowChecks As FlowLayoutPanel
    Friend WithEvents chkEmbedThumb As ThemedCheckBox
    Friend WithEvents chkAddMetadata As ThemedCheckBox
    Friend WithEvents chkPlaylistFolder As ThemedCheckBox
    Friend WithEvents chkSkipDownloaded As ThemedCheckBox
    Friend WithEvents lblCookies As Label
    Friend WithEvents cboCookies As ThemedComboBox
    Friend WithEvents tlpFolder As TableLayoutPanel
    Friend WithEvents lblOutputDir As Label
    Friend WithEvents txtOutputDir As TextBox
    Friend WithEvents btnBrowse As ThemedButton
    Friend WithEvents btnOpenFolder As ThemedButton
    Friend WithEvents tlpActions As TableLayoutPanel
    Friend WithEvents btnDownload As ThemedButton
    Friend WithEvents btnCancel As ThemedButton
    Friend WithEvents btnRetryFailed As ThemedButton
    Friend WithEvents btnClearList As ThemedButton
    Friend WithEvents btnUpdateTools As ThemedButton
    Friend WithEvents pnlQueue As Panel
    Friend WithEvents lblEmpty As Label
    Friend WithEvents lvQueue As QueueListView
    Friend WithEvents colNum As ColumnHeader
    Friend WithEvents colTitle As ColumnHeader
    Friend WithEvents colStatus As ColumnHeader
    Friend WithEvents colProgress As ColumnHeader
    Friend WithEvents colSpeed As ColumnHeader
    Friend WithEvents colEta As ColumnHeader
    Friend WithEvents cmsQueue As ContextMenuStrip
    Friend WithEvents miOpenFile As ToolStripMenuItem
    Friend WithEvents miShowInFolder As ToolStripMenuItem
    Friend WithEvents miCopyLink As ToolStripMenuItem
    Friend WithEvents miShowError As ToolStripMenuItem
    Friend WithEvents miSep1 As ToolStripSeparator
    Friend WithEvents miRetryItem As ToolStripMenuItem
    Friend WithEvents miRemoveItem As ToolStripMenuItem
    Friend WithEvents tlpOverall As TableLayoutPanel
    Friend WithEvents lblOverall As Label
    Friend WithEvents lnkToggleLog As LinkLabel
    Friend WithEvents prgOverall As SlimProgressBar
    Friend WithEvents rtbLog As RichTextBox
    Friend WithEvents ssMain As StatusStrip
    Friend WithEvents lblStatus As ToolStripStatusLabel
    Friend WithEvents lblTools As ToolStripStatusLabel
    Friend WithEvents tipMain As ToolTip
End Class
