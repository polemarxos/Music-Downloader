<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TagEditorForm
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
        tlpCover = New TableLayoutPanel()
        picCover = New PictureBox()
        btnCover = New ThemedButton()
        btnSquare = New ThemedButton()
        btnRemoveCover = New ThemedButton()
        lblCoverInfo = New Label()
        tlpFields = New TableLayoutPanel()
        lblTitle = New Label()
        txtTitle = New TextBox()
        lblArtist = New Label()
        txtArtist = New TextBox()
        lblAlbum = New Label()
        txtAlbum = New TextBox()
        lblAlbumArtist = New Label()
        txtAlbumArtist = New TextBox()
        lblYear = New Label()
        txtYear = New TextBox()
        lblTrack = New Label()
        txtTrack = New TextBox()
        lblGenre = New Label()
        txtGenre = New TextBox()
        lblLyrics = New Label()
        txtLyrics = New TextBox()
        btnFindOnline = New ThemedButton()
        lblFile = New Label()
        tlpBottom = New TableLayoutPanel()
        btnSave = New ThemedButton()
        btnCancel = New ThemedButton()
        tlpRoot.SuspendLayout()
        tlpCover.SuspendLayout()
        CType(picCover, ComponentModel.ISupportInitialize).BeginInit()
        tlpFields.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 2
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(tlpCover, 0, 0)
        tlpRoot.Controls.Add(tlpFields, 1, 0)
        tlpRoot.Controls.Add(lblFile, 0, 1)
        tlpRoot.Controls.Add(tlpBottom, 0, 2)
        tlpRoot.SetColumnSpan(lblFile, 2)
        tlpRoot.SetColumnSpan(tlpBottom, 2)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(14)
        tlpRoot.RowCount = 3
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' tlpCover
        '
        tlpCover.AutoSize = True
        tlpCover.ColumnCount = 1
        tlpCover.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpCover.Controls.Add(picCover, 0, 0)
        tlpCover.Controls.Add(lblCoverInfo, 0, 1)
        tlpCover.Controls.Add(btnCover, 0, 2)
        tlpCover.Controls.Add(btnSquare, 0, 3)
        tlpCover.Controls.Add(btnRemoveCover, 0, 4)
        tlpCover.Margin = New Padding(0, 0, 16, 0)
        tlpCover.Name = "tlpCover"
        tlpCover.RowCount = 5
        tlpCover.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCover.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCover.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCover.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCover.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpCover.TabIndex = 0
        '
        ' picCover
        '
        picCover.Margin = New Padding(0, 0, 0, 4)
        picCover.Name = "picCover"
        picCover.Size = New Size(190, 190)
        picCover.SizeMode = PictureBoxSizeMode.Zoom
        picCover.TabStop = False
        '
        ' lblCoverInfo
        '
        lblCoverInfo.AutoSize = True
        lblCoverInfo.Margin = New Padding(0, 0, 0, 8)
        lblCoverInfo.Name = "lblCoverInfo"
        lblCoverInfo.Tag = "muted"
        lblCoverInfo.Text = "No cover"
        '
        ' btnCover
        '
        btnCover.Margin = New Padding(0, 0, 0, 6)
        btnCover.Name = "btnCover"
        btnCover.Size = New Size(190, 32)
        btnCover.TabIndex = 0
        btnCover.Text = "Change cover…"
        '
        ' btnSquare
        '
        btnSquare.Margin = New Padding(0, 0, 0, 6)
        btnSquare.Name = "btnSquare"
        btnSquare.Size = New Size(190, 32)
        btnSquare.TabIndex = 1
        btnSquare.Text = "Make square"
        '
        ' btnRemoveCover
        '
        btnRemoveCover.Margin = New Padding(0)
        btnRemoveCover.Name = "btnRemoveCover"
        btnRemoveCover.Size = New Size(190, 32)
        btnRemoveCover.TabIndex = 2
        btnRemoveCover.Text = "Remove cover"
        '
        ' tlpFields
        '
        tlpFields.ColumnCount = 2
        tlpFields.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpFields.Controls.Add(lblTitle, 0, 0)
        tlpFields.Controls.Add(txtTitle, 1, 0)
        tlpFields.Controls.Add(lblArtist, 0, 1)
        tlpFields.Controls.Add(txtArtist, 1, 1)
        tlpFields.Controls.Add(lblAlbum, 0, 2)
        tlpFields.Controls.Add(txtAlbum, 1, 2)
        tlpFields.Controls.Add(lblAlbumArtist, 0, 3)
        tlpFields.Controls.Add(txtAlbumArtist, 1, 3)
        tlpFields.Controls.Add(lblYear, 0, 4)
        tlpFields.Controls.Add(txtYear, 1, 4)
        tlpFields.Controls.Add(lblTrack, 0, 5)
        tlpFields.Controls.Add(txtTrack, 1, 5)
        tlpFields.Controls.Add(lblGenre, 0, 6)
        tlpFields.Controls.Add(txtGenre, 1, 6)
        tlpFields.Controls.Add(lblLyrics, 0, 7)
        tlpFields.Controls.Add(txtLyrics, 1, 7)
        tlpFields.Dock = DockStyle.Fill
        tlpFields.Margin = New Padding(0)
        tlpFields.Name = "tlpFields"
        tlpFields.RowCount = 8
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFields.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpFields.TabIndex = 1
        ' 
        ' lblTitle
        ' 
        lblTitle.Anchor = AnchorStyles.Left
        lblTitle.AutoSize = True
        lblTitle.Margin = New Padding(0, 0, 10, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Title"
        ' 
        ' txtTitle
        ' 
        txtTitle.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtTitle.BorderStyle = BorderStyle.FixedSingle
        txtTitle.Margin = New Padding(0, 4, 0, 4)
        txtTitle.Name = "txtTitle"
        txtTitle.TabIndex = 10
        ' 
        ' lblArtist
        ' 
        lblArtist.Anchor = AnchorStyles.Left
        lblArtist.AutoSize = True
        lblArtist.Margin = New Padding(0, 0, 10, 0)
        lblArtist.Name = "lblArtist"
        lblArtist.Text = "Artist"
        ' 
        ' txtArtist
        ' 
        txtArtist.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtArtist.BorderStyle = BorderStyle.FixedSingle
        txtArtist.Margin = New Padding(0, 4, 0, 4)
        txtArtist.Name = "txtArtist"
        txtArtist.PlaceholderText = "Several artists: separate with ;"
        txtArtist.TabIndex = 11
        ' 
        ' lblAlbum
        ' 
        lblAlbum.Anchor = AnchorStyles.Left
        lblAlbum.AutoSize = True
        lblAlbum.Margin = New Padding(0, 0, 10, 0)
        lblAlbum.Name = "lblAlbum"
        lblAlbum.Text = "Album"
        ' 
        ' txtAlbum
        ' 
        txtAlbum.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtAlbum.BorderStyle = BorderStyle.FixedSingle
        txtAlbum.Margin = New Padding(0, 4, 0, 4)
        txtAlbum.Name = "txtAlbum"
        txtAlbum.TabIndex = 12
        ' 
        ' lblAlbumArtist
        ' 
        lblAlbumArtist.Anchor = AnchorStyles.Left
        lblAlbumArtist.AutoSize = True
        lblAlbumArtist.Margin = New Padding(0, 0, 10, 0)
        lblAlbumArtist.Name = "lblAlbumArtist"
        lblAlbumArtist.Text = "Album artist"
        ' 
        ' txtAlbumArtist
        ' 
        txtAlbumArtist.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtAlbumArtist.BorderStyle = BorderStyle.FixedSingle
        txtAlbumArtist.Margin = New Padding(0, 4, 0, 4)
        txtAlbumArtist.Name = "txtAlbumArtist"
        txtAlbumArtist.TabIndex = 13
        ' 
        ' lblYear
        ' 
        lblYear.Anchor = AnchorStyles.Left
        lblYear.AutoSize = True
        lblYear.Margin = New Padding(0, 0, 10, 0)
        lblYear.Name = "lblYear"
        lblYear.Text = "Year"
        ' 
        ' txtYear
        ' 
        txtYear.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtYear.BorderStyle = BorderStyle.FixedSingle
        txtYear.Margin = New Padding(0, 4, 0, 4)
        txtYear.Name = "txtYear"
        txtYear.TabIndex = 14
        ' 
        ' lblTrack
        ' 
        lblTrack.Anchor = AnchorStyles.Left
        lblTrack.AutoSize = True
        lblTrack.Margin = New Padding(0, 0, 10, 0)
        lblTrack.Name = "lblTrack"
        lblTrack.Text = "Track #"
        ' 
        ' txtTrack
        ' 
        txtTrack.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtTrack.BorderStyle = BorderStyle.FixedSingle
        txtTrack.Margin = New Padding(0, 4, 0, 4)
        txtTrack.Name = "txtTrack"
        txtTrack.TabIndex = 15
        ' 
        ' lblGenre
        ' 
        lblGenre.Anchor = AnchorStyles.Left
        lblGenre.AutoSize = True
        lblGenre.Margin = New Padding(0, 0, 10, 0)
        lblGenre.Name = "lblGenre"
        lblGenre.Text = "Genre"
        ' 
        ' txtGenre
        ' 
        txtGenre.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtGenre.BorderStyle = BorderStyle.FixedSingle
        txtGenre.Margin = New Padding(0, 4, 0, 4)
        txtGenre.Name = "txtGenre"
        txtGenre.TabIndex = 16
        '
        ' lblLyrics
        '
        lblLyrics.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblLyrics.AutoSize = True
        lblLyrics.Margin = New Padding(0, 7, 10, 0)
        lblLyrics.Name = "lblLyrics"
        lblLyrics.Text = "Lyrics"
        '
        ' txtLyrics
        '
        txtLyrics.AcceptsReturn = True
        txtLyrics.BorderStyle = BorderStyle.FixedSingle
        txtLyrics.Dock = DockStyle.Fill
        txtLyrics.Margin = New Padding(0, 4, 0, 0)
        txtLyrics.Multiline = True
        txtLyrics.Name = "txtLyrics"
        txtLyrics.ScrollBars = ScrollBars.Vertical
        txtLyrics.TabIndex = 17
        txtLyrics.WordWrap = True
        '
        ' btnFindOnline
        '
        btnFindOnline.Anchor = AnchorStyles.Left
        btnFindOnline.Margin = New Padding(0)
        btnFindOnline.Name = "btnFindOnline"
        btnFindOnline.Size = New Size(240, 34)
        btnFindOnline.TabIndex = 2
        btnFindOnline.Text = "Find album info && lyrics online"
        '
        ' lblFile
        '
        lblFile.AutoEllipsis = True
        lblFile.Dock = DockStyle.Fill
        lblFile.Margin = New Padding(0, 10, 0, 6)
        lblFile.Name = "lblFile"
        lblFile.Size = New Size(100, 20)
        lblFile.Tag = "muted"
        lblFile.Text = "File"
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 3
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnFindOnline, 0, 0)
        tlpBottom.Controls.Add(btnSave, 1, 0)
        tlpBottom.Controls.Add(btnCancel, 2, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 2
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
        ' TagEditorForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(720, 600)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(600, 420)
        Name = "TagEditorForm"
        Text = "Edit tags"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        tlpCover.ResumeLayout(False)
        tlpCover.PerformLayout()
        CType(picCover, ComponentModel.ISupportInitialize).EndInit()
        tlpFields.ResumeLayout(False)
        tlpFields.PerformLayout()
        tlpBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub


    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents tlpCover As TableLayoutPanel
    Friend WithEvents picCover As PictureBox
    Friend WithEvents lblCoverInfo As Label
    Friend WithEvents btnCover As ThemedButton
    Friend WithEvents btnSquare As ThemedButton
    Friend WithEvents btnRemoveCover As ThemedButton
    Friend WithEvents tlpFields As TableLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents lblArtist As Label
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents lblAlbum As Label
    Friend WithEvents txtAlbum As TextBox
    Friend WithEvents lblAlbumArtist As Label
    Friend WithEvents txtAlbumArtist As TextBox
    Friend WithEvents lblYear As Label
    Friend WithEvents txtYear As TextBox
    Friend WithEvents lblTrack As Label
    Friend WithEvents txtTrack As TextBox
    Friend WithEvents lblGenre As Label
    Friend WithEvents txtGenre As TextBox
    Friend WithEvents lblLyrics As Label
    Friend WithEvents txtLyrics As TextBox
    Friend WithEvents btnFindOnline As ThemedButton
    Friend WithEvents lblFile As Label
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnSave As ThemedButton
    Friend WithEvents btnCancel As ThemedButton
End Class
