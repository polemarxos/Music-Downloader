<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DuplicatesForm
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
        lblTitle = New Label()
        lblSub = New Label()
        pnlList = New Panel()
        lblEmpty = New Label()
        lvFiles = New PickListView()
        colCheck = New ColumnHeader()
        colSong = New ColumnHeader()
        colFormat = New ColumnHeader()
        colQuality = New ColumnHeader()
        colLength = New ColumnHeader()
        colSize = New ColumnHeader()
        colFolder = New ColumnHeader()
        tlpBottom = New TableLayoutPanel()
        btnScan = New ThemedButton()
        btnPlay = New ThemedButton()
        btnFolder = New ThemedButton()
        lblCount = New Label()
        btnDelete = New ThemedButton()
        btnClose = New ThemedButton()
        tlpRoot.SuspendLayout()
        pnlList.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(lblTitle, 0, 0)
        tlpRoot.Controls.Add(lblSub, 0, 1)
        tlpRoot.Controls.Add(pnlList, 0, 2)
        tlpRoot.Controls.Add(tlpBottom, 0, 3)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(12)
        tlpRoot.RowCount = 4
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' lblTitle
        '
        lblTitle.AutoEllipsis = True
        lblTitle.Dock = DockStyle.Fill
        lblTitle.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        lblTitle.Margin = New Padding(0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(100, 26)
        lblTitle.Text = "Duplicate songs"
        '
        ' lblSub
        '
        lblSub.AutoSize = True
        lblSub.Margin = New Padding(0, 0, 0, 8)
        lblSub.Name = "lblSub"
        lblSub.Tag = "muted"
        lblSub.Text = "Looking for songs you have more than once…"
        '
        ' pnlList
        '
        pnlList.BorderStyle = BorderStyle.FixedSingle
        pnlList.Controls.Add(lblEmpty)
        pnlList.Controls.Add(lvFiles)
        pnlList.Dock = DockStyle.Fill
        pnlList.Margin = New Padding(0, 0, 0, 8)
        pnlList.Name = "pnlList"
        pnlList.TabIndex = 0
        '
        ' lblEmpty
        '
        lblEmpty.Dock = DockStyle.Fill
        lblEmpty.Name = "lblEmpty"
        lblEmpty.Tag = "muted"
        lblEmpty.Text = "Scanning…"
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lvFiles
        '
        lvFiles.Columns.AddRange(New ColumnHeader() {colCheck, colSong, colFormat, colQuality, colLength, colSize, colFolder})
        lvFiles.Dock = DockStyle.Fill
        lvFiles.Name = "lvFiles"
        lvFiles.TabIndex = 0
        lvFiles.TitleColumn = 1
        lvFiles.UseCompatibleStateImageBehavior = False
        '
        ' colCheck
        '
        colCheck.Text = ""
        colCheck.Width = 36
        '
        ' colSong
        '
        colSong.Text = "Song"
        colSong.Width = 300
        '
        ' colFormat
        '
        colFormat.Text = "Format"
        colFormat.Width = 60
        '
        ' colQuality
        '
        colQuality.Text = "Quality"
        colQuality.Width = 80
        '
        ' colLength
        '
        colLength.Text = "Length"
        colLength.Width = 60
        '
        ' colSize
        '
        colSize.Text = "Size"
        colSize.Width = 70
        '
        ' colFolder
        '
        colFolder.Text = "Folder"
        colFolder.Width = 220
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 6
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnScan, 0, 0)
        tlpBottom.Controls.Add(btnPlay, 1, 0)
        tlpBottom.Controls.Add(btnFolder, 2, 0)
        tlpBottom.Controls.Add(lblCount, 3, 0)
        tlpBottom.Controls.Add(btnDelete, 4, 0)
        tlpBottom.Controls.Add(btnClose, 5, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 1
        '
        ' btnScan
        '
        btnScan.Margin = New Padding(0, 0, 6, 0)
        btnScan.Name = "btnScan"
        btnScan.Size = New Size(110, 34)
        btnScan.TabIndex = 0
        btnScan.Text = "Scan again"
        '
        ' btnPlay
        '
        btnPlay.Margin = New Padding(0, 0, 6, 0)
        btnPlay.Name = "btnPlay"
        btnPlay.Size = New Size(80, 34)
        btnPlay.TabIndex = 1
        btnPlay.Text = "Play"
        '
        ' btnFolder
        '
        btnFolder.Margin = New Padding(0, 0, 6, 0)
        btnFolder.Name = "btnFolder"
        btnFolder.Size = New Size(120, 34)
        btnFolder.TabIndex = 2
        btnFolder.Text = "Show in folder"
        '
        ' lblCount
        '
        lblCount.Anchor = AnchorStyles.Right
        lblCount.AutoSize = True
        lblCount.Margin = New Padding(8, 0, 8, 0)
        lblCount.Name = "lblCount"
        lblCount.Tag = "muted"
        lblCount.Text = ""
        '
        ' btnDelete
        '
        btnDelete.Margin = New Padding(0, 0, 6, 0)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(190, 34)
        btnDelete.TabIndex = 3
        btnDelete.Tag = "primary"
        btnDelete.Text = "Delete ticked copies"
        '
        ' btnClose
        '
        btnClose.Margin = New Padding(0)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(90, 34)
        btnClose.TabIndex = 4
        btnClose.Text = "Close"
        '
        ' DuplicatesForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 560)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimizeBox = False
        MinimumSize = New Size(700, 400)
        Name = "DuplicatesForm"
        Text = "Duplicate songs"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        pnlList.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        tlpBottom.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents pnlList As Panel
    Friend WithEvents lblEmpty As Label
    Friend WithEvents lvFiles As PickListView
    Friend WithEvents colCheck As ColumnHeader
    Friend WithEvents colSong As ColumnHeader
    Friend WithEvents colFormat As ColumnHeader
    Friend WithEvents colQuality As ColumnHeader
    Friend WithEvents colLength As ColumnHeader
    Friend WithEvents colSize As ColumnHeader
    Friend WithEvents colFolder As ColumnHeader
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnScan As ThemedButton
    Friend WithEvents btnPlay As ThemedButton
    Friend WithEvents btnFolder As ThemedButton
    Friend WithEvents lblCount As Label
    Friend WithEvents btnDelete As ThemedButton
    Friend WithEvents btnClose As ThemedButton
End Class
