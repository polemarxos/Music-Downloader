<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HistoryForm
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
        txtFilter = New TextBox()
        lblCount = New Label()
        pnlList = New Panel()
        lblEmpty = New Label()
        lvHistory = New PickListView()
        colDate = New ColumnHeader()
        colTitle = New ColumnHeader()
        colArtist = New ColumnHeader()
        colFormat = New ColumnHeader()
        tlpBottom = New TableLayoutPanel()
        btnPlay = New ThemedButton()
        btnFolder = New ThemedButton()
        btnTags = New ThemedButton()
        btnAgain = New ThemedButton()
        btnRemove = New ThemedButton()
        btnClear = New ThemedButton()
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
        tlpTop.ColumnCount = 2
        tlpTop.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpTop.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTop.Controls.Add(txtFilter, 0, 0)
        tlpTop.Controls.Add(lblCount, 1, 0)
        tlpTop.Dock = DockStyle.Fill
        tlpTop.Margin = New Padding(0, 0, 0, 8)
        tlpTop.Name = "tlpTop"
        tlpTop.RowCount = 1
        tlpTop.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTop.TabIndex = 0
        '
        ' txtFilter
        '
        txtFilter.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtFilter.BorderStyle = BorderStyle.FixedSingle
        txtFilter.Font = New Font("Segoe UI", 10.5F)
        txtFilter.Margin = New Padding(0, 0, 12, 0)
        txtFilter.Name = "txtFilter"
        txtFilter.PlaceholderText = "Search your downloads…"
        txtFilter.TabIndex = 0
        '
        ' lblCount
        '
        lblCount.Anchor = AnchorStyles.Right
        lblCount.AutoSize = True
        lblCount.Name = "lblCount"
        lblCount.Tag = "muted"
        lblCount.Text = "0 songs"
        '
        ' pnlList
        '
        pnlList.BorderStyle = BorderStyle.FixedSingle
        pnlList.Controls.Add(lblEmpty)
        pnlList.Controls.Add(lvHistory)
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
        lblEmpty.Text = "Songs you download will be listed here."
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lvHistory
        '
        lvHistory.Columns.AddRange(New ColumnHeader() {colDate, colTitle, colArtist, colFormat})
        lvHistory.Dock = DockStyle.Fill
        lvHistory.Name = "lvHistory"
        lvHistory.ShowChecks = False
        lvHistory.TabIndex = 0
        lvHistory.UseCompatibleStateImageBehavior = False
        '
        ' colDate
        '
        colDate.Text = "Date"
        colDate.Width = 120
        '
        ' colTitle
        '
        colTitle.Text = "Title"
        colTitle.Width = 360
        '
        ' colArtist
        '
        colArtist.Text = "Artist"
        colArtist.Width = 170
        '
        ' colFormat
        '
        colFormat.Text = "Format"
        colFormat.Width = 64
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 8
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnPlay, 0, 0)
        tlpBottom.Controls.Add(btnFolder, 1, 0)
        tlpBottom.Controls.Add(btnTags, 2, 0)
        tlpBottom.Controls.Add(btnAgain, 3, 0)
        tlpBottom.Controls.Add(btnRemove, 4, 0)
        tlpBottom.Controls.Add(btnClear, 6, 0)
        tlpBottom.Controls.Add(btnClose, 7, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 2
        '
        ' btnPlay
        '
        btnPlay.Margin = New Padding(0, 0, 6, 0)
        btnPlay.Name = "btnPlay"
        btnPlay.Size = New Size(80, 34)
        btnPlay.TabIndex = 0
        btnPlay.Text = "Play"
        '
        ' btnFolder
        '
        btnFolder.Margin = New Padding(0, 0, 6, 0)
        btnFolder.Name = "btnFolder"
        btnFolder.Size = New Size(120, 34)
        btnFolder.TabIndex = 1
        btnFolder.Text = "Show in folder"
        '
        ' btnTags
        '
        btnTags.Margin = New Padding(0, 0, 6, 0)
        btnTags.Name = "btnTags"
        btnTags.Size = New Size(100, 34)
        btnTags.TabIndex = 2
        btnTags.Text = "Edit tags…"
        '
        ' btnAgain
        '
        btnAgain.Margin = New Padding(0, 0, 6, 0)
        btnAgain.Name = "btnAgain"
        btnAgain.Size = New Size(130, 34)
        btnAgain.TabIndex = 3
        btnAgain.Text = "Download again"
        '
        ' btnRemove
        '
        btnRemove.Margin = New Padding(0)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(100, 34)
        btnRemove.TabIndex = 4
        btnRemove.Text = "Remove…"
        '
        ' btnClear
        '
        btnClear.Margin = New Padding(8, 0, 0, 0)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(100, 34)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear all…"
        '
        ' btnClose
        '
        btnClose.Margin = New Padding(8, 0, 0, 0)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(90, 34)
        btnClose.TabIndex = 6
        btnClose.Tag = "primary"
        btnClose.Text = "Close"
        '
        ' HistoryForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 600)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(860, 420)
        Name = "HistoryForm"
        Text = "Download history"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        tlpTop.ResumeLayout(False)
        tlpTop.PerformLayout()
        pnlList.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents tlpTop As TableLayoutPanel
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents lblCount As Label
    Friend WithEvents pnlList As Panel
    Friend WithEvents lblEmpty As Label
    Friend WithEvents lvHistory As PickListView
    Friend WithEvents colDate As ColumnHeader
    Friend WithEvents colTitle As ColumnHeader
    Friend WithEvents colArtist As ColumnHeader
    Friend WithEvents colFormat As ColumnHeader
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnPlay As ThemedButton
    Friend WithEvents btnFolder As ThemedButton
    Friend WithEvents btnTags As ThemedButton
    Friend WithEvents btnAgain As ThemedButton
    Friend WithEvents btnRemove As ThemedButton
    Friend WithEvents btnClear As ThemedButton
    Friend WithEvents btnClose As ThemedButton
End Class
