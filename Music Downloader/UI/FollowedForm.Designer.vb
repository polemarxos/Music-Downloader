<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FollowedForm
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
        lblIntro = New Label()
        tlpAdd = New TableLayoutPanel()
        txtUrl = New TextBox()
        btnAdd = New ThemedButton()
        chkExisting = New ThemedCheckBox()
        pnlList = New Panel()
        lblEmpty = New Label()
        lvFollowed = New PickListView()
        colOn = New ColumnHeader()
        colTitle = New ColumnHeader()
        colChecked = New ColumnHeader()
        colNew = New ColumnHeader()
        colTotal = New ColumnHeader()
        tlpBottom = New TableLayoutPanel()
        lblInfo = New Label()
        btnRemove = New ThemedButton()
        btnCheck = New ThemedButton()
        btnClose = New ThemedButton()
        tlpRoot.SuspendLayout()
        tlpAdd.SuspendLayout()
        pnlList.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(lblIntro, 0, 0)
        tlpRoot.Controls.Add(tlpAdd, 0, 1)
        tlpRoot.Controls.Add(chkExisting, 0, 2)
        tlpRoot.Controls.Add(pnlList, 0, 3)
        tlpRoot.Controls.Add(tlpBottom, 0, 4)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(12)
        tlpRoot.RowCount = 5
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' lblIntro
        '
        lblIntro.AutoSize = True
        lblIntro.Margin = New Padding(0, 0, 0, 8)
        lblIntro.Name = "lblIntro"
        lblIntro.Tag = "muted"
        lblIntro.Text = "Follow a playlist, album or channel: new songs are downloaded automatically while the app runs (also from the tray)."
        '
        ' tlpAdd
        '
        tlpAdd.AutoSize = True
        tlpAdd.ColumnCount = 2
        tlpAdd.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpAdd.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpAdd.Controls.Add(txtUrl, 0, 0)
        tlpAdd.Controls.Add(btnAdd, 1, 0)
        tlpAdd.Dock = DockStyle.Fill
        tlpAdd.Margin = New Padding(0, 0, 0, 4)
        tlpAdd.Name = "tlpAdd"
        tlpAdd.RowCount = 1
        tlpAdd.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAdd.TabIndex = 0
        '
        ' txtUrl
        '
        txtUrl.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtUrl.BorderStyle = BorderStyle.FixedSingle
        txtUrl.Font = New Font("Segoe UI", 10.5F)
        txtUrl.Margin = New Padding(0, 0, 8, 0)
        txtUrl.Name = "txtUrl"
        txtUrl.PlaceholderText = "Paste a playlist / album / channel link"
        txtUrl.TabIndex = 0
        '
        ' btnAdd
        '
        btnAdd.Margin = New Padding(0)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(110, 32)
        btnAdd.TabIndex = 1
        btnAdd.Tag = "primary"
        btnAdd.Text = "Follow"
        '
        ' chkExisting
        '
        chkExisting.AutoSize = True
        chkExisting.Margin = New Padding(0, 2, 0, 8)
        chkExisting.Name = "chkExisting"
        chkExisting.TabIndex = 1
        chkExisting.Text = "Also download the songs that are already in it (otherwise only songs added from now on)"
        '
        ' pnlList
        '
        pnlList.BorderStyle = BorderStyle.FixedSingle
        pnlList.Controls.Add(lblEmpty)
        pnlList.Controls.Add(lvFollowed)
        pnlList.Dock = DockStyle.Fill
        pnlList.Margin = New Padding(0, 0, 0, 8)
        pnlList.Name = "pnlList"
        pnlList.TabIndex = 2
        '
        ' lblEmpty
        '
        lblEmpty.Dock = DockStyle.Fill
        lblEmpty.Name = "lblEmpty"
        lblEmpty.Tag = "muted"
        lblEmpty.Text = "You don't follow anything yet."
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lvFollowed
        '
        lvFollowed.Columns.AddRange(New ColumnHeader() {colOn, colTitle, colChecked, colNew, colTotal})
        lvFollowed.Dock = DockStyle.Fill
        lvFollowed.Name = "lvFollowed"
        lvFollowed.TabIndex = 0
        lvFollowed.UseCompatibleStateImageBehavior = False
        '
        ' colOn
        '
        colOn.Text = "On"
        colOn.Width = 40
        '
        ' colTitle
        '
        colTitle.Text = "Playlist / channel"
        colTitle.Width = 330
        '
        ' colChecked
        '
        colChecked.Text = "Last checked"
        colChecked.Width = 130
        '
        ' colNew
        '
        colNew.Text = "New last time"
        colNew.Width = 100
        '
        ' colTotal
        '
        colTotal.Text = "Downloaded"
        colTotal.Width = 90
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
        tlpBottom.Controls.Add(btnRemove, 1, 0)
        tlpBottom.Controls.Add(btnCheck, 2, 0)
        tlpBottom.Controls.Add(btnClose, 3, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 3
        '
        ' lblInfo
        '
        lblInfo.Anchor = AnchorStyles.Left
        lblInfo.AutoSize = True
        lblInfo.Name = "lblInfo"
        lblInfo.Tag = "muted"
        lblInfo.Text = "Checked every 6 hours"
        '
        ' btnRemove
        '
        btnRemove.Margin = New Padding(8, 0, 0, 0)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(100, 34)
        btnRemove.TabIndex = 0
        btnRemove.Text = "Unfollow"
        '
        ' btnCheck
        '
        btnCheck.Margin = New Padding(8, 0, 0, 0)
        btnCheck.Name = "btnCheck"
        btnCheck.Size = New Size(120, 34)
        btnCheck.TabIndex = 1
        btnCheck.Text = "Check now"
        '
        ' btnClose
        '
        btnClose.Margin = New Padding(8, 0, 0, 0)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(90, 34)
        btnClose.TabIndex = 2
        btnClose.Text = "Close"
        '
        ' FollowedForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(820, 520)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(760, 400)
        Name = "FollowedForm"
        Text = "Followed playlists"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        tlpAdd.ResumeLayout(False)
        tlpAdd.PerformLayout()
        pnlList.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        tlpBottom.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblIntro As Label
    Friend WithEvents tlpAdd As TableLayoutPanel
    Friend WithEvents txtUrl As TextBox
    Friend WithEvents btnAdd As ThemedButton
    Friend WithEvents chkExisting As ThemedCheckBox
    Friend WithEvents pnlList As Panel
    Friend WithEvents lblEmpty As Label
    Friend WithEvents lvFollowed As PickListView
    Friend WithEvents colOn As ColumnHeader
    Friend WithEvents colTitle As ColumnHeader
    Friend WithEvents colChecked As ColumnHeader
    Friend WithEvents colNew As ColumnHeader
    Friend WithEvents colTotal As ColumnHeader
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents lblInfo As Label
    Friend WithEvents btnRemove As ThemedButton
    Friend WithEvents btnCheck As ThemedButton
    Friend WithEvents btnClose As ThemedButton
End Class
