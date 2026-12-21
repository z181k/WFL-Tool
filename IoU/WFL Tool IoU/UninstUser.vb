Imports System.ComponentModel
Imports System.Reflection.Emit
Imports System.Threading.Tasks

Public Class UninstUser

    Private Async Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim setupUserI As New SetupUserInstall
        Dim StartPoint As New System.Drawing.Point
        StartPoint.X = Me.Location.X
        StartPoint.Y = Me.Location.Y
        setupUserI.Location = StartPoint
        setupUserI.Show()
        Me.Hide()
        setupUserI.Text = "WFL Tool (WinUI) 卸载程序"
        setupUserI.Label4.Text = "卸载程序"
        setupUserI.Label1.Text = "正在卸载"
        setupUserI.PB1.Value = 0
        Dim deleteUserData As Boolean = CheckBox1.Checked
        Await Task.Run(Sub()
                           '下面是终止正在运行的wfltool相关代码
                           Dim TargetName As String = "WFL Tool" '存储进程名为文本型，注：进程名不加扩展名
                           Dim TargetKill() As Process = Process.GetProcessesByName(TargetName) '从进程名获取进程
                           Dim TargetPath As String '存储进程路径为文本型
                           If TargetKill.Length > 1 Then '判断进程名的数量，如果同名进程数量在2个以上，用For循环关闭进程。
                               For i = 0 To TargetKill.Length - 1
                                   TargetPath = TargetKill(i).MainModule.FileName
                                   TargetKill(i).Kill()
                               Next
                           ElseIf TargetKill.Length = 1 Then '判断进程名的数量，如果只有一个，就不用For循环
                               TargetKill(0).Kill()
                           End If
                           '下面是终止正在运行的wfltooldark相关代码
                           Dim TargetName2 As String = "WFLToolDark" '存储进程名为文本型，注：进程名不加扩展名
                           Dim TargetKill2() As Process = Process.GetProcessesByName(TargetName2) '从进程名获取进程
                           Dim TargetPath2 As String '存储进程路径为文本型
                           If TargetKill2.Length > 1 Then '判断进程名的数量，如果同名进程数量在2个以上，用For循环关闭进程。
                               For i = 0 To TargetKill2.Length - 1
                                   TargetPath2 = TargetKill2(i).MainModule.FileName
                                   TargetKill2(i).Kill()
                               Next
                           ElseIf TargetKill2.Length = 1 Then '判断进程名的数量，如果只有一个，就不用For循环
                               TargetKill2(0).Kill()
                           End If
                           '下面是终止正在运行的winui版本相关代码
                           Dim TargetKill3() As Process = Process.GetProcessesByName("WFLTool")
                           For Each p3 As Process In TargetKill3
                               p3.Kill()
                           Next
                       End Sub)
        setupUserI.PB1.Value = 20
        '-------------分割线--------------
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c del ""%userprofile%\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\WFL Tool.lnk""", AppWinStyle.Hide, True, -1)
                           Dim dpfu As String = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", True).GetValue("Desktop", "%homedrive%%homepath%\desktop")
                           Shell("cmd.EXE /c del """ + dpfu + "\WFL Tool.lnk""", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 60
        Await Task.Run(Sub()
                           Shell("cmd.exe /c reg.exe delete ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /f", AppWinStyle.Hide, True, -1)
                           If deleteUserData Then
                               Shell("reg.exe delete ""HKEY_CURRENT_USER\Software\DBT\WFL Tool"" /f", AppWinStyle.Hide, True, -1)
                               Shell("reg.exe add ""HKEY_CURRENT_USER\Software\DBT\WFL Tool"" /v Uninst /T REG_SZ /d True /f", AppWinStyle.Hide, True, -1)
                           End If
                           If Not deleteUserData Then
                               DeleteInstalledFiles(IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WFL Tool WinUI"))
                           End If
                       End Sub)
        setupUserI.PB1.Value = 80
        NewUninstUserFinish.Show()
        setupUserI.Label1.Text = "卸载完成"
        setupUserI.Button1.Text = "关闭"
        setupUserI.Button1.Enabled = True
        setupUserI.ControlBox = True
    End Sub

    Private Sub UninstUser_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    Private Sub UninstUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '低分辨率设备兼容代码
        PictureBox2.Height = PictureBox2.Width
        Dim ScreenHeight As Integer = Screen.PrimaryScreen.Bounds.Height
        If ScreenHeight < 1080 Then
            Label7.Location = Label7.Location - New Size(3, 0)
        End If
    End Sub

    Private Sub DeleteInstalledFiles(installDir As String)
        Try
            Dim manifestPath As String = IO.Path.Combine(installDir, "install_manifest.ini")
            If Not IO.File.Exists(manifestPath) Then Return
            Dim runningExe As String = IO.Path.GetFullPath(Application.ExecutablePath)
            Dim dirs As New System.Collections.Generic.List(Of String)()
            For Each line As String In IO.File.ReadAllLines(manifestPath)
                If line.Length < 3 Then Continue For
                Dim kind As String = line.Substring(0, 1)
                Dim rel As String = line.Substring(2)
                Dim full As String = IO.Path.GetFullPath(IO.Path.Combine(installDir, rel))
                If kind = "F" Then
                    If String.Equals(full, runningExe, StringComparison.OrdinalIgnoreCase) Then Continue For
                    Try
                        If IO.File.Exists(full) Then IO.File.Delete(full)
                    Catch
                    End Try
                ElseIf kind = "D" Then
                    dirs.Add(full)
                End If
            Next
            dirs.Sort(Function(a, b) b.Length.CompareTo(a.Length))
            For Each d As String In dirs
                Try
                    If IO.Directory.Exists(d) AndAlso IO.Directory.GetFileSystemEntries(d).Length = 0 Then
                        IO.Directory.Delete(d)
                    End If
                Catch
                End Try
            Next
        Catch
        End Try
    End Sub
End Class
