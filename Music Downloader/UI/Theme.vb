Imports System.Runtime.InteropServices
Imports Microsoft.Win32

Public Class ThemePalette
    Public Property IsDark As Boolean
    Public Property Back As Color
    Public Property Surface As Color
    Public Property Input As Color
    Public Property Text As Color
    Public Property SubText As Color
    Public Property Border As Color
    Public Property Accent As Color
    Public Property AccentHover As Color
    Public Property AccentText As Color
    Public Property Hover As Color
    Public Property Selection As Color
    Public Property Success As Color
    Public Property Warning As Color
    Public Property Danger As Color
    Public Property Track As Color
End Class

''' <summary>Light/dark theme that follows the Windows "app mode" setting.</summary>
Public Module Theme

    Public ReadOnly Dark As New ThemePalette With {
        .IsDark = True,
        .Back = Color.FromArgb(28, 28, 30),
        .Surface = Color.FromArgb(40, 40, 43),
        .Input = Color.FromArgb(34, 34, 37),
        .Text = Color.FromArgb(240, 240, 242),
        .SubText = Color.FromArgb(160, 160, 168),
        .Border = Color.FromArgb(66, 66, 72),
        .Accent = Color.FromArgb(76, 154, 255),
        .AccentHover = Color.FromArgb(104, 172, 255),
        .AccentText = Color.FromArgb(10, 16, 28),
        .Hover = Color.FromArgb(52, 52, 56),
        .Selection = Color.FromArgb(38, 64, 102),
        .Success = Color.FromArgb(87, 204, 120),
        .Warning = Color.FromArgb(240, 190, 80),
        .Danger = Color.FromArgb(255, 105, 97),
        .Track = Color.FromArgb(58, 58, 63)}

    Public ReadOnly Light As New ThemePalette With {
        .IsDark = False,
        .Back = Color.FromArgb(246, 246, 248),
        .Surface = Color.White,
        .Input = Color.White,
        .Text = Color.FromArgb(28, 28, 30),
        .SubText = Color.FromArgb(105, 105, 112),
        .Border = Color.FromArgb(214, 214, 220),
        .Accent = Color.FromArgb(0, 103, 192),
        .AccentHover = Color.FromArgb(0, 90, 170),
        .AccentText = Color.White,
        .Hover = Color.FromArgb(236, 236, 240),
        .Selection = Color.FromArgb(214, 230, 250),
        .Success = Color.FromArgb(16, 124, 16),
        .Warning = Color.FromArgb(157, 93, 0),
        .Danger = Color.FromArgb(196, 43, 28),
        .Track = Color.FromArgb(226, 226, 232)}

    Public Function IsSystemDark() As Boolean
        Try
            Using key = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
                Dim v = key?.GetValue("AppsUseLightTheme")
                If TypeOf v Is Integer Then Return CInt(v) = 0
            End Using
        Catch
        End Try
        Return False
    End Function

    ''' <summary>"System" follows Windows; "Light" / "Dark" are fixed (Settings → Theme).</summary>
    Public Property Mode As String = "System"

    Public Function Current() As ThemePalette
        Select Case Mode
            Case "Light" : Return Light
            Case "Dark" : Return Dark
            Case Else : Return If(IsSystemDark(), Dark, Light)
        End Select
    End Function

    ' ---- Win32 helpers ------------------------------------------------------
    <DllImport("dwmapi.dll")>
    Private Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef value As Integer, size As Integer) As Integer
    End Function

    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Function SetWindowTheme(hwnd As IntPtr, appName As String, idList As String) As Integer
    End Function

    Public Sub SetTitleBar(f As Form, dark As Boolean)
        Try
            Dim v = If(dark, 1, 0)
            If DwmSetWindowAttribute(f.Handle, 20, v, 4) <> 0 Then DwmSetWindowAttribute(f.Handle, 19, v, 4)
        Catch
        End Try
    End Sub

    ''' <summary>Dark scrollbars / headers for native controls.</summary>
    Public Sub SetNativeTheme(c As Control, dark As Boolean)
        Try
            If c.IsHandleCreated Then SetWindowTheme(c.Handle, If(dark, "DarkMode_Explorer", "Explorer"), Nothing)
        Catch
        End Try
    End Sub

    ' ---- Apply ---------------------------------------------------------------
    ''' <summary>Buttons with Tag = "primary" get the accent colour; labels with Tag = "muted" get secondary text.</summary>
    Public Sub Apply(root As Control, p As ThemePalette)
        ApplyOne(root, p)
        For Each c As Control In root.Controls
            Apply(c, p)
        Next
    End Sub

    Private Function InCard(c As Control) As Boolean
        Dim parent = c.Parent
        While parent IsNot Nothing AndAlso Not TypeOf parent Is Form
            If TryCast(parent.Tag, String) = "card" Then Return True
            parent = parent.Parent
        End While
        Return False
    End Function

    Private Sub ApplyOne(c As Control, p As ThemePalette)
        Dim tag = TryCast(c.Tag, String)
        Select Case True
            Case TypeOf c Is ThemedButton
                DirectCast(c, ThemedButton).Palette = p
            Case TypeOf c Is ThemedCheckBox
                c.BackColor = Color.Transparent
                c.ForeColor = p.Text
                DirectCast(c, ThemedCheckBox).Palette = p
            Case TypeOf c Is ThemedComboBox
                DirectCast(c, ThemedComboBox).Palette = p
                SetNativeTheme(c, p.IsDark)
            Case TypeOf c Is Button
                Dim b = DirectCast(c, Button)
                b.FlatStyle = FlatStyle.Flat
                b.UseVisualStyleBackColor = False
                b.Cursor = Cursors.Hand
                If tag = "primary" Then
                    b.BackColor = p.Accent
                    b.ForeColor = p.AccentText
                    b.FlatAppearance.BorderColor = p.Accent
                    b.FlatAppearance.MouseOverBackColor = p.AccentHover
                    b.FlatAppearance.MouseDownBackColor = p.Accent
                Else
                    b.BackColor = p.Surface
                    b.ForeColor = p.Text
                    b.FlatAppearance.BorderColor = p.Border
                    b.FlatAppearance.MouseOverBackColor = p.Hover
                    b.FlatAppearance.MouseDownBackColor = p.Border
                End If
            Case TypeOf c Is TextBoxBase
                c.BackColor = p.Input
                c.ForeColor = p.Text
                SetNativeTheme(c, p.IsDark)
            Case TypeOf c Is ComboBox
                Dim cb = DirectCast(c, ComboBox)
                cb.FlatStyle = If(p.IsDark, FlatStyle.Flat, FlatStyle.Standard)
                cb.BackColor = p.Input
                cb.ForeColor = p.Text
                SetNativeTheme(c, p.IsDark)
            Case TypeOf c Is NumericUpDown
                c.BackColor = p.Input
                c.ForeColor = p.Text
            Case TypeOf c Is CheckBox
                Dim chk = DirectCast(c, CheckBox)
                chk.BackColor = Color.Transparent
                chk.ForeColor = p.Text
                If p.IsDark Then
                    chk.FlatStyle = FlatStyle.Flat
                    chk.FlatAppearance.BorderColor = p.SubText
                    chk.FlatAppearance.CheckedBackColor = p.Accent
                    chk.FlatAppearance.MouseOverBackColor = p.Hover
                Else
                    chk.FlatStyle = FlatStyle.Standard
                End If
            Case TypeOf c Is PickListView
                DirectCast(c, PickListView).Palette = p
                SetNativeTheme(c, p.IsDark)
            Case TypeOf c Is PictureBox
                c.BackColor = p.Input
            Case TypeOf c Is QueueListView
                DirectCast(c, QueueListView).Palette = p
                SetNativeTheme(c, p.IsDark)
            Case TypeOf c Is SlimProgressBar
                DirectCast(c, SlimProgressBar).Palette = p
            Case TypeOf c Is StatusStrip OrElse TypeOf c Is ToolStrip
                Dim ts = DirectCast(c, ToolStrip)
                ts.Renderer = New ThemedRenderer(p)
                ts.BackColor = p.Surface
                ts.ForeColor = p.SubText
            Case TypeOf c Is Label OrElse TypeOf c Is LinkLabel
                c.BackColor = Color.Transparent
                c.ForeColor = If(tag = "muted", p.SubText, p.Text)
                If TypeOf c Is LinkLabel Then
                    Dim ll = DirectCast(c, LinkLabel)
                    ll.LinkColor = p.Accent
                    ll.ActiveLinkColor = p.AccentHover
                    ll.VisitedLinkColor = p.Accent
                End If
            Case TypeOf c Is Form
                c.BackColor = p.Back
                c.ForeColor = p.Text
            Case Else
                ' Panels / layout panels: "card" tag gets the surface colour – and so does everything inside it
                c.BackColor = If(tag = "card" OrElse InCard(c), p.Surface, p.Back)
                c.ForeColor = p.Text
        End Select
    End Sub
