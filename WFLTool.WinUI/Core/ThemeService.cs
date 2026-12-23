using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;

namespace WFLTool.Core;

public enum AppTheme
{
    System,
    Light,
    Dark,
}

/// <summary>主题管理：对应旧版注册表 NColor = White / Dark / Auto。</summary>
public static class ThemeService
{
    public static AppTheme Current
    {
        get
        {
            var value = AppSettings.ColorMode;
            return value switch
            {
                "White" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.System,
            };
        }
    }

    public static ElementTheme ElementTheme => Current switch
    {
        AppTheme.Light => ElementTheme.Light,
        AppTheme.Dark => ElementTheme.Dark,
        _ => ElementTheme.Default,
    };

    public static string DisplayName => Current switch
    {
        AppTheme.Light => "亮色",
        AppTheme.Dark => "暗色",
        _ => "跟随系统",
    };

    /// <summary>保存并立即应用主题。</summary>
    public static void Set(AppTheme theme)
    {
        AppSettings.ColorMode = theme switch
        {
            AppTheme.Light => "White",
            AppTheme.Dark => "Dark",
            _ => "Auto",
        };
        ApplyAll();
    }

    public static void Cycle()
    {
        Set(Current switch
        {
            AppTheme.System => AppTheme.Light,
            AppTheme.Light => AppTheme.Dark,
            _ => AppTheme.System,
        });
    }

    public static void ApplyAll()
    {
        foreach (var window in WindowRegistry.All)
        {
            if (window.Content is FrameworkElement root)
            {
                root.RequestedTheme = ElementTheme;
            }
        }
    }

    public static void Apply(FrameworkElement root)
    {
        root.RequestedTheme = ElementTheme;
    }

    public static void ApplyTitleBarTheme(Window window)
    {
        try
        {
            var dark = Current == AppTheme.Dark ||
                       (Current == AppTheme.System &&
                        Application.Current.RequestedTheme == ApplicationTheme.Dark);
            var foreground = dark
                ? global::Windows.UI.Color.FromArgb(255, 255, 255, 255)
                : global::Windows.UI.Color.FromArgb(255, 0, 0, 0);
            var inactive = dark
                ? global::Windows.UI.Color.FromArgb(255, 160, 160, 160)
                : global::Windows.UI.Color.FromArgb(255, 96, 96, 96);
            var hover = dark
                ? global::Windows.UI.Color.FromArgb(40, 255, 255, 255)
                : global::Windows.UI.Color.FromArgb(20, 0, 0, 0);
            var pressed = dark
                ? global::Windows.UI.Color.FromArgb(70, 255, 255, 255)
                : global::Windows.UI.Color.FromArgb(40, 0, 0, 0);

            var titleBar = window.AppWindow.TitleBar;
            try
            {
                titleBar.PreferredTheme = dark ? TitleBarTheme.Dark : TitleBarTheme.Light;
            }
            catch
            {
            }

            titleBar.ButtonBackgroundColor = global::Windows.UI.Color.FromArgb(0, 0, 0, 0);
            titleBar.ButtonInactiveBackgroundColor = global::Windows.UI.Color.FromArgb(0, 0, 0, 0);
            titleBar.ButtonForegroundColor = foreground;
            titleBar.ButtonInactiveForegroundColor = inactive;
            titleBar.ButtonHoverBackgroundColor = hover;
            titleBar.ButtonHoverForegroundColor = foreground;
            titleBar.ButtonPressedBackgroundColor = pressed;
            titleBar.ButtonPressedForegroundColor = foreground;
        }
        catch
        {
        }
    }
}
