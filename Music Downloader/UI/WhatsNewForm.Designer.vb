<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WhatsNewForm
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
        pnlText = New Panel()
        rtbChanges = New RichTextBox()
        tlpBottom = New TableLayoutPanel()
        btnSecondary = New ThemedButton()
        btnOk = New ThemedButton()
        tlpRoot.SuspendLayout()
        pnlText.SuspendLayout()
        tlpBottom.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRoot.Controls.Add(lblTitle, 0, 0)
        tlpRoot.Controls.Add(lblSub, 0, 1)
        tlpRoot.Controls.Add(pnlText, 0, 2)
        tlpRoot.Controls.Add(tlpBottom, 0, 3)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(16, 12, 16, 12)
        tlpRoot.RowCount = 4
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpRoot.TabIndex = 0
        '
        ' lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        lblTitle.Margin = New Padding(0, 0, 0, 2)
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "What's new"
        '
        ' lblSub
        '
        lblSub.AutoSize = True
        lblSub.Margin = New Padding(0, 0, 0, 10)
        lblSub.Name = "lblSub"
        lblSub.Tag = "muted"
        lblSub.Text = "Music Downloader"
        '
        ' pnlText
        '
        pnlText.Controls.Add(rtbChanges)
        pnlText.Dock = DockStyle.Fill
        pnlText.Margin = New Padding(0, 0, 0, 12)
        pnlText.Name = "pnlText"
        pnlText.Padding = New Padding(12, 10, 6, 10)
        pnlText.Tag = "card"
        '
        ' rtbChanges
        '
        rtbChanges.BorderStyle = BorderStyle.None
        rtbChanges.DetectUrls = True
        rtbChanges.Dock = DockStyle.Fill
        rtbChanges.Font = New Font("Segoe UI", 10F)
        rtbChanges.Name = "rtbChanges"
        rtbChanges.ReadOnly = True
        rtbChanges.TabIndex = 2
        rtbChanges.TabStop = False
        '
        ' tlpBottom
        '
        tlpBottom.AutoSize = True
        tlpBottom.ColumnCount = 3
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBottom.Controls.Add(btnSecondary, 1, 0)
        tlpBottom.Controls.Add(btnOk, 2, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBottom.TabIndex = 0
        '
        ' btnSecondary
        '
        btnSecondary.Margin = New Padding(8, 0, 0, 0)
        btnSecondary.Name = "btnSecondary"
        btnSecondary.Size = New Size(130, 34)
        btnSecondary.TabIndex = 1
        btnSecondary.Text = "Later"
        btnSecondary.Visible = False
        '
        ' btnOk
        '
        btnOk.Margin = New Padding(8, 0, 0, 0)
        btnOk.Name = "btnOk"
        btnOk.Size = New Size(130, 34)
        btnOk.TabIndex = 0
        btnOk.Tag = "primary"
        btnOk.Text = "OK"
        '
        ' WhatsNewForm
        '
        AcceptButton = btnOk
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(640, 520)
        Controls.Add(tlpRoot)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(460, 360)
        Name = "WhatsNewForm"
        Text = "What's new"
        tlpRoot.ResumeLayout(False)
        tlpRoot.PerformLayout()
        pnlText.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents pnlText As Panel
    Friend WithEvents rtbChanges As RichTextBox
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents btnSecondary As ThemedButton
    Friend WithEvents btnOk As ThemedButton
End Class
