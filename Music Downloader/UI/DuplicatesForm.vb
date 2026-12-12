Imports System.IO
Imports System.Threading
Imports Microsoft.VisualBasic.FileIO

''' <summary>
''' Songs that are in the music folder more than once. The best copy of each song is unticked (kept);
''' the other copies are ticked and can be moved to the Recycle Bin.
''' </summary>
Public Class DuplicatesForm

    Private ReadOnly _folder As String
    Private _cts As CancellationTokenSource

    ''' <summary>For the designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(folder As String)
        InitializeComponent()
        _folder = folder
        lblTitle.Text = "Duplicate songs in " & folder
    End Sub

    Protected Overrides Sub OnThemeApplied()
        pnlList.BackColor = Palette.Input
        lblEmpty.BackColor = Palette.Input
    End Sub

    Private Async Sub DuplicatesForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lvFiles.FitColumns()
        Await ScanAsync()
    End Sub

    Private Async Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
        Await ScanAsync()
    End Sub

    Private Async Function ScanAsync() As Task
        _cts?.Cancel()
        Dim cts As New CancellationTokenSource()
        _cts = cts
        btnScan.Enabled = False
        btnDelete.Enabled = False
        lvFiles.Visible = False
        lblEmpty.Visible = True
        lblEmpty.Text = "Reading your music folder…"
        lvFiles.Items.Clear()
        Dim progress As New Progress(Of (Done As Integer, Total As Integer))(
            Sub(p) If Not IsDisposed Then lblEmpty.Text = $"Reading your music folder… {p.Done} of {p.Total} songs")
        Dim groups As List(Of List(Of AudioFileInfo))
        Dim total As Integer
        Try
            Dim files = Await Task.Run(Function() DuplicateFinder.ReadFolder(_folder, progress, cts.Token))
            total = files.Count
            groups = DuplicateFinder.FindGroups(files)
        Catch ex As OperationCanceledException
            Return
        Catch ex As Exception
            If Not IsDisposed Then lblEmpty.Text = "Could not read the folder: " & ex.Message
            Return
        Finally
            If Not IsDisposed Then btnScan.Enabled = True
        End Try
        If IsDisposed OrElse cts.IsCancellationRequested Then Return

        If groups.Count = 0 Then
            lblEmpty.Text = If(total = 0, "There are no songs in this folder.", $"No duplicates – all {total} songs are there only once.")
            lblSub.Text = $"{total} songs checked."
            UpdateCount()
            Return
        End If

        lvFiles.BeginUpdate()
        For Each g In groups
            For i = 0 To g.Count - 1
                Dim f = g(i)
                Dim keep = i = 0
                Dim song = If(f.Title <> "", If(f.Artist <> "", f.Artist & " - ", "") & f.Title, Path.GetFileNameWithoutExtension(f.Path))
                Dim lvi = lvFiles.AddRow(New PickItem With {.Checked = Not keep, .Dimmed = Not keep, .Data = f},
                                         "", If(keep, song & "  · best copy, kept", "      " & song),
                                         f.Format, If(f.BitrateKbps > 0, $"{f.BitrateKbps} kbps", ""),
                                         If(f.DurationS > 0, FormatHelper.Eta(f.DurationS), ""),
                                         FormatHelper.Bytes(f.SizeBytes),
                                         RelativeFolder(f.Path))
                lvi.ToolTipText = f.Path
            Next
        Next
        lvFiles.EndUpdate()
        lvFiles.Visible = True
        lblEmpty.Visible = False
        Dim extra = groups.Sum(Function(g) g.Count - 1)
        lblSub.Text = $"{groups.Count} songs are there more than once ({extra} extra copies, out of {total} songs). " &
                      "The best copy of each is kept; untick a copy to keep it too."
        UpdateCount()
    End Function

    Private Function RelativeFolder(file As String) As String
        Dim dir = Path.GetDirectoryName(file)
        Dim rel = Path.GetRelativePath(_folder, dir)
        Return If(rel = ".", "(main folder)", rel)
    End Function

    Private Sub UpdateCount()
        Dim ticked = lvFiles.CheckedPicks()
        Dim bytes = ticked.Sum(Function(p) DirectCast(p.Data, AudioFileInfo).SizeBytes)
        lblCount.Text = If(ticked.Count = 0, "", $"{ticked.Count} ticked · {FormatHelper.Bytes(bytes)}")
        btnDelete.Enabled = ticked.Count > 0
    End Sub

    Private Sub lvFiles_CheckChanged(sender As Object, e As EventArgs) Handles lvFiles.CheckChanged
        UpdateCount()
    End Sub

    Private Function SelectedFile() As AudioFileInfo
        Return TryCast(lvFiles.SelectedPickItems().FirstOrDefault()?.Data, AudioFileInfo)
    End Function

    Private Sub btnPlay_Click(sender As Object, e As EventArgs) Handles btnPlay.Click
        Dim f = SelectedFile()
        If f IsNot Nothing Then ProcessRunner.OpenFile(f.Path)
    End Sub

    Private Sub lvFiles_DoubleClick(sender As Object, e As EventArgs) Handles lvFiles.DoubleClick
        btnPlay.PerformClick()
    End Sub

    Private Sub btnFolder_Click(sender As Object, e As EventArgs) Handles btnFolder.Click
        Dim f = SelectedFile()
        If f IsNot Nothing Then ProcessRunner.OpenInExplorer(f.Path, selectFile:=True)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim all = lvFiles.PickItems()
        Dim ticked = all.Where(Function(p) p.Checked).Select(Function(p) DirectCast(p.Data, AudioFileInfo)).ToList()
        If ticked.Count = 0 Then Return
        ' Never remove every copy of a song without asking
        Dim allGone = all.Select(Function(p) DirectCast(p.Data, AudioFileInfo)).GroupBy(Function(f) f.Key).
                          Where(Function(g) g.All(Function(f) ticked.Contains(f))).Select(Function(g) g.First()).ToList()
        Dim msg = $"Move {ticked.Count} file(s) to the Recycle Bin?"
        If allGone.Count > 0 Then
            msg &= vbCrLf & vbCrLf & $"Careful: for {allGone.Count} song(s) every copy is ticked, so you won't have them any more:" & vbCrLf &
                   String.Join(vbCrLf, allGone.Take(5).Select(Function(f) "• " & Path.GetFileName(f.Path))) &
                   If(allGone.Count > 5, vbCrLf & "…", "")
        End If
        If MessageBox.Show(Me, msg, "Delete copies", MessageBoxButtons.YesNo,
                           If(allGone.Count > 0, MessageBoxIcon.Warning, MessageBoxIcon.Question)) <> DialogResult.Yes Then Return

        Dim deleted = 0
        Dim failed As New List(Of String)
        For Each f In ticked
            Try
                FileSystem.DeleteFile(f.Path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin)
                deleted += 1
                ' Its lyrics file goes too
                Dim lrc = Path.ChangeExtension(f.Path, ".lrc")
                If File.Exists(lrc) AndAlso Not all.Any(Function(p) Not p.Checked AndAlso
                        String.Equals(Path.ChangeExtension(DirectCast(p.Data, AudioFileInfo).Path, ".lrc"), lrc, StringComparison.OrdinalIgnoreCase)) Then
                    FileSystem.DeleteFile(lrc, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin)
                End If
            Catch ex As OperationCanceledException
                Exit For
            Catch ex As Exception
                failed.Add($"{Path.GetFileName(f.Path)}: {ex.Message}")
            End Try
        Next
        For Each p In all.Where(Function(x) x.Checked AndAlso Not File.Exists(DirectCast(x.Data, AudioFileInfo).Path)).ToList()
            Dim lvi = lvFiles.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(l) l.Tag Is p)
            If lvi IsNot Nothing Then lvFiles.Items.Remove(lvi)
        Next
        UpdateCount()
        lblSub.Text = $"{deleted} file(s) moved to the Recycle Bin."
        If failed.Count > 0 Then
            MessageBox.Show(Me, "Some files could not be deleted (maybe a player has them open):" & vbCrLf & vbCrLf &
                            String.Join(vbCrLf, failed.Take(10)), "Delete copies", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub DuplicatesForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        _cts?.Cancel()
    End Sub
End Class
