Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>Thin, rounded, theme-aware progress bar.</summary>
Public Class SlimProgressBar
    Inherits Control

    Private _value As Double
    Private _palette As ThemePalette = Theme.Light

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.SupportsTransparentBackColor, True)
        Height = 8
    End Sub

    ''' <summary>0 – 100</summary>
    <DefaultValue(0.0)>
    Public Property Value As Double
        Get
            Return _value
        End Get
        Set(v As Double)
            v = Math.Max(0, Math.Min(100, v))
            If Math.Abs(v - _value) > 0.01 Then
                _value = v
                Invalidate()
            End If
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Palette As ThemePalette
        Get
            Return _palette
        End Get
        Set(v As ThemePalette)
            _palette = v
            Invalidate()
        End Set
    End Property

    ''' <summary>Click position as 0–1 (only when <see cref="Seekable"/>).</summary>
    Public Event SeekRequested(fraction As Double)

    Private _seekable As Boolean

    <DefaultValue(False)>
    Public Property Seekable As Boolean
        Get
            Return _seekable
        End Get
        Set(v As Boolean)
            _seekable = v
            Cursor = If(v, Cursors.Hand, Cursors.Default)
        End Set
    End Property

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _seekable AndAlso e.Button = MouseButtons.Left AndAlso Width > 0 Then
            RaiseEvent SeekRequested(Math.Max(0, Math.Min(1, e.X / CDbl(Width))))
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, _palette.Back))
        Dim r As New RectangleF(0, 0, Width - 1, Height - 1)
        Using track = RoundedRect(r, r.Height / 2), b As New SolidBrush(_palette.Track)
            g.FillPath(b, track)
        End Using
        If _value > 0 Then
            Dim w = Math.Max(r.Height, CSng(r.Width * _value / 100))
            Using fill = RoundedRect(New RectangleF(0, 0, w, r.Height), r.Height / 2), b As New SolidBrush(_palette.Accent)
                g.FillPath(b, fill)
            End Using
        End If
    End Sub

    Friend Shared Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
        Dim gp As New GraphicsPath()
        Dim d = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
        If d <= 0 Then
            gp.AddRectangle(r)
            Return gp
        End If
        gp.AddArc(r.X, r.Y, d, d, 180, 90)
        gp.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        gp.CloseFigure()
        Return gp
    End Function
End Class

