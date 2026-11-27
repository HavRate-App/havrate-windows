using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using WinRT.Interop;

namespace HavRate.WinUI3.Helpers;

public static class WindowHelper
{
    [DllImport("user32.dll", SetLastError = false)]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    public static void ConfigureMainWindow(Window window)
    {
        window.Title = "哈夫币折算器";
        AppWindow appWindow = window.AppWindow;

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
        if (File.Exists(iconPath))
        {
            appWindow.SetIcon(iconPath);
        }

        double scale = GetWindowScaleFactor(window);

        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = (int)Math.Round(560 * scale);
            presenter.PreferredMinimumHeight = (int)Math.Round(520 * scale);
        }

        DisplayArea? displayArea = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
        if (displayArea != null)
        {
            RectInt32 workArea = displayArea.WorkArea;
            int desiredWidth = (int)Math.Round(1080 * scale);
            int desiredHeight = (int)Math.Round(720 * scale);
            int targetWidth = Math.Min(desiredWidth, (int)(workArea.Width * 0.88));
            int targetHeight = Math.Min(desiredHeight, (int)(workArea.Height * 0.88));
            targetWidth = Math.Max(targetWidth, Math.Min((int)Math.Round(680 * scale), workArea.Width));
            targetHeight = Math.Max(targetHeight, Math.Min((int)Math.Round(560 * scale), workArea.Height));

            int x = workArea.X + (workArea.Width - targetWidth) / 2;
            int y = workArea.Y + (workArea.Height - targetHeight) / 2;
            appWindow.MoveAndResize(new RectInt32(x, y, targetWidth, targetHeight));
        }
        else
        {
            appWindow.Resize(new SizeInt32((int)Math.Round(1080 * scale), (int)Math.Round(720 * scale)));
        }
    }

    public static bool SetAlwaysOnTop(Window window, bool enabled)
    {
        if (window.AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = enabled;
            return presenter.IsAlwaysOnTop;
        }
        return false;
    }

    private static double GetWindowScaleFactor(Window window)
    {
        try
        {
            IntPtr hwnd = WindowNative.GetWindowHandle(window);
            uint dpi = GetDpiForWindow(hwnd);
            if (dpi >= 96)
            {
                return dpi / 96.0;
            }
        }
        catch
        {
            // Fallback to 1.0 if DPI query is unavailable.
        }
        return 1.0;
    }
}
