using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;

namespace WFLTool.Core;

/// <summary>WinUI3 窗口的 Win32 辅助。</summary>
public static class WindowInterop
{
    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hWnd);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", CharSet = CharSet.Unicode)]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll", EntryPoint = "CallWindowProcW", CharSet = CharSet.Unicode)]
    private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    private delegate IntPtr WindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MinMaxInfo
    {
        public Point ptReserved;
        public Point ptMaxSize;
        public Point ptMaxPosition;
        public Point ptMinTrackSize;
        public Point ptMaxTrackSize;
    }

    private const int GwlWndProc = -4;
    private const uint WmGetMinMaxInfo = 0x0024;
    private static WindowProc? _minSizeWindowProc;
    private static IntPtr _previousWndProc;
    private static int _minWidthDip;
    private static int _minHeightDip;

    private static readonly IntPtr HwndTopmost = new(-1);
    private static readonly IntPtr HwndNoTopmost = new(-2);
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpShowWindow = 0x0040;

    public static IntPtr GetHwnd(Window window)
    {
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        return hwnd;
    }

    public static void SetTopmost(Window window, bool topmost)
    {
        try
        {
            var hwnd = GetHwnd(window);
            SetWindowPos(hwnd,
                topmost ? HwndTopmost : HwndNoTopmost,
                0, 0, 0, 0,
                SwpNoMove | SwpNoSize | SwpShowWindow);
        }
        catch
        {
        }
    }

    public static void Activate(Window window)
    {
        try
        {
            var hwnd = GetHwnd(window);
            ShowWindow(hwnd, 9);
            SetForegroundWindow(hwnd);
        }
        catch
        {
        }
    }

    public static void Hide(Window window)
    {
        try
        {
            ShowWindow(GetHwnd(window), 0);
        }
        catch
        {
        }
    }

    public static void Show(Window window)
    {
        try
        {
            ShowWindow(GetHwnd(window), 5);
        }
        catch
        {
        }
    }

    /// <summary>窗口所在显示器的 DPI 缩放比例（1.0 = 96 DPI）。</summary>
    public static double GetDpiScale(Window window)
    {
        try
        {
            var dpi = GetDpiForWindow(GetHwnd(window));
            return dpi > 0 ? dpi / 96.0 : 1.0;
        }
        catch
        {
            return 1.0;
        }
    }

    /// <summary>设置窗口最小尺寸（DIP，随 DPI 自动缩放），由系统在拖动缩放时直接限制，避免先缩小再回调恢复造成闪烁。</summary>
    public static void SetMinimumSize(Window window, int minWidthDip, int minHeightDip)
    {
        try
        {
            _minWidthDip = minWidthDip;
            _minHeightDip = minHeightDip;
            if (_previousWndProc != IntPtr.Zero)
            {
                return;
            }

            var hwnd = GetHwnd(window);
            _minSizeWindowProc = MinSizeWindowProc;
            _previousWndProc = SetWindowLongPtr(hwnd, GwlWndProc, Marshal.GetFunctionPointerForDelegate(_minSizeWindowProc));
        }
        catch
        {
        }
    }

    private static IntPtr MinSizeWindowProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == WmGetMinMaxInfo && lParam != IntPtr.Zero)
        {
            try
            {
                var info = Marshal.PtrToStructure<MinMaxInfo>(lParam);
                var dpi = GetDpiForWindow(hwnd);
                var scale = dpi > 0 ? dpi / 96.0 : 1.0;
                info.ptMinTrackSize.X = (int)Math.Round(_minWidthDip * scale);
                info.ptMinTrackSize.Y = (int)Math.Round(_minHeightDip * scale);
                Marshal.StructureToPtr(info, lParam, false);
            }
            catch
            {
            }
        }

        return CallWindowProc(_previousWndProc, hwnd, msg, wParam, lParam);
    }
}
