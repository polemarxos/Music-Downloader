Imports System.ComponentModel

''' <summary>
''' Small player strip: Play/Stop, what's playing, a clickable progress bar (jump) and the time.
''' The owner sets <see cref="Player"/> and answers <see cref="PlayRequested"/> by calling
''' <see cref="PlayAsync"/> with the selected song.
''' </summary>
Public Class PreviewBar
    Inherits UserControl

    Private ReadOnly tlp As New TableLayoutPanel()
    Private ReadOnly btnPlay As New ThemedButton()
    Private ReadOnly lblNow As New Label()
    Private ReadOnly prg As New SlimProgressBar()
    Private ReadOnly lblTime As New Label()
    Private ReadOnly tick As New Timer With {.Interval = 250}
    Private WithEvents _player As PreviewPlayer

    ''' <summary>Play was pressed while nothing was playing: play the selected song.</summary>
    Public Event PlayRequested As EventHandler

    Public Sub New()
        tlp.ColumnCount = 4
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 240F))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlp.RowCount = 1
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlp.Dock = DockStyle.Fill
        tlp.Margin = New Padding(0)
        tlp.Padding = New Padding(0)

        btnPlay.Size = New Size(96, 32)
        btnPlay.Margin = New Padding(0, 0, 10, 0)
        btnPlay.Text = "▶  Play"
        btnPlay.Tag = "primary"
        btnPlay.Anchor = AnchorStyles.Left

        lblNow.AutoEllipsis = True
        lblNow.Dock = DockStyle.Fill
        lblNow.TextAlign = ContentAlignment.MiddleLeft
        lblNow.Tag = "muted"
        lblNow.Margin = New Padding(0, 0, 10, 0)
        lblNow.Text = "Double-click a song (or select it and press Play) to listen before downloading."

        prg.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        prg.Height = 8
        prg.Margin = New Padding(0, 0, 10, 0)
        prg.Seekable = True

        lblTime.AutoSize = True
        lblTime.Anchor = AnchorStyles.Right
        lblTime.Tag = "muted"
        lblTime.Margin = New Padding(0)
        lblTime.Text = "0:00"

        tlp.Controls.Add(btnPlay, 0, 0)
        tlp.Controls.Add(lblNow, 1, 0)
        tlp.Controls.Add(prg, 2, 0)
        tlp.Controls.Add(lblTime, 3, 0)
        Controls.Add(tlp)
        Height = 38

        AddHandler btnPlay.Click, AddressOf btnPlay_Click
        AddHandler prg.SeekRequested, AddressOf prg_SeekRequested
        AddHandler tick.Tick, AddressOf tick_Tick
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Player As PreviewPlayer
        Get
            Return _player
        End Get
        Set(v As PreviewPlayer)
            _player = v
            If v IsNot Nothing AndAlso Not v.IsAvailable Then
                btnPlay.Enabled = False
                lblNow.Text = "Listening needs ffplay – it is installed with the next tool update (restart the app)."
            End If
        End Set
    End Property

    Public Async Function PlayAsync(entry As MediaEntry) As Task
        If _player Is Nothing OrElse entry Is Nothing OrElse Not _player.IsAvailable Then Return
        Await _player.PlayAsync(entry)
    End Function

    ''' <summary>Look the song up in the background so Play starts quickly.</summary>
    Public Sub Prefetch(entry As MediaEntry)
        If _player IsNot Nothing AndAlso _player.IsAvailable Then _player.Prefetch(entry)
    End Sub

    Public Sub StopPlayback()
        _player?.Stop()
    End Sub

    Private Sub btnPlay_Click(sender As Object, e As EventArgs)
        If _player Is Nothing Then Return
        If _player.State = PreviewState.Idle Then
            RaiseEvent PlayRequested(Me, EventArgs.Empty)
        Else
            _player.Stop()
        End If
    End Sub

    Private Async Sub prg_SeekRequested(fraction As Double)
        If _player?.Current Is Nothing OrElse _player.Current.Duration <= 0 Then Return
        Await _player.SeekAsync(fraction * _player.Current.Duration)
    End Sub

    Private Sub _player_StateChanged(state As PreviewState) Handles _player.StateChanged
        Dim title = If(_player.Current?.Title, "")
        Select Case state
            Case PreviewState.Loading
                btnPlay.Text = "■  Stop"
                btnPlay.Tag = Nothing
                lblNow.Text = "Loading: " & title
                tick.Start()
            Case PreviewState.Playing
                btnPlay.Text = "■  Stop"
                btnPlay.Tag = Nothing
                lblNow.Text = "Playing: " & title
                tick.Start()
            Case Else
                btnPlay.Text = "▶  Play"
                btnPlay.Tag = "primary"
                If title <> "" Then lblNow.Text = "Stopped: " & title
                tick.Stop()
        End Select
        btnPlay.Invalidate()
        UpdateProgress()
    End Sub

    Private Sub _player_PlaybackError(message As String) Handles _player.PlaybackError
        lblNow.Text = "Can't play this one: " & message
    End Sub

    Private Sub tick_Tick(sender As Object, e As EventArgs)
        UpdateProgress()
    End Sub

    Private Sub UpdateProgress()
        If _player Is Nothing OrElse _player.Current Is Nothing Then Return
        Dim pos = _player.Position
        Dim dur = _player.Current.Duration
        prg.Value = If(dur > 0, pos * 100 / dur, 0)
        lblTime.Text = If(dur > 0, $"{FormatHelper.Eta(pos)} / {FormatHelper.Eta(dur)}", FormatHelper.Eta(pos))
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            tick.Dispose()
            _player?.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class
