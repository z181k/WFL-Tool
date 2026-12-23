using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WFLTool.Core;
using WFLTool.Windows;

namespace WFLTool;

public partial class App : Application
{
    public static new App Current => (App)Application.Current;

    public StartupOptions StartupOptions { get; private set; } = new();

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        if (SystemInfo.CurrentBuild < SystemInfo.MinSupportedBuild)
        {
            MessageBoxW(IntPtr.Zero,
                "WFL Tool WinUI 版本 仅支持 Windows 11 x64 架构 Windows 系统，请升级你的操作系统或者使用其他版本。",
                "WFL Tool", 0x00000010);
            Exit();
            return;
        }

        var screenWidth = GetSystemMetrics(0);
        var screenHeight = GetSystemMetrics(1);
        if (screenWidth < 1024 || screenHeight < 720)
        {
            MessageBoxW(IntPtr.Zero,
                "请在 1024x720 或更高分辨率下运行！",
                "WFL Tool", 0x00000010);
            Exit();
            return;
        }

        StartupOptions = StartupOptions.Parse(Environment.GetCommandLineArgs().Skip(1).ToArray());

        // 旧版 Loadpga 会确保 OPEN 值存在（用于安装程序识别）。
        if (string.IsNullOrEmpty(AppSettings.Get("OPEN")))
        {
            AppSettings.Set("OPEN", "x64");
        }

        if (StartupOptions.ExitAfterStartup &&
            !StartupOptions.ShowHelp &&
            !StartupOptions.ShowDevInfo &&
            !StartupOptions.OpenRunDialog)
        {
            Exit();
            return;
        }

        if (StartupOptions.OpenRunDialog)
        {
            Launcher.ShowRunDialog(IntPtr.Zero, StartupOptions.RunDialogTitle, StartupOptions.RunDialogDescription);
            Exit();
            return;
        }

        if (AppSettings.LegacyMoreUi &&
            StartupOptions.Page != "home")
        {
            if (StartupOptions.Page == "settings" && AppSettings.EnterpriseNotShow)
            {
                StartupOptions.Page = "home";
                StartupOptions.HideBack = false;
                StartupOptions.ForceOverlay = false;
            }
            else
            {
                PageWindow.Open(StartupOptions.Page);
                return;
            }
        }

        if (StartupOptions.EulaOnly)
        {
            var eula = new EulaWindow(readOnly: true);
            eula.Activate();
            return;
        }

        var requireEula = !StartupOptions.HasCommandLine && string.IsNullOrEmpty(AppSettings.Eula);
        if (requireEula)
        {
            var eula = new EulaWindow(readOnly: false);
            eula.Activate();
            return;
        }

        ShowMainWindow();
    }

    public void ShowMainWindow()
    {
        if (WindowRegistry.MainWindow is MainWindow existing)
        {
            WindowInterop.Show(existing);
            WindowInterop.Activate(existing);
            return;
        }

        var window = new MainWindow(StartupOptions);
        WindowRegistry.MainWindow = window;
        WindowRegistry.Add(window);
        window.Activate();
        window.ApplyStartup();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);
}
