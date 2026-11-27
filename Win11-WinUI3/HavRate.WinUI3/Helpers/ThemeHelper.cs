using System.Collections.Generic;
using HavRate.Core.Enums;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace HavRate.WinUI3.Helpers;

public static class ThemeHelper
{
    public static ElementTheme ToElementTheme(ThemeMode mode) => mode switch
    {
        ThemeMode.Light => ElementTheme.Light,
        ThemeMode.Dark => ElementTheme.Dark,
        _ => ElementTheme.Default
    };

    public static void ApplyTheme(Window window, FrameworkElement root, ThemeMode mode)
    {
        ElementTheme elementTheme = ToElementTheme(mode);
        root.RequestedTheme = elementTheme;
        UpdateTitleBarColors(window, root.ActualTheme);
    }

    public static Brush GetThemeBrush(FrameworkElement scope, string key)
    {
        ElementTheme actual = scope.ActualTheme;
        string[] themeKeys = actual == ElementTheme.Light
            ? new[] { "Light", "Default" }
            : new[] { "Dark", "Default" };

        if (TryFindInDictionary(Application.Current.Resources, themeKeys, key, out Brush? found) && found != null)
        {
            return found;
        }

        if (Application.Current.Resources.TryGetValue(key, out object? fallback) && fallback is Brush fallbackBrush)
        {
            return fallbackBrush;
        }

        return new SolidColorBrush(actual == ElementTheme.Dark ? Colors.White : Colors.Black);
    }

    private static bool TryFindInDictionary(
        ResourceDictionary dict,
        string[] themeKeys,
        string resourceKey,
        out Brush? brush)
    {
        foreach (string tk in themeKeys)
        {
            if (dict.ThemeDictionaries.TryGetValue(tk, out object? tdObj)
                && tdObj is ResourceDictionary td
                && td.TryGetValue(resourceKey, out object? val)
                && val is Brush b)
            {
                brush = b;
                return true;
            }
        }

        IList<ResourceDictionary> merged = dict.MergedDictionaries;
        for (int i = merged.Count - 1; i >= 0; i--)
        {
            if (TryFindInDictionary(merged[i], themeKeys, resourceKey, out brush))
            {
                return true;
            }
        }

        brush = null;
        return false;
    }

    public static void UpdateTitleBarColors(Window window, ElementTheme actualTheme)
    {
        if (!AppWindowTitleBar.IsCustomizationSupported()) return;

        AppWindowTitleBar titleBar = window.AppWindow.TitleBar;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

        bool isDark = actualTheme == ElementTheme.Dark;
        if (isDark)
        {
            titleBar.ButtonForegroundColor = Colors.White;
            titleBar.ButtonHoverForegroundColor = Colors.White;
            titleBar.ButtonHoverBackgroundColor = Color.FromArgb(0x18, 0xFF, 0xFF, 0xFF);
            titleBar.ButtonPressedForegroundColor = Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF);
            titleBar.ButtonPressedBackgroundColor = Color.FromArgb(0x24, 0xFF, 0xFF, 0xFF);
            titleBar.ButtonInactiveForegroundColor = Color.FromArgb(0x88, 0xFF, 0xFF, 0xFF);
        }
        else
        {
            titleBar.ButtonForegroundColor = Color.FromArgb(0xFF, 0x1A, 0x1A, 0x1A);
            titleBar.ButtonHoverForegroundColor = Colors.Black;
            titleBar.ButtonHoverBackgroundColor = Color.FromArgb(0x12, 0x00, 0x00, 0x00);
            titleBar.ButtonPressedForegroundColor = Color.FromArgb(0xCC, 0x00, 0x00, 0x00);
            titleBar.ButtonPressedBackgroundColor = Color.FromArgb(0x1C, 0x00, 0x00, 0x00);
            titleBar.ButtonInactiveForegroundColor = Color.FromArgb(0x88, 0x00, 0x00, 0x00);
        }
    }
}
