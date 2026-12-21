Imports System.Threading.Tasks

Public Class SetupUserBackground
    Private Async Sub SetupUserBackground_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim setupUserI As New SetupUserInstall
        Dim StartPoint As New System.Drawing.Point
        StartPoint.X = Me.Location.X
        StartPoint.Y = Me.Location.Y
        setupUserI.Location = StartPoint
        setupUserI.Show()
        setupUserI.Text = "WFL Tool (WinUI) 安装程序"
        setupUserI.Label4.Text = "安装程序"
        setupUserI.Label1.Text = "正在安装"
        setupUserI.PB1.Value = 0
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c md ""%localappdata%\WFL Tool WinUI""", AppWinStyle.Hide, True, -1)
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
                       End Sub)
        '-------------分割线--------------
        setupUserI.PB1.Value = 10
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c del ""%localappdata%\WFL Tool WinUI\WFL Tool.exe""", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c Xcopy.EXE EWV2viewer ""%localappdata%\WFL Tool WinUI\EWV2viewer\"" /Y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c md ""%localappdata%\WFL Tool WinUI\EWV2viewer\runtimes\win-x64\native""", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\wv2l.bin ""%localappdata%\WFL Tool WinUI\EWV2viewer\runtimes\win-x64\native\WebView2Loader.dll"" /y", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 20
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c copy uiu.bin ""%localappdata%\WFL Tool WinUI\uninstall.exe"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c Xcopy.EXE 3RDparty\deverrcodehlp_files ""%localappdata%\WFL Tool WinUI\EWV2viewer\deverrcodehlp_files\"" /E /C /Y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\dech.bin ""%localappdata%\WFL Tool WinUI\EWV2viewer\deverrcodehlp.html"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c Xcopy.EXE HtmlPages\5THcelebrate_files ""%localappdata%\WFL Tool WinUI\EWV2viewer\5THcelebrate_files\"" /E /C /Y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy HtmlPages\5thc.bin ""%localappdata%\WFL Tool WinUI\EWV2viewer\5THcelebrate.html"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\pri.bin ""%localappdata%\WFL Tool WinUI\resources.pri"" /y", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 30
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c copy mu.bin ""%localappdata%\WFL Tool WinUI\DBTModernSetupUI-Modify.exe"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\arb.bin ""%localappdata%\WFL Tool WinUI\Microsoft.WindowsAppRuntime.Bootstrap.dll"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\amb.bin ""%localappdata%\WFL Tool WinUI\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy 3RDparty\mbp.bin ""%localappdata%\WFL Tool WinUI\MessageBox.exe"" /y", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 40
        Await Task.Run(Sub()
                           Shell("cmd.EXE /c del ""%localappdata%\WFL Tool WinUI\EWV2viewer\iwpt.html""", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c rd ""%localappdata%\WFL Tool WinUI\EWV2viewer\iwpt_files"" /s /q", AppWinStyle.Hide, False, -1)
                           Shell("cmd.EXE /c copy DotNet10Pga\npga.bin ""%localappdata%\WFL Tool WinUI\WFLToolDark.exe"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c del ""%localappdata%\WFL Tool WinUI\WFL Tool Dark.dll""", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c del ""%localappdata%\WFL Tool WinUI\WFL Tool Dark.runtimeconfig.json""", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 50
        Await Task.Run(Sub()
                           Shell("reg.exe add ""HKEY_CURRENT_USER\Software\DBT\WebPageViewer"" /v Show /T REG_SZ /d True /f", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 60
        Await Task.Run(Sub()
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v EWV2viewerInsatll /T REG_SZ /d True /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v PaintDesktopVersion /T REG_DWORD /d 1 /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v DisplayIcon /T REG_SZ /d ""%localappdata%\WFL Tool WinUI\WFLToolDark.exe"" /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v DisplayName /T REG_SZ /d ""WFL Tool (WinUI)"" /f", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 70
        Await Task.Run(Sub()
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v DisplayVersion /T REG_SZ /d 17.5.9824.2 /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v HelpLink /T REG_SZ /d ""https://kdocs.cn/l/sqxx3d4vumUT"" /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v UninstallString /T REG_SZ /d ""%localappdata%\WFL Tool WinUI\Uninstall.exe"" /f", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 80
        Await Task.Run(Sub()
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v ModifyPath /T REG_SZ /d ""%localappdata%\WFL Tool WinUI\DBTModernSetupUI-Modify.exe"" /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v NoModify /T REG_DWORD /d 0 /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v NoRepair /T REG_DWORD /d 1 /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v EstimatedSize /T REG_DWORD /d 133120 /f", AppWinStyle.Hide, True, -1)
                       End Sub)
        SetupUserInstall.PB1.Value = 90
        Await Task.Run(Sub()
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v Publisher /T REG_SZ /d ""(c) 2021-2026 董博涛"" /f", AppWinStyle.Hide, True, -1)
                           Shell("cmd.exe /c reg.exe add ""HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\WFLToolWinUI"" /v InstallLocation /T REG_SZ /d ""%localappdata%\WFL Tool WinUI"" /f", AppWinStyle.Hide, True, -1)
                           Dim dpf As String = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", True).GetValue("Desktop", "%homedrive%%homepath%\desktop")
                           '配置.net10应用图标
                           Shell("cmd.EXE /c copy DotNet10Pga\nudl.bin """ + dpf + "\WFL Tool.lnk"" /y", AppWinStyle.Hide, True, -1)
                           Shell("cmd.EXE /c copy DotNet10Pga\nudl.bin ""%userprofile%\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\WFL Tool.lnk"" /y", AppWinStyle.Hide, True, -1)
                       End Sub)
        setupUserI.PB1.Value = 100
        setupUserI.Label1.Text = "安装完成"
        setupUserI.ControlBox = True
        setupUserI.Button1.Text = "关闭"
        setupUserI.Button1.Enabled = True
        Dim EAI As String = My.Computer.Registry.GetValue("HKEY_LOCAL_MACHINE\SOFTWARE\DBT\WFL Tool", "EnterpriseAutoInstall", Nothing)
        If EAI = "2" Then
            Timer1.Start()
            'Timer1.Enabled = True                  '检查企业自动化安装
            setupUserI.Button1.Text = "3 秒后自动关闭"
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Application.Exit()
    End Sub

    Private Sub SetupUserBackground_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        Me.Visible = False
    End Sub
End Class
