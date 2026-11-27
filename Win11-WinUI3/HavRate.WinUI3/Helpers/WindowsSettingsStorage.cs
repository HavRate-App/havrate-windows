using System;
using System.IO;
using System.Runtime.InteropServices;
using HavRate.Core.Store;

namespace HavRate.WinUI3.Helpers;

public static class WindowsSettingsStorage
{
    private const int AppModelErrorNoPackage = 15700;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = false)]
    private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, char[]? packageFullName);

    public static bool IsPackaged { get; } = DetectIsPackaged();

    public static string ArchitectureLabel => RuntimeInformation.ProcessArchitecture switch
    {
        Architecture.Arm64 => "ARM64",
        Architecture.X64 => "x64",
        Architecture.X86 => "x86",
        _ => RuntimeInformation.ProcessArchitecture.ToString()
    };

    public static string PackagingModeLabel => IsPackaged ? "MSIX 打包版" : "独立便携版";

    public static string AppVersionLabel
    {
        get
        {
            Version? ver = typeof(App).Assembly.GetName().Version;
            if (ver == null) return "1.0";
            return ver.Build > 0 ? $"{ver.Major}.{ver.Minor}.{ver.Build}" : $"{ver.Major}.{ver.Minor}";
        }
    }

    public static ISettingsStorage CreateDefault()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
        {
            localAppData = AppContext.BaseDirectory;
        }
        string settingsPath = Path.Combine(localAppData, "HavRate", "settings.json");
        return new JsonFileSettingsStorage(settingsPath);
    }

    private static bool DetectIsPackaged()
    {
        try
        {
            int length = 0;
            int result = GetCurrentPackageFullName(ref length, null);
            return result != AppModelErrorNoPackage;
        }
        catch
        {
            return false;
        }
    }
}
