Public Class NewUninstUserFinish


    Private Sub NewUninstUserFinish_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        On Error GoTo exit1
        '用户模式卸载清除数据
        Dim Uninst As String = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\DBT\WFL Tool", True).GetValue("Uninst", "false")
        If Uninst = "True" Then
            Shell("reg.exe delete ""HKEY_CURRENT_USER\Software\DBT\WFL Tool"" /f", AppWinStyle.Hide, True, -1)
            Shell("cmd.EXE /c rd ""%localappdata%\WFL Tool WinUI\EWV2viewer"" /s /q", AppWinStyle.Hide, False, -1)
            Shell("cmd.EXE /c timeout.exe /t 2 &rd ""%localappdata%\WFL Tool WinUI"" /s /q", AppWinStyle.Hide, False, -1)
            Exit Sub
        End If
        '用户模式卸载不清除数据
exit1:
        Shell("cmd.EXE /c timeout.exe /t 2 &DEL ""%localappdata%\WFL Tool WinUI\uninstall.exe"" &DEL ""%localappdata%\WFL Tool WinUI\install_manifest.ini""", AppWinStyle.Hide, False, -1)
    End Sub

    Private Sub NewUninstUserFinish_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        Me.Visible = False
    End Sub

    Private Sub NewUninstUserFinish_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
