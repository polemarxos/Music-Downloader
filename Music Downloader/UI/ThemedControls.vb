Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>Shared painting helpers for the themed controls.</summary>
Friend Module ThemePaint
    Public Function Blend(a As Color, b As Color, amount As Double) As Color
        ' Work in Integer/Double: Byte - Byte stays Byte in VB and overflows when negative
        amount = Math.Max(0.0, Math.Min(1.0, amount))
        Dim mix = Function(x As Integer, y As Integer) CInt(Math.Round(x + (y - x) * amount))
        Return Color.FromArgb(mix(a.R, b.R), mix(a.G, b.G), mix(a.B, b.B))
    End Function

    Public Function ParentBack(c As Control, p As ThemePalette) As Color
        Dim parent = c.Parent
        While parent IsNot Nothing AndAlso parent.BackColor = Color.Transparent
            parent = parent.Parent
        End While
        Return If(parent IsNot Nothing, parent.BackColor, p.Back)
    End Function

    Public Sub FillRounded(g As Graphics, r As RectangleF, radius As Single, fill As Color, border As Color)
        Using path = SlimProgressBar.RoundedRect(r, radius)
            Using b As New SolidBrush(fill)
                g.FillPath(b, path)
            End Using
            If border <> Color.Empty Then
                Using pen As New Pen(border)
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using
    End Sub
End Module

