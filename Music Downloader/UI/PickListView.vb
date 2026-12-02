Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Net.Http
Imports System.Threading

''' <summary>Row data for <see cref="PickListView"/>.</summary>
Public Class PickItem
    Public Property Checked As Boolean
    Public Property ThumbUrl As String = ""
    Public Property Thumb As Image
    Public Property Data As Object
    Public Property Dimmed As Boolean
    Friend Property ThumbRequested As Boolean
End Class

''' <summary>
''' Themed owner-drawn list: optional tick box in the first column and optional thumbnail
''' before the text of <see cref="TitleColumn"/>. ListViewItem.Tag is a PickItem.
''' </summary>
Public Class PickListView
    Inherits ListView

    Private Shared ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(20)}
    Private Shared ReadOnly ThumbGate As New SemaphoreSlim(6)

    Private _palette As ThemePalette = Theme.Light
    Private _rowImages As ImageList
    Private _showThumbs As Boolean

    Public Event CheckChanged As EventHandler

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

    <DefaultValue(True)>
    Public Property ShowChecks As Boolean = True

    <DefaultValue(False)>
    Public Property ShowThumbs As Boolean
        Get
            Return _showThumbs
        End Get
        Set(v As Boolean)
            _showThumbs = v
            UpdateRowHeight()
        End Set
    End Property

    <DefaultValue(1)>
    Public Property TitleColumn As Integer = 1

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

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        UpdateRowHeight()
    End Sub

    Private Sub UpdateRowHeight()
        If Not IsHandleCreated Then Return
        _rowImages?.Dispose()
        _rowImages = New ImageList With {.ImageSize = New Size(1, LogicalToDeviceUnits(If(_showThumbs, 52, 28)))}
        SmallImageList = _rowImages
    End Sub

    ' ---- data ---------------------------------------------------------------
    Public Function AddRow(item As PickItem, ParamArray texts As String()) As ListViewItem
        Dim lvi As New ListViewItem(If(texts.Length > 0, texts(0), ""))
        For i = 1 To Columns.Count - 1
            lvi.SubItems.Add(If(i < texts.Length, texts(i), ""))
        Next
        lvi.Tag = item
        Items.Add(lvi)
        Return lvi
    End Function

    Public Function PickItems() As List(Of PickItem)
        Return Items.Cast(Of ListViewItem)().Select(Function(l) TryCast(l.Tag, PickItem)).Where(Function(p) p IsNot Nothing).ToList()
    End Function

    Public Function CheckedPicks() As List(Of PickItem)
        Return PickItems().Where(Function(p) p.Checked).ToList()
    End Function

    Public Function SelectedPickItems() As List(Of PickItem)
        Return SelectedItems.Cast(Of ListViewItem)().Select(Function(l) TryCast(l.Tag, PickItem)).Where(Function(p) p IsNot Nothing).ToList()
    End Function

    ''' <summary>Greys out and unticks songs that are already in the music folder. Returns how many.</summary>
    Public Function MarkOwned(library As LibraryIndex, titleColumn As Integer) As Integer
        If library Is Nothing OrElse library.Count = 0 Then Return 0
        Dim n = 0
        For Each lvi As ListViewItem In Items
            Dim p = TryCast(lvi.Tag, PickItem)
            Dim m = TryCast(p?.Data, MediaEntry)
            If m Is Nothing OrElse p.Dimmed Then Continue For
            Dim hit = library.Find(m.Title, m.Uploader)
            If hit Is Nothing Then Continue For
            p.Dimmed = True
            p.Checked = False
            If titleColumn < lvi.SubItems.Count Then lvi.SubItems(titleColumn).Text &= "  · in your folder"
            lvi.ToolTipText = "Already in your music folder:" & vbCrLf & hit
            n += 1
        Next
        If n > 0 Then Invalidate()
        Return n
    End Function

    Public Sub SetAllChecked(value As Boolean)
        For Each p In PickItems()
            p.Checked = value
        Next
        Invalidate()
        RaiseEvent CheckChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub Toggle(lvi As ListViewItem)
        Dim p = TryCast(lvi?.Tag, PickItem)
        If p Is Nothing Then Return
        p.Checked = Not p.Checked
        Invalidate(lvi.Bounds)
        RaiseEvent CheckChanged(Me, EventArgs.Empty)
    End Sub

    ''' <summary>
    ''' Loads one thumbnail (max 6 at a time). Called while drawing, so only rows that are actually
    ''' on screen download their picture – a list of 500 search results stays light.
    ''' </summary>
    Private Async Sub RequestThumb(lvi As ListViewItem, p As PickItem)
        p.ThumbRequested = True
        Await ThumbGate.WaitAsync()
        Try
            If IsDisposed OrElse lvi.ListView IsNot Me Then Return ' row gone (new search / closed)
            Dim bytes = Await Http.GetByteArrayAsync(p.ThumbUrl)
            Using ms As New IO.MemoryStream(bytes), img = Image.FromStream(ms)
                p.Thumb = MakeThumb(img)
            End Using
        Catch
            ' no thumbnail – not important
        Finally
            ThumbGate.Release()
        End Try
        If Not IsDisposed AndAlso lvi.ListView Is Me Then Invalidate(lvi.Bounds)
    End Sub

    Private Function MakeThumb(img As Image) As Image
        Dim h = LogicalToDeviceUnits(44)
        Dim w = CInt(h * 16 / 9)
        Dim bmp As New Bitmap(w, h)
        Using g = Graphics.FromImage(bmp)
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            ' cover-fit into 16:9
            Dim scale = Math.Max(w / img.Width, h / img.Height)
            Dim dw = CInt(img.Width * scale), dh = CInt(img.Height * scale)
            g.DrawImage(img, (w - dw) \ 2, (h - dh) \ 2, dw, dh)
        End Using
        Return bmp
    End Function

    ' ---- input --------------------------------------------------------------
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If ShowChecks AndAlso e.Button = MouseButtons.Left Then
            Dim hit = HitTest(e.Location)
            If hit.Item IsNot Nothing AndAlso hit.Item.SubItems.Count > 0 AndAlso
               hit.SubItem Is hit.Item.SubItems(0) Then
                Toggle(hit.Item)
            End If
        End If
        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If ShowChecks AndAlso e.KeyCode = Keys.Space Then
            For Each lvi As ListViewItem In SelectedItems
                Toggle(lvi)
            Next
            e.Handled = True
        ElseIf e.Control AndAlso e.KeyCode = Keys.A Then
            For Each lvi As ListViewItem In Items
                lvi.Selected = True
            Next
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        FitColumns()
    End Sub

    Public Sub FitColumns()
        If Columns.Count <= TitleColumn Then Return
        Dim others = 0
        For i = 0 To Columns.Count - 1
            If i <> TitleColumn Then others += Columns(i).Width
        Next
        Columns(TitleColumn).Width = Math.Max(LogicalToDeviceUnits(150), ClientSize.Width - others - 2)
    End Sub

    ' ---- drawing ------------------------------------------------------------
    Protected Overrides Sub OnDrawColumnHeader(e As DrawListViewColumnHeaderEventArgs)
        Using b As New SolidBrush(_palette.Surface)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using
        Using pen As New Pen(_palette.Border)
            e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
        End Using
        TextRenderer.DrawText(e.Graphics, e.Header.Text, Font, Rectangle.Inflate(e.Bounds, -6, 0), _palette.SubText,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub OnDrawItem(e As DrawListViewItemEventArgs)
    End Sub

    Protected Overrides Sub OnDrawSubItem(e As DrawListViewSubItemEventArgs)
        Dim g = e.Graphics
        Dim p = TryCast(e.Item.Tag, PickItem)
        Dim back = If(e.Item.Selected, _palette.Selection, _palette.Input)
        Using b As New SolidBrush(back)
            g.FillRectangle(b, e.Bounds)
        End Using
        Dim flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine
        Dim textColor = If(p IsNot Nothing AndAlso p.Dimmed, _palette.SubText, _palette.Text)

        If e.ColumnIndex = 0 AndAlso ShowChecks Then
            DrawCheck(g, e.Bounds, p IsNot Nothing AndAlso p.Checked)
        ElseIf e.ColumnIndex = TitleColumn Then
            Dim r = Rectangle.Inflate(e.Bounds, -6, 0)
            If _showThumbs Then
                Dim th = LogicalToDeviceUnits(44)
                Dim tw = CInt(th * 16 / 9)
                Dim tr As New Rectangle(r.X, r.Y + (r.Height - th) \ 2, tw, th)
                If p IsNot Nothing AndAlso p.Thumb Is Nothing AndAlso p.ThumbUrl <> "" AndAlso Not p.ThumbRequested Then RequestThumb(e.Item, p)
                If p?.Thumb IsNot Nothing Then
                    g.DrawImage(p.Thumb, tr)
                Else
                    Using b As New SolidBrush(_palette.Track)
                        g.FillRectangle(b, tr)
                    End Using
                End If
                r = New Rectangle(tr.Right + LogicalToDeviceUnits(10), r.Y, r.Right - tr.Right - LogicalToDeviceUnits(10), r.Height)
            End If
            TextRenderer.DrawText(g, e.SubItem.Text, Font, r, textColor, back, flags)
        Else
            TextRenderer.DrawText(g, e.SubItem.Text, Font, Rectangle.Inflate(e.Bounds, -6, 0), _palette.SubText, back, flags)
        End If

        Using pen As New Pen(Color.FromArgb(If(_palette.IsDark, 40, 25), _palette.Text))
            g.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
        End Using
    End Sub

    Private Sub DrawCheck(g As Graphics, cell As Rectangle, isChecked As Boolean)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim s = LogicalToDeviceUnits(16)
        Dim box As New RectangleF(cell.X + (cell.Width - s) / 2.0F, cell.Y + (cell.Height - s) / 2.0F, s - 1, s - 1)
        If isChecked Then
            ThemePaint.FillRounded(g, box, LogicalToDeviceUnits(4), _palette.Accent, _palette.Accent)
            Using pen As New Pen(_palette.AccentText, LogicalToDeviceUnits(2)) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round}
                Dim x = box.X, y = box.Y, w = box.Width
                g.DrawLines(pen, {New PointF(x + w * 0.24F, y + w * 0.52F), New PointF(x + w * 0.43F, y + w * 0.7F), New PointF(x + w * 0.77F, y + w * 0.32F)})
            End Using
        Else
            ThemePaint.FillRounded(g, box, LogicalToDeviceUnits(4), _palette.Input, _palette.SubText)
        End If
        g.SmoothingMode = SmoothingMode.Default
    End Sub
End Class

''' <summary>Base for the app's dialogs: theme, dark title bar, Esc closes.</summary>
Public Class ThemedDialog
    Inherits Form

    Protected Palette As ThemePalette = Theme.Light

    Public Sub New()
        StartPosition = FormStartPosition.CenterParent
        ShowInTaskbar = False
        ShowIcon = False
        KeyPreview = True
        MinimizeBox = False
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        ApplyTheme()
        MyBase.OnLoad(e)
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        ApplyTheme() ' child handles exist now -> native dark scrollbars
        MyBase.OnShown(e)
    End Sub

    Public Sub ApplyTheme()
        Palette = Theme.Current()
        Theme.Apply(Me, Palette)
        Theme.SetTitleBar(Me, Palette.IsDark)
        OnThemeApplied()
    End Sub

    Protected Overridable Sub OnThemeApplied()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Escape AndAlso CancelButton Is Nothing Then
            DialogResult = DialogResult.Cancel
            Close()
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub
End Class
