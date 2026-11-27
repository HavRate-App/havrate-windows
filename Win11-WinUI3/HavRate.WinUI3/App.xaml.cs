using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using Microsoft.UI.Xaml;

namespace HavRate.WinUI3;

public partial class App : Application
{
    public static HavocStore Store { get; private set; } = null!;
    public static ToastService Toast { get; } = new ToastService();
    public static MainWindow? MainWindowInstance { get; private set; }

    public App()
    {
        InitializeComponent();
        Store = new HavocStore(WindowsSettingsStorage.CreateDefault());
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindowInstance = new MainWindow(Store, Toast);
        MainWindowInstance.Activate();
    }
}
