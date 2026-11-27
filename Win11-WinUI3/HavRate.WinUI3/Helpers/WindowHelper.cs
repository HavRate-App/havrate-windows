using System;
using System.IO;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace HavRate.WinUI3.Helpers;

public static class WindowHelper
{
    public static void ConfigureMainWindow(Window window)
    {
        window.Title = "哈夫币折算器";
        AppWindow appWindow = window.AppWindow;

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
        if (File.Exists(iconPath))
        {
            appWindow.SetIcon(iconPath);
        }

        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = 540;
            presenter.PreferredMinimumHeight = 520;
        }

        DisplayArea? displayArea = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
        if (displayArea != null)
        {
            RectInt32 workArea = displayArea.WorkArea;
            int targetWidth = Math.Min(1080, (int)(workArea.Width * 0.86));
            int targetHeight = Math.Min(740, (int)(workArea.Height * 0.86));
            targetWidth = Math.Max(targetWidth, Math.Min(680, workArea.Width));
            targetHeight = Math.Max(targetHeight, Math.Min(560, workArea.Height));

            int x = workArea.X + (workArea.Width - targetWidth) / 2;
            int y = workArea.Y + (workArea.Height - targetHeight) / 2;
            appWindow.MoveAndResize(new RectInt32(x, y, targetWidth, targetHeight));
        }
        else
        {
            appWindow.Resize(new SizeInt32(1040, 720));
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
}
