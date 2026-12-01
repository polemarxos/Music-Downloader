<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SearchForm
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
        tlpTop = New TableLayoutPanel()
        txtQuery = New TextBox()
        cboCount = New ThemedComboBox()
        btnSearch = New ThemedButton()
        pnlList = New Panel()
        lblEmpty = New Label()
        lvResults = New PickListView()
        colCheck = New ColumnHeader()
        colTitle = New ColumnHeader()
        colChannel = New ColumnHeader()
        colLength = New ColumnHeader()
        tlpBottom = New TableLayoutPanel()
        lblInfo = New Label()
        btnAdd = New ThemedButton()
        btnDownload = New ThemedButton()
        btnClose = New ThemedButton()
        tlpRoot.SuspendLayout()
        tlpTop.SuspendLayout()
        pnlList.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(tlpTop, 0, 0)
        tlpRoot.Controls.Add(pnlList, 0, 1)
        tlpRoot.Controls.Add(tlpBottom, 0, 2)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(12)
        tlpRoot.RowCount = 3
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' tlpTop
        '
        tlpTop.AutoSize = True
        tlpTop.ColumnCount = 3
        tlpTop.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpTop.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTop.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTop.Controls.Add(txtQuery, 0, 0)
        tlpTop.Controls.Add(cboCount, 1, 0)
        tlpTop.Controls.Add(btnSearch, 2, 0)
        tlpTop.Dock = DockStyle.Fill
        tlpTop.Margin = New Padding(0, 0, 0, 8)
        tlpTop.Name = "tlpTop"
        tlpTop.RowCount = 1
        tlpTop.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTop.TabIndex = 0
        '
        ' txtQuery
        '
        txtQuery.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtQuery.BorderStyle = BorderStyle.FixedSingle
        txtQuery.Font = New Font("Segoe UI", 11F)
        txtQuery.Margin = New Padding(0, 0, 8, 0)
        txtQuery.Name = "txtQuery"
        txtQuery.PlaceholderText = "Artist, song, album…"
        txtQuery.TabIndex = 0
        '
        ' cboCount
        '
        cboCount.Anchor = AnchorStyles.Left
        cboCount.Items.AddRange(New Object() {"10 results", "20 results", "30 results", "50 results"})
        cboCount.Margin = New Padding(0, 0, 8, 0)
        cboCount.Name = "cboCount"
        cboCount.Size = New Size(110, 26)
        cboCount.TabIndex = 1
        '
        ' btnSearch
        '
        btnSearch.Margin = New Padding(0)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(110, 32)
        btnSearch.TabIndex = 2
        btnSearch.Tag = "primary"
        btnSearch.Text = "Search"
        '
        ' pnlList
        '
        pnlList.BorderStyle = BorderStyle.FixedSingle
        pnlList.Controls.Add(lblEmpty)
        pnlList.Controls.Add(lvResults)
        pnlList.Dock = DockStyle.Fill
        pnlList.Margin = New Padding(0, 0, 0, 8)
        pnlList.Name = "pnlList"
        pnlList.TabIndex = 1
        '
        ' lblEmpty
        '
        lblEmpty.Dock = DockStyle.Fill
        lblEmpty.Name = "lblEmpty"
        lblEmpty.Tag = "muted"
        lblEmpty.Text = "Search YouTube, then tick the songs you want."
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lvResults
        '
        lvResults.Columns.AddRange(New ColumnHeader() {colCheck, colTitle, colChannel, colLength})
        lvResults.Dock = DockStyle.Fill
        lvResults.Name = "lvResults"
        lvResults.ShowThumbs = True
        lvResults.TabIndex = 0
        lvResults.UseCompatibleStateImageBehavior = False
        '
        ' colCheck
        '
        colCheck.Text = ""
        colCheck.Width = 36
        '
        ' colTitle
        '
        colTitle.Text = "Title"
        colTitle.Width = 420
        '
        ' colChannel
        '
        colChannel.Text = "Channel"
        colChannel.Width = 170
        '
        ' colLength
        '
        colLength.Text = "Length"
        colLength.Width = 70
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 4
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(lblInfo, 0, 0)
        tlpBottom.Controls.Add(btnAdd, 1, 0)
        tlpBottom.Controls.Add(btnDownload, 2, 0)
        tlpBottom.Controls.Add(btnClose, 3, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 2
        '
        ' lblInfo
        '
        lblInfo.Anchor = AnchorStyles.Left
        lblInfo.AutoSize = True
        lblInfo.Name = "lblInfo"
        lblInfo.Tag = "muted"
        lblInfo.Text = "Tip: click the box or press Space to select."
        '
        ' btnAdd
        '
        btnAdd.Enabled = False
        btnAdd.Margin = New Padding(8, 0, 0, 0)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(130, 34)
        btnAdd.TabIndex = 0
        btnAdd.Text = "Add to list"
        '
        ' btnDownload
        '
        btnDownload.Enabled = False
        btnDownload.Margin = New Padding(8, 0, 0, 0)
        btnDownload.Name = "btnDownload"
        btnDownload.Size = New Size(140, 34)
        btnDownload.TabIndex = 1
        btnDownload.Tag = "primary"
        btnDownload.Text = "Download now"
        '
        ' btnClose
        '
        btnClose.Margin = New Padding(8, 0, 0, 0)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(90, 34)
        btnClose.TabIndex = 2
        btnClose.Text = "Close"
        '
        ' SearchForm
        '
        AcceptButton = btnSearch
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(820, 600)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(640, 420)
        Name = "SearchForm"
        Text = "Search YouTube"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        tlpTop.ResumeLayout(False)
        tlpTop.PerformLayout()
        pnlList.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        tlpBottom.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents tlpTop As TableLayoutPanel
    Friend WithEvents txtQuery As TextBox
    Friend WithEvents cboCount As ThemedComboBox
    Friend WithEvents btnSearch As ThemedButton
    Friend WithEvents pnlList As Panel
    Friend WithEvents lblEmpty As Label
    Friend WithEvents lvResults As PickListView
    Friend WithEvents colCheck As ColumnHeader
    Friend WithEvents colTitle As ColumnHeader
    Friend WithEvents colChannel As ColumnHeader
    Friend WithEvents colLength As ColumnHeader
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents lblInfo As Label
    Friend WithEvents btnAdd As ThemedButton
    Friend WithEvents btnDownload As ThemedButton
    Friend WithEvents btnClose As ThemedButton
End Class
