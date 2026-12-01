Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication

        ' Sharp text on high-DPI / multi-monitor setups
        Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
            e.HighDpiMode = HighDpiMode.PerMonitorV2
        End Sub

        ' Last line of defence: show the error instead of silently closing
        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            e.ExitApplication = False
            Try
                Dim logPath = IO.Path.Combine(AppSettings.DataFolder, "error.log")
                IO.Directory.CreateDirectory(AppSettings.DataFolder)
                IO.File.AppendAllText(logPath, $"[{DateTime.Now}] {e.Exception}{Environment.NewLine}{Environment.NewLine}")
            Catch
            End Try
            MessageBox.Show("Something went wrong:" & vbCrLf & vbCrLf & e.Exception.Message &
                            vbCrLf & vbCrLf & "The app will keep running. Details were saved to error.log in " & AppSettings.DataFolder,
                            "Music Downloader", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub
    End Class
End Namespace