''' <summary>
''' Download queue: owner-drawn ListView with a progress bar column, coloured status
''' and themed header. Each ListViewItem.Tag is a QueueItem.
''' </summary>
Public Class QueueListView
    Inherits ListView

    Public Const ColNumber As Integer = 0
    Public Const ColTitle As Integer = 1
    Public Const ColStatus As Integer = 2
    Public Const ColProgress As Integer = 3
    Public Const ColSpeed As Integer = 4
    Public Const ColEta As Integer = 5

    Private _palette As ThemePalette = Theme.Light

    Public Sub New()
        OwnerDraw = True
        View = View.Details
        FullRowSelect = True
        HideSelection = False
        BorderStyle = BorderStyle.None
        ShowItemToolTips = True
        DoubleBuffered = True
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint, True)
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Palette As ThemePalette
        Get
            Return _palette
        End Get
        Set(v As ThemePalette)
            _palette = v
            BackColor = v.Input
            ForeColor = v.Text
            Invalidate()
        End Set
    End Property

    ''' <summary>Makes the Title column take all spare width.</summary>
    Public Sub FitColumns()
        If Columns.Count <= ColTitle Then Return
        Dim others = 0
        For i = 0 To Columns.Count - 1
            If i <> ColTitle Then others += Columns(i).Width
        Next
        Dim w = ClientSize.Width - others - 2
        Columns(ColTitle).Width = Math.Max(LogicalToDeviceUnits(160), w)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        FitColumns()
    End Sub

    Protected Overrides Sub OnDrawColumnHeader(e As DrawListViewColumnHeaderEventArgs)
        Using b As New SolidBrush(_palette.Surface)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using
        Using pen As New Pen(_palette.Border)
            e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
            If e.ColumnIndex > 0 Then e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Top + 5, e.Bounds.Left, e.Bounds.Bottom - 6)
        End Using
        Dim r = Rectangle.Inflate(e.Bounds, -6, 0)
        Dim flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
        If e.ColumnIndex = ColNumber Then flags = flags Or TextFormatFlags.HorizontalCenter
        TextRenderer.DrawText(e.Graphics, e.Header.Text, Font, r, _palette.SubText, flags)
    End Sub

    Protected Overrides Sub OnDrawItem(e As DrawListViewItemEventArgs)
        ' Drawn per sub item
    End Sub

    Protected Overrides Sub OnDrawSubItem(e As DrawListViewSubItemEventArgs)
        Dim g = e.Graphics
        Dim item = TryCast(e.Item.Tag, QueueItem)
        Dim selected = e.Item.Selected
        Dim back = If(selected, _palette.Selection, _palette.Input)
        Using b As New SolidBrush(back)
            g.FillRectangle(b, e.Bounds)
        End Using

        Dim r = Rectangle.Inflate(e.Bounds, -6, 0)
        Dim flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine

        Select Case e.ColumnIndex
            Case ColProgress
                If item IsNot Nothing Then DrawProgress(g, r, item)
            Case ColStatus
                Dim color = _palette.Text
                If item IsNot Nothing Then
                    Select Case item.Status
                        Case ItemStatus.Done : color = _palette.Success
                        Case ItemStatus.Failed : color = _palette.Danger
                        Case ItemStatus.Skipped, ItemStatus.Cancelled, ItemStatus.Waiting : color = _palette.SubText
                        Case ItemStatus.Downloading, ItemStatus.Converting, ItemStatus.Preparing : color = _palette.Accent
                    End Select
                End If
                TextRenderer.DrawText(g, e.SubItem.Text, Font, r, color, back, flags)
            Case ColNumber
                TextRenderer.DrawText(g, e.SubItem.Text, Font, r, _palette.SubText, back, flags Or TextFormatFlags.HorizontalCenter)
            Case ColSpeed, ColEta
                TextRenderer.DrawText(g, e.SubItem.Text, Font, r, _palette.SubText, back, flags Or TextFormatFlags.Right)
            Case Else
                TextRenderer.DrawText(g, e.SubItem.Text, Font, r, _palette.Text, back, flags)
        End Select

        ' Row separator
        Using pen As New Pen(Color.FromArgb(If(_palette.IsDark, 40, 25), _palette.Text))
            g.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
        End Using
    End Sub

    Private Sub DrawProgress(g As Graphics, r As Rectangle, item As QueueItem)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim barH = LogicalToDeviceUnits(6)
        Dim textW = LogicalToDeviceUnits(40)
        Dim barRect As New RectangleF(r.X, r.Y + (r.Height - barH) / 2.0F, Math.Max(10, r.Width - textW - 4), barH)
        Dim fillColor As Color
        Select Case item.Status
            Case ItemStatus.Done : fillColor = _palette.Success
            Case ItemStatus.Failed : fillColor = _palette.Danger
            Case ItemStatus.Skipped, ItemStatus.Cancelled : fillColor = _palette.SubText
            Case Else : fillColor = _palette.Accent
        End Select
        Using track = SlimProgressBar.RoundedRect(barRect, barH / 2.0F), b As New SolidBrush(_palette.Track)
            g.FillPath(b, track)
        End Using
        Dim pct = item.Percent
        If item.Status = ItemStatus.Failed Then pct = 100
        If pct > 0 Then
            Dim w = Math.Max(barH, CSng(barRect.Width * pct / 100))
            Using fill = SlimProgressBar.RoundedRect(New RectangleF(barRect.X, barRect.Y, w, barH), barH / 2.0F),
                  b As New SolidBrush(If(item.Status = ItemStatus.Failed, Color.FromArgb(110, fillColor), fillColor))
                g.FillPath(b, fill)
            End Using
        End If
        g.SmoothingMode = SmoothingMode.Default
        Dim txt = If(item.Status = ItemStatus.Waiting OrElse item.Status = ItemStatus.Failed, "", $"{Math.Floor(item.Percent):0}%")
        Dim tr As New Rectangle(CInt(barRect.Right) + 4, r.Y, textW, r.Height)
        TextRenderer.DrawText(g, txt, Font, tr, _palette.SubText, TextFormatFlags.VerticalCenter Or TextFormatFlags.Right)
    End Sub
End Class
