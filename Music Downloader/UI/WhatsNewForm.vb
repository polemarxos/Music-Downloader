Imports System.Text.RegularExpressions

''' <summary>
''' Shows sections of CHANGES.md in a readable way: after the app updated itself, before an update is
''' installed (Restart now / Later), and from Settings → What's new.
''' </summary>
Public Class WhatsNewForm

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(title As String, subtitle As String, sections As IList(Of (Version As String, Text As String)),
                   Optional okText As String = "OK", Optional secondaryText As String = "")
        InitializeComponent()
        lblTitle.Text = title
        Text = title
        lblSub.Text = subtitle
        btnOk.Text = okText
        btnSecondary.Text = secondaryText
        btnSecondary.Visible = secondaryText <> ""
        _sections = sections
    End Sub

    Private ReadOnly _sections As IList(Of (Version As String, Text As String))

    ''' <summary>Info only (Settings / first start after an update). Does nothing when there is nothing to show.</summary>
    Public Shared Sub ShowChangelog(owner As IWin32Window, markdown As String, title As String,
                                    Optional fromVersion As String = "", Optional maxVersions As Integer = 0)
        Dim sections = Changelog.Between(markdown, fromVersion, AppUpdater.CurrentVersion)
        If maxVersions > 0 Then sections = sections.Take(maxVersions).ToList()
        If sections.Count = 0 Then Return
        Using dlg As New WhatsNewForm(title, $"Music Downloader {AppUpdater.CurrentVersion}", sections)
            dlg.ShowDialog(owner)
        End Using
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlText.BackColor = Palette.Input
        rtbChanges.BackColor = Palette.Input
        Render()
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnSecondary_Click(sender As Object, e As EventArgs) Handles btnSecondary.Click
        DialogResult = DialogResult.No
        Close()
    End Sub

    Private Sub rtbChanges_LinkClicked(sender As Object, e As LinkClickedEventArgs) Handles rtbChanges.LinkClicked
        ProcessRunner.OpenUrl(e.LinkText)
    End Sub

    ' ---- Markdown -> simple formatted text ------------------------------------
    Private Sub Render()
        If _sections Is Nothing Then Return
        Dim p = Palette
        Dim body = rtbChanges.Font
        Using head As New Font(body.FontFamily, body.Size + 2, FontStyle.Bold), bold As New Font(body, FontStyle.Bold)
            rtbChanges.Clear()
            Dim first = True
            For Each s In _sections
                If Not first Then AppendText(vbLf, body, p.Text)
                first = False
                AppendText("Version " & s.Version & vbLf, head, p.Accent)
                For Each raw In s.Text.Replace(vbCrLf, vbLf).Split(vbLf)
                    Dim line = raw.TrimEnd()
                    If line.Trim() = "" Then Continue For
                    Dim indent = line.Length - line.TrimStart().Length
                    Dim t = line.Trim()
                    Dim prefix = ""
                    If t.StartsWith("- ") OrElse t.StartsWith("* ") Then
                        prefix = New String(" "c, indent) & If(indent > 0, "◦ ", "• ")
                        t = t.Substring(2)
                    ElseIf indent > 0 Then
                        prefix = New String(" "c, indent + 2) ' continuation of a bullet
                    End If
                    AppendText(prefix, body, p.Text)
                    AppendInline(t, body, bold, p)
                    AppendText(vbLf, body, p.Text)
                Next
            Next
            rtbChanges.SelectionStart = 0
            rtbChanges.ScrollToCaret()
        End Using
    End Sub

    ' **bold** and `code` (shown bold); everything else plain
    Private Sub AppendInline(text As String, body As Font, bold As Font, p As ThemePalette)
        Dim parts = Regex.Split(text, "(\*\*[^*]+\*\*|`[^`]+`)")
        For Each part In parts
            If part = "" Then Continue For
            If part.StartsWith("**") AndAlso part.EndsWith("**") AndAlso part.Length > 4 Then
                AppendText(part.Substring(2, part.Length - 4), bold, p.Text)
            ElseIf part.StartsWith("`") AndAlso part.EndsWith("`") AndAlso part.Length > 2 Then
                AppendText(part.Substring(1, part.Length - 2), bold, p.SubText)
            Else
                AppendText(Regex.Replace(part, "\[([^\]]+)\]\(([^)]+)\)", "$1 ($2)"), body, p.Text)
            End If
        Next
    End Sub

    Private Sub AppendText(text As String, font As Font, color As Color)
        rtbChanges.SelectionStart = rtbChanges.TextLength
        rtbChanges.SelectionLength = 0
        rtbChanges.SelectionFont = font
        rtbChanges.SelectionColor = color
        rtbChanges.AppendText(text)
    End Sub
End Class