End Module

''' <summary>Flat menu / status-strip renderer using the palette.</summary>
Public Class ThemedRenderer
    Inherits ToolStripProfessionalRenderer

    Private ReadOnly _p As ThemePalette

    Public Sub New(p As ThemePalette)
        MyBase.New(New ThemedColorTable(p))
        _p = p
        RoundedEdges = False
    End Sub

    Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
        If TypeOf e.Item Is ToolStripMenuItem Then
            e.TextColor = If(e.Item.Enabled, _p.Text, _p.SubText)
        End If
        MyBase.OnRenderItemText(e)
    End Sub

    Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
        e.ArrowColor = _p.Text
        MyBase.OnRenderArrow(e)
    End Sub

    Private Class ThemedColorTable
        Inherits ProfessionalColorTable
        Private ReadOnly p As ThemePalette
        Public Sub New(p As ThemePalette)
            Me.p = p
            UseSystemColors = False
        End Sub
        Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property MenuBorder As Color
            Get
                Return p.Border
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemBorder As Color
            Get
                Return p.Selection
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemSelected As Color
            Get
                Return p.Selection
            End Get
        End Property
        Public Overrides ReadOnly Property SeparatorDark As Color
            Get
                Return p.Border
            End Get
        End Property
        Public Overrides ReadOnly Property SeparatorLight As Color
            Get
                Return p.Border
            End Get
        End Property
        Public Overrides ReadOnly Property StatusStripGradientBegin As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property StatusStripGradientEnd As Color
            Get
                Return p.Surface
            End Get
        End Property
        Public Overrides ReadOnly Property StatusStripBorder As Color
            Get
                Return p.Border
            End Get
        End Property
    End Class
End Class
