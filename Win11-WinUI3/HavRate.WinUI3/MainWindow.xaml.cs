using System;
using HavRate.Core.Enums;
using HavRate.Core.Models;
using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using HavRate.WinUI3.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;

namespace HavRate.WinUI3;

public sealed partial class MainWindow : Window
{
    private readonly HavocStore _store;
    private readonly ToastService _toast;
    private readonly DispatcherTimer _toastTimer;
    private bool _isSyncingNav;
    private bool _isAlwaysOnTop;

    public MainWindow(HavocStore store, ToastService toast)
    {
        _store = store;
        _toast = toast;

        InitializeComponent();

        WindowHelper.ConfigureMainWindow(this);
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.4) };
        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            ToastInfoBar.IsOpen = false;
        };

        RootGrid.ActualThemeChanged += (_, _) =>
        {
            ThemeHelper.UpdateTitleBarColors(this, RootGrid.ActualTheme);
            SyncPinTopVisuals();
        };
        _store.StateChanged += Store_StateChanged;
        _store.ThemeChanged += Store_ThemeChanged;
        _toast.MessageRequested += Toast_MessageRequested;
        Closed += MainWindow_Closed;

        ThemeHelper.ApplyTheme(this, RootGrid, _store.ThemeMode);
        SyncBadges();
        SyncPinTopVisuals();
        NavigateTo(_store.CurrentDestination, animate: false);
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        _toastTimer.Stop();
        _store.StateChanged -= Store_StateChanged;
        _store.ThemeChanged -= Store_ThemeChanged;
        _toast.MessageRequested -= Toast_MessageRequested;
    }

    private void Store_ThemeChanged(object? sender, EventArgs e)
    {
        ThemeHelper.ApplyTheme(this, RootGrid, _store.ThemeMode);
        SyncPinTopVisuals();
    }

    private void Store_StateChanged(object? sender, EventArgs e)
    {
        SyncBadges();
    }

    private void Toast_MessageRequested(object? sender, ToastMessageEventArgs e)
    {
        ToastInfoBar.Severity = e.Kind == ToastKind.Success
            ? InfoBarSeverity.Success
            : InfoBarSeverity.Informational;
        ToastInfoBar.Message = e.Message;
        ToastInfoBar.IsOpen = true;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    private void SyncBadges()
    {
        int historyCount = _store.HistoryEntries.Count;
        HistoryBadge.Value = historyCount;
        HistoryBadge.Visibility = historyCount > 0 ? Visibility.Visible : Visibility.Collapsed;

        int labCount = _store.ActiveLabFeatureCount;
        LabBadge.Value = labCount;
        LabBadge.Visibility = labCount > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer == NavItemPinTop)
        {
            ToggleAlwaysOnTop();
        }
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (_isSyncingNav) return;
        if (args.SelectedItemContainer is NavigationViewItem item && item.Tag is string tag)
        {
            AppDestination destination = tag switch
            {
                "Pure" => AppDestination.Pure,
                "Advanced" => AppDestination.Advanced,
                "History" => AppDestination.History,
                "Lab" => AppDestination.Lab,
                "Settings" => AppDestination.Settings,
                _ => AppDestination.Pure
            };
            NavigateTo(destination, animate: true);
        }
    }

    private void NavigateTo(AppDestination destination, bool animate)
    {
        _store.CurrentDestination = destination;

        Type pageType = destination switch
        {
            AppDestination.Pure => typeof(PureConvertPage),
            AppDestination.Advanced => typeof(AdvancedConvertPage),
            AppDestination.History => typeof(HistoryPage),
            AppDestination.Lab => typeof(LabPage),
            AppDestination.Settings => typeof(SettingsPage),
            _ => typeof(PureConvertPage)
        };

        _isSyncingNav = true;
        try
        {
            NavView.SelectedItem = destination switch
            {
                AppDestination.Pure => NavItemPure,
                AppDestination.Advanced => NavItemAdvanced,
                AppDestination.History => NavItemHistory,
                AppDestination.Lab => NavItemLab,
                AppDestination.Settings => NavItemSettings,
                _ => NavItemPure
            };
        }
        finally
        {
            _isSyncingNav = false;
        }

        if (ContentFrame.CurrentSourcePageType != pageType)
        {
            NavigationTransitionInfo transition = animate
                ? new EntranceNavigationTransitionInfo()
                : new SuppressNavigationTransitionInfo();
            ContentFrame.Navigate(pageType, null, transition);
        }
    }

    private void ToggleAlwaysOnTop()
    {
        _isAlwaysOnTop = WindowHelper.SetAlwaysOnTop(this, !_isAlwaysOnTop);
        SyncPinTopVisuals();
        _toast.Show(_isAlwaysOnTop ? "已开启窗口置顶" : "已取消窗口置顶", ToastKind.Informational);
    }

    private void SyncPinTopVisuals()
    {
        NavItemPinTop.Content = _isAlwaysOnTop ? "已置顶" : "窗口置顶";
        PinTopIcon.Glyph = _isAlwaysOnTop ? "\uE77A" : "\uE718";
        PinTopBadge.Visibility = _isAlwaysOnTop ? Visibility.Visible : Visibility.Collapsed;
        if (_isAlwaysOnTop)
        {
            PinTopIcon.Foreground = ThemeHelper.GetThemeBrush(RootGrid, "AccentTextFillColorPrimaryBrush");
        }
        else
        {
            PinTopIcon.ClearValue(IconElement.ForegroundProperty);
        }
        ToolTipService.SetToolTip(
            NavItemPinTop,
            _isAlwaysOnTop ? "取消窗口置顶 (Ctrl+Shift+T)" : "窗口置顶 (Ctrl+Shift+T)");
    }

    // Keyboard Shortcuts

    private void Shortcut_NavPure(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        NavigateTo(AppDestination.Pure, animate: true);
        args.Handled = true;
    }

    private void Shortcut_NavAdvanced(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        NavigateTo(AppDestination.Advanced, animate: true);
        args.Handled = true;
    }

    private void Shortcut_NavHistory(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        NavigateTo(AppDestination.History, animate: true);
        args.Handled = true;
    }

    private void Shortcut_NavLab(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        NavigateTo(AppDestination.Lab, animate: true);
        args.Handled = true;
    }

    private void Shortcut_NavSettings(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        NavigateTo(AppDestination.Settings, animate: true);
        args.Handled = true;
    }

    private void Shortcut_CopyPrimary(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        switch (_store.CurrentDestination)
        {
            case AppDestination.Pure:
            {
                CalcState state = _store.PureCalcState;
                if (state.IsValid && state.RmbFormatted != null && state.Remark != null)
                {
                    ClipboardHelper.CopyText(state.RmbFormatted);
                    _store.RecordHistory(state.RmbFormatted, state.Remark);
                    _toast.Show(_store.AutoSaveHistory ? "已复制金额并保存到折算历史" : "已复制金额到剪贴板");
                }
                break;
            }
            case AppDestination.Advanced:
            {
                CalcState state = _store.AdvancedCalcState;
                if (state.IsValid && state.RmbFormatted != null && state.Remark != null)
                {
                    ClipboardHelper.CopyText(state.Remark);
                    _store.RecordHistory(state.RmbFormatted, state.Remark);
                    _toast.Show(_store.AutoSaveHistory ? "已复制备注并保存到折算历史" : "已复制备注到剪贴板");
                }
                break;
            }
        }
        args.Handled = true;
    }

    private void Shortcut_CopyRemark(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        CalcState? active = _store.CurrentDestination switch
        {
            AppDestination.Pure => _store.PureCalcState,
            AppDestination.Advanced => _store.AdvancedCalcState,
            _ => null
        };

        if (active != null && active.IsValid && active.RmbFormatted != null && active.Remark != null)
        {
            ClipboardHelper.CopyText(active.Remark);
            _store.RecordHistory(active.RmbFormatted, active.Remark);
            _toast.Show(_store.AutoSaveHistory ? "已复制备注并保存到折算历史" : "已复制备注到剪贴板");
        }
        args.Handled = true;
    }

    private void Shortcut_ResetPage(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        switch (_store.CurrentDestination)
        {
            case AppDestination.Pure:
                _store.ResetPure();
                _toast.Show("已重置纯币折算", ToastKind.Informational);
                break;
            case AppDestination.Advanced:
                _store.ResetAdvanced();
                _toast.Show("已重置进阶折算", ToastKind.Informational);
                break;
        }
        args.Handled = true;
    }

    private void Shortcut_ToggleAlwaysOnTop(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        ToggleAlwaysOnTop();
        args.Handled = true;
    }
}