''' <summary>Rounded flat button with hover / pressed / disabled states. Tag = "primary" gives the accent style.</summary>
Public Class ThemedButton
    Inherits Button

    Private _palette As ThemePalette = Theme.Light
    Private _hover As Boolean
    Private _pressed As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Cursor = Cursors.Hand
    End Sub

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

    Private ReadOnly Property IsPrimary As Boolean
        Get
            Return TryCast(Tag, String) = "primary"
        End Get
    End Property

    ' Tag = "subtle": a toolbar button – no box until the mouse is over it
    Private ReadOnly Property IsSubtle As Boolean
        Get
            Return TryCast(Tag, String) = "subtle"
        End Get
    End Property

    Private _glyph As String = ""

    ''' <summary>An icon from Windows' own icon font (Segoe Fluent Icons / Segoe MDL2 Assets), e.g. ChrW(&amp;HE721) for search.
    ''' Drawn before the text, or alone when there is no text.</summary>
    <DefaultValue("")>
    Public Property Glyph As String
        Get
            Return _glyph
        End Get
        Set(v As String)
            _glyph = If(v, "")
            Invalidate()
        End Set
    End Property

    Private Shared _iconFamily As String
    ''' <summary>Windows 11: Segoe Fluent Icons; Windows 10: Segoe MDL2 Assets (same code points).</summary>
    Friend Shared ReadOnly Property IconFamily As String
        Get
            If _iconFamily Is Nothing Then
                Using fonts As New Drawing.Text.InstalledFontCollection()
                    Dim names = fonts.Families.Select(Function(f) f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase)
                    _iconFamily = If(names.Contains("Segoe Fluent Icons"), "Segoe Fluent Icons",
                                  If(names.Contains("Segoe MDL2 Assets"), "Segoe MDL2 Assets", ""))
                End Using
            End If
            Return _iconFamily
        End Get
    End Property

    Private _iconFont As Font
    Private _iconFontFor As Single
    Private Function IconFont() As Font
        If IconFamily = "" Then Return Nothing
        If _iconFont Is Nothing OrElse _iconFontFor <> Font.Size Then
            _iconFont?.Dispose()
            _iconFont = New Font(IconFamily, Font.Size + 1.5F, FontStyle.Regular, GraphicsUnit.Point)
            _iconFontFor = Font.Size
        End If
        Return _iconFont
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _iconFont?.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : _pressed = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then _pressed = True : Invalidate()
        MyBase.OnMouseDown(e)
    End Sub
    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        _pressed = False : Invalidate() : MyBase.OnMouseUp(e)
    End Sub
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
        Invalidate() : MyBase.OnEnabledChanged(e)
    End Sub
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        Invalidate() : MyBase.OnGotFocus(e)
    End Sub
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        Invalidate() : MyBase.OnLostFocus(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim p = _palette
        Dim g = e.Graphics
        g.Clear(ParentBack(Me, p))
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim back, border, fore As Color
        If Not Enabled Then
            back = Blend(ParentBack(Me, p), p.Surface, 0.5)
            border = Blend(ParentBack(Me, p), p.Border, 0.6)
            fore = Blend(back, p.SubText, 0.55)
        ElseIf IsSubtle Then
            Dim pb = ParentBack(Me, p)
            back = If(_pressed, p.Border, If(_hover, p.Hover, pb))
            border = If(_hover OrElse _pressed, p.Border, pb)
            fore = p.Text
        ElseIf IsPrimary Then
            back = If(_pressed, Blend(p.Accent, Color.Black, 0.12), If(_hover, p.AccentHover, p.Accent))
            border = back
            fore = p.AccentText
        Else
            back = If(_pressed, p.Border, If(_hover, p.Hover, p.Surface))
            border = If(_hover, Blend(p.Border, p.Text, 0.25), p.Border)
            fore = p.Text
        End If
        If Enabled AndAlso Focused AndAlso ShowFocusCues Then border = p.Accent

        Dim r As New RectangleF(0.5F, 0.5F, Width - 2, Height - 2)
        FillRounded(g, r, LogicalToDeviceUnits(5), back, border)

        Const flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding
        Dim icon = If(_glyph <> "", IconFont(), Nothing)
        If icon Is Nothing Then
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fore,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
            Return
        End If
        ' Icon + text, centred together
        Dim iconSize = TextRenderer.MeasureText(g, _glyph, icon, Size.Empty, flags)
        Dim gap = If(Text <> "", LogicalToDeviceUnits(7), 0)
        Dim textSize = If(Text <> "", TextRenderer.MeasureText(g, Text, Font, Size.Empty, flags), Size.Empty)
        Dim total = iconSize.Width + gap + textSize.Width
        Dim x = Math.Max(LogicalToDeviceUnits(6), (Width - total) \ 2)
        Dim iconRect As New Rectangle(x, 0, iconSize.Width, Height - 1)
        TextRenderer.DrawText(g, _glyph, icon, iconRect, fore, flags)
        If Text <> "" Then
            Dim textRect As New Rectangle(x + iconSize.Width + gap, 0, Math.Max(0, Width - (x + iconSize.Width + gap) - LogicalToDeviceUnits(4)), Height)
            TextRenderer.DrawText(g, Text, Font, textRect, fore, flags Or TextFormatFlags.EndEllipsis)
        End If
    End Sub
End Class

''' <summary>Checkbox with a rounded, accent-filled box.</summary>
Public Class ThemedCheckBox
    Inherits CheckBox

    Private _palette As ThemePalette = Theme.Light
    Private _hover As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        Cursor = Cursors.Hand
    End Sub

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

    Private ReadOnly Property BoxSize As Integer
        Get
            Return LogicalToDeviceUnits(16)
        End Get
    End Property

    Private ReadOnly Property Gap As Integer
        Get
            Return LogicalToDeviceUnits(7)
        End Get
    End Property

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim t = TextRenderer.MeasureText(Text, Font)
        Return New Size(BoxSize + Gap + t.Width + 2, Math.Max(BoxSize, t.Height) + LogicalToDeviceUnits(4))
    End Function

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate() : MyBase.OnEnabledChanged(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim p = _palette
        Dim g = e.Graphics
        Dim bg = ParentBack(Me, p)
        g.Clear(bg)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim s = BoxSize
        Dim box As New RectangleF(0.5F, (Height - s) / 2.0F, s - 1, s - 1)
        Dim accent = If(Enabled, p.Accent, Blend(bg, p.Accent, 0.45))
        If Checked Then
            FillRounded(g, box, LogicalToDeviceUnits(4), accent, accent)
            Using pen As New Pen(p.AccentText, LogicalToDeviceUnits(2)) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round}
                Dim x = box.X, y = box.Y, w = box.Width
                g.DrawLines(pen, {New PointF(x + w * 0.24F, y + w * 0.52F),
                                  New PointF(x + w * 0.43F, y + w * 0.7F),
                                  New PointF(x + w * 0.77F, y + w * 0.32F)})
            End Using
        Else
            Dim border = If(Not Enabled, Blend(bg, p.SubText, 0.4), If(_hover, p.Accent, p.SubText))
            FillRounded(g, box, LogicalToDeviceUnits(4), p.Input, border)
        End If

        Dim textRect As New Rectangle(s + Gap, 0, Width - s - Gap, Height)
        Dim fore = If(Enabled, p.Text, Blend(bg, p.SubText, 0.6))
        TextRenderer.DrawText(g, Text, Font, textRect, fore, TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
        If Focused AndAlso ShowFocusCues Then
            Dim tw = TextRenderer.MeasureText(Text, Font).Width
            Using pen As New Pen(p.Accent) With {.DashStyle = DashStyle.Dot}
                g.DrawLine(pen, s + Gap, Height - 2, s + Gap + tw, Height - 2)
            End Using
        End If
    End Sub
End Class

''' <summary>Drop-down list with a flat themed box, chevron and themed item list.</summary>
Public Class ThemedComboBox
    Inherits ComboBox

    Private Const WM_PAINT As Integer = &HF
    Private _palette As ThemePalette = Theme.Light
    Private _hover As Boolean

    Public Sub New()
        DrawMode = DrawMode.OwnerDrawFixed
        DropDownStyle = ComboBoxStyle.DropDownList
        FlatStyle = FlatStyle.Flat
        ItemHeight = 20
        Cursor = Cursors.Hand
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

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        Invalidate() : MyBase.OnGotFocus(e)
    End Sub
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        Invalidate() : MyBase.OnLostFocus(e)
    End Sub
    Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
        Invalidate() : MyBase.OnSelectedIndexChanged(e)
    End Sub
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate() : MyBase.OnEnabledChanged(e)
    End Sub
    Protected Overrides Sub OnDropDownClosed(e As EventArgs)
        Invalidate() : MyBase.OnDropDownClosed(e)
    End Sub

    ''' <summary>Items in the open list.</summary>
    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
        If e.Index < 0 Then Return
        Dim p = _palette
        Dim selected = (e.State And DrawItemState.Selected) = DrawItemState.Selected AndAlso
                       (e.State And DrawItemState.ComboBoxEdit) <> DrawItemState.ComboBoxEdit
        Dim back = If(selected, p.Selection, p.Input)
        Using b As New SolidBrush(back)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using
        Dim r = e.Bounds
        r.X += LogicalToDeviceUnits(6)
        r.Width -= LogicalToDeviceUnits(6)
        TextRenderer.DrawText(e.Graphics, GetItemText(Items(e.Index)), Font, r, p.Text,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
    End Sub

    ''' <summary>The closed box is painted completely by us (no white arrow, no blue highlight).</summary>
    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If m.Msg = WM_PAINT Then PaintBox()
    End Sub

    Private Sub PaintBox()
        Dim p = _palette
        Using g = Graphics.FromHwnd(Handle)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim bg = ParentBack(Me, p)
            g.Clear(bg)
            Dim back = If(Enabled, If(_hover OrElse DroppedDown, Blend(p.Input, p.Hover, 0.6), p.Input), Blend(bg, p.Input, 0.5))
            Dim border = If(Not Enabled, Blend(bg, p.Border, 0.6),
                         If(Focused OrElse DroppedDown, p.Accent, If(_hover, Blend(p.Border, p.Text, 0.25), p.Border)))
            FillRounded(g, New RectangleF(0.5F, 0.5F, Width - 2, Height - 2), LogicalToDeviceUnits(4), back, border)

            Dim arrowW = LogicalToDeviceUnits(22)
            Dim textRect As New Rectangle(LogicalToDeviceUnits(7), 0, Width - arrowW - LogicalToDeviceUnits(7), Height)
            Dim fore = If(Enabled, p.Text, Blend(bg, p.SubText, 0.6))
            TextRenderer.DrawText(g, Text, Font, textRect, fore,
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)

            ' Chevron
            Dim cx = Width - arrowW / 2.0F - 1
            Dim cy = Height / 2.0F
            Dim a = LogicalToDeviceUnits(4)
            Using pen As New Pen(If(Enabled, p.SubText, fore), 1.6F * DeviceDpi / 96.0F) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round}
                g.DrawLines(pen, {New PointF(cx - a, cy - a / 2.0F), New PointF(cx, cy + a / 2.0F), New PointF(cx + a, cy - a / 2.0F)})
            End Using
        End Using
    End Sub
End Class
