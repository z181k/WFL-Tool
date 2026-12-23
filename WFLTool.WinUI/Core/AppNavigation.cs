using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WFLTool.Windows;

namespace WFLTool.Core;

/// <summary>跨页面统一的导航入口。</summary>
public static class AppNavigation
{
    public static MainWindow? Shell => WindowRegistry.MainWindow as MainWindow;

    public static void Open(string tag, bool showBack = true)
    {
        if (tag == "settings" && AppSettings.EnterpriseNotShow)
        {
            return;
        }

        if (tag == "home")
        {
            if (Shell is not null)
            {
                Shell.NavigateTo("home", showBack: false);
            }
            return;
        }

        if (PageWindow.Active is not null)
        {
            PageWindow.Open(tag);
            return;
        }

        if (AppSettings.LegacyMoreUi)
        {
            PageWindow.Open(tag);
            return;
        }

        if (Shell is null)
        {
            PageWindow.Open(tag);
            return;
        }

        Shell.NavigateTo(tag, showBack);
    }
}
