<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PlaylistPreviewForm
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
        lvItems = New PickListView()
        colCheck = New ColumnHeader()
        colNum = New ColumnHeader()
        colTitle = New ColumnHeader()
        colChannel = New ColumnHeader()
        colLength = New ColumnHeader()
        pnlPlayer = New PreviewBar()
        tlpBottom = New TableLayoutPanel()
        btnAll = New ThemedButton()
        btnNone = New ThemedButton()
        lblCount = New Label()
        btnSkip = New ThemedButton()
        btnOk = New ThemedButton()
        btnCancel = New ThemedButton()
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
        tlpRoot.Controls.Add(pnlPlayer, 0, 3)
        tlpRoot.Controls.Add(tlpBottom, 0, 4)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(12)
        tlpRoot.RowCount = 5
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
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
        lblTitle.Text = "Playlist"
        '
        ' lblSub
        '
        lblSub.AutoSize = True
        lblSub.Margin = New Padding(0, 0, 0, 8)
        lblSub.Name = "lblSub"
        lblSub.Tag = "muted"
        lblSub.Text = "Untick the songs you don't want. Double-click a song to listen."
        '
        ' pnlList
        '
        pnlList.BorderStyle = BorderStyle.FixedSingle
        pnlList.Controls.Add(lvItems)
        pnlList.Dock = DockStyle.Fill
        pnlList.Margin = New Padding(0, 0, 0, 8)
        pnlList.Name = "pnlList"
        pnlList.TabIndex = 0
        '
        ' lvItems
        '
        lvItems.Columns.AddRange(New ColumnHeader() {colCheck, colNum, colTitle, colChannel, colLength})
        lvItems.Dock = DockStyle.Fill
        lvItems.Name = "lvItems"
        lvItems.TabIndex = 0
        lvItems.TitleColumn = 2
        lvItems.UseCompatibleStateImageBehavior = False
        '
        ' colCheck
        '
        colCheck.Text = ""
        colCheck.Width = 36
        '
        ' colNum
        '
        colNum.Text = "#"
        colNum.Width = 44
        '
        ' colTitle
        '
        colTitle.Text = "Title"
        colTitle.Width = 380
        '
        ' colChannel
        '
        colChannel.Text = "Channel"
        colChannel.Width = 160
        '
        ' colLength
        '
        colLength.Text = "Length"
        colLength.Width = 70
        '
        ' pnlPlayer
        ' 
        pnlPlayer.Dock = DockStyle.Fill
        pnlPlayer.Margin = New Padding(0, 0, 0, 8)
        pnlPlayer.Name = "pnlPlayer"
        pnlPlayer.Size = New Size(796, 38)
        pnlPlayer.TabIndex = 2
        ' 
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 6
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnAll, 0, 0)
        tlpBottom.Controls.Add(btnNone, 1, 0)
        tlpBottom.Controls.Add(lblCount, 2, 0)
        tlpBottom.Controls.Add(btnSkip, 3, 0)
        tlpBottom.Controls.Add(btnOk, 4, 0)
        tlpBottom.Controls.Add(btnCancel, 5, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 1
        '
        ' btnAll
        '
        btnAll.Margin = New Padding(0, 0, 6, 0)
        btnAll.Name = "btnAll"
        btnAll.Size = New Size(90, 34)
        btnAll.TabIndex = 0
        btnAll.Text = "Select all"
        '
        ' btnNone
        '
        btnNone.Margin = New Padding(0, 0, 10, 0)
        btnNone.Name = "btnNone"
        btnNone.Size = New Size(90, 34)
        btnNone.TabIndex = 1
        btnNone.Text = "Select none"
        '
        ' lblCount
        '
        lblCount.Anchor = AnchorStyles.Left
        lblCount.AutoSize = True
        lblCount.Name = "lblCount"
        lblCount.Tag = "muted"
        lblCount.Text = "0 selected"
        '
        ' btnSkip
        '
        btnSkip.Margin = New Padding(8, 0, 0, 0)
        btnSkip.Name = "btnSkip"
        btnSkip.Size = New Size(120, 34)
        btnSkip.TabIndex = 2
        btnSkip.Text = "Skip this link"
        '
        ' btnOk
        '
        btnOk.Margin = New Padding(8, 0, 0, 0)
        btnOk.Name = "btnOk"
        btnOk.Size = New Size(160, 34)
        btnOk.TabIndex = 3
        btnOk.Tag = "primary"
        btnOk.Text = "Download selected"
        '
        ' btnCancel
        '
        btnCancel.Margin = New Padding(8, 0, 0, 0)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(90, 34)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"
        '
        ' PlaylistPreviewForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(820, 620)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(700, 420)
        Name = "PlaylistPreviewForm"
        Text = "Choose songs"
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
    Friend WithEvents lvItems As PickListView
    Friend WithEvents colCheck As ColumnHeader
    Friend WithEvents colNum As ColumnHeader
    Friend WithEvents colTitle As ColumnHeader
    Friend WithEvents colChannel As ColumnHeader
    Friend WithEvents colLength As ColumnHeader
    Friend WithEvents pnlPlayer As PreviewBar
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnAll As ThemedButton
    Friend WithEvents btnNone As ThemedButton
    Friend WithEvents lblCount As Label
    Friend WithEvents btnSkip As ThemedButton
    Friend WithEvents btnOk As ThemedButton
    Friend WithEvents btnCancel As ThemedButton
End Class
