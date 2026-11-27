using System;
using HavRate.Core.Enums;
using HavRate.Core.Models;
using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HavRate.WinUI3.Views;

public sealed partial class SettingsPage : Page
{
    private readonly HavocStore _store = App.Store;
    private readonly ToastService _toast = App.Toast;
    private bool _isSyncing;
    private bool _isDialogOpen;

    public SettingsPage()
    {
        InitializeComponent();
        Loaded += Page_Loaded;
        Unloaded += Page_Unloaded;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        _store.StateChanged += Store_StateChanged;
        SyncFromStore();
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        _store.StateChanged -= Store_StateChanged;
    }

    private void Store_StateChanged(object? sender, EventArgs e)
    {
        SyncFromStore();
    }

    private void SettingsScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        double available = Math.Max(0, Math.Floor(e.NewSize.Width) - ViewportGrid.Padding.Left - ViewportGrid.Padding.Right);
        if (available > 0)
        {
            ContentStack.Width = Math.Min(available, 860);
        }
    }

    private void StartPageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetStartPage(StartPageCombo.SelectedIndex == 1 ? StartPageOption.Advanced : StartPageOption.Pure);
    }

    private void DefaultRateBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing) return;
        int caret = DefaultRateBox.SelectionStart;
        _store.SetDefaultRate(DefaultRateBox.Text);
        if (DefaultRateBox.Text != _store.DefaultRateText)
        {
            _isSyncing = true;
            DefaultRateBox.Text = _store.DefaultRateText;
            DefaultRateBox.SelectionStart = Math.Min(caret, DefaultRateBox.Text.Length);
            _isSyncing = false;
        }
    }

    private void ClearDefaultRateButton_Click(object sender, RoutedEventArgs e)
    {
        _store.SetDefaultRate(string.Empty);
    }

    private void DefaultUnitCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        CoinUnit unit = DefaultUnitCombo.SelectedIndex switch
        {
            0 => CoinUnit.None,
            1 => CoinUnit.K,
            2 => CoinUnit.M,
            3 => CoinUnit.B,
            _ => CoinUnit.M
        };
        _store.SetDefaultCoinUnit(unit);
    }

    private void DefaultPriceBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing || sender is not TextBox tb) return;
        int caret = tb.SelectionStart;
        string expected;
        if (tb == DefaultABigPriceBox)
        {
            _store.SetDefaultABigAmmoPrice(tb.Text);
            expected = _store.DefaultABigAmmoPriceText;
        }
        else if (tb == DefaultTier6PriceBox)
        {
            _store.SetDefaultTier6ArmorPrice(tb.Text);
            expected = _store.DefaultTier6ArmorPriceText;
        }
        else
        {
            _store.SetDefaultRedAmmoPrice(tb.Text);
            expected = _store.DefaultRedAmmoPriceText;
        }

        if (tb.Text != expected)
        {
            _isSyncing = true;
            tb.Text = expected;
            tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            _isSyncing = false;
        }
    }

    private void PrecisionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        AmountPrecision precision = PrecisionCombo.SelectedIndex switch
        {
            0 => AmountPrecision.TwoDecimals,
            1 => AmountPrecision.OneDecimal,
            2 => AmountPrecision.Integer,
            _ => AmountPrecision.TwoDecimals
        };
        _store.SetAmountPrecision(precision);
    }

    private void RoundingCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        AmountRounding rounding = RoundingCombo.SelectedIndex switch
        {
            0 => AmountRounding.HalfUp,
            1 => AmountRounding.Floor,
            2 => AmountRounding.Ceiling,
            _ => AmountRounding.HalfUp
        };
        _store.SetAmountRounding(rounding);
    }

    private void SeparatorCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        RemarkSeparator sep = SeparatorCombo.SelectedIndex switch
        {
            0 => RemarkSeparator.Pipe,
            1 => RemarkSeparator.Slash,
            2 => RemarkSeparator.Space,
            3 => RemarkSeparator.Newline,
            _ => RemarkSeparator.Pipe
        };
        _store.SetRemarkSeparator(sep);
    }

    private void IncludePriceToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetIncludeSpecialItemPriceInRemark(IncludePriceToggle.IsOn);
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        ThemeMode mode = ThemeCombo.SelectedIndex switch
        {
            0 => ThemeMode.System,
            1 => ThemeMode.Light,
            2 => ThemeMode.Dark,
            _ => ThemeMode.System
        };
        _store.SetThemeMode(mode);
    }

    private void DefaultLayerToggle_Click(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        if (sender == LayerSkinsToggle) _store.SetDefaultShowSkinsLayer(LayerSkinsToggle.IsChecked == true);
        else if (sender == LayerSafeBoxToggle) _store.SetDefaultShowSafeBoxLayer(LayerSafeBoxToggle.IsChecked == true);
        else if (sender == LayerBaseToggle) _store.SetDefaultShowBaseLayer(LayerBaseToggle.IsChecked == true);
        else if (sender == LayerSpecialToggle) _store.SetDefaultShowSpecialItemsLayer(LayerSpecialToggle.IsChecked == true);
    }

    private void AutoSaveHistoryToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetAutoSaveHistory(AutoSaveHistoryToggle.IsOn);
    }

    private void HistoryLimitCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        int limit = HistoryLimitCombo.SelectedIndex switch
        {
            0 => 20,
            1 => 50,
            2 => 100,
            _ => HavocStore.DefaultHistoryLimit
        };
        _store.SetHistoryLimit(limit);
    }

    private async void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isDialogOpen || XamlRoot == null || _store.HistoryEntries.Count == 0) return;
        _isDialogOpen = true;
        try
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme,
                Title = "清空折算历史",
                Content = $"确定要清空全部 {_store.HistoryEntries.Count} 条折算历史吗？此操作不可撤销。",
                PrimaryButtonText = "清空",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Close
            };
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                _store.ClearHistory();
                _toast.Show("已清空折算历史", ToastKind.Informational);
            }
        }
        finally
        {
            _isDialogOpen = false;
        }
    }

    private async void ResetDefaultsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isDialogOpen || XamlRoot == null) return;
        _isDialogOpen = true;
        try
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme,
                Title = "恢复默认设置",
                Content = "将「设置」中的所有偏好恢复为默认值，不影响已保存的折算历史和实验室开关。",
                PrimaryButtonText = "确定",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Primary
            };
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                _store.ResetDefaultSettings();
                _toast.Show("已恢复默认设置");
            }
        }
        finally
        {
            _isDialogOpen = false;
        }
    }

    private async void ShowChangelogButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isDialogOpen || XamlRoot == null) return;
        _isDialogOpen = true;
        try
        {
            var content = new StackPanel { Spacing = 12, MaxWidth = 440 };
            (string Title, string Desc)[] highlights =
            {
                ("遵循 Windows 11 Fluent 2 设计规范", "采用原生 WinUI 3 与 Mica 云母背景、沉浸式标题栏、左侧可折叠导航、SettingsCard / Expander 分层卡片，完整支持浅色 / 深色 / 跟随系统与系统强调色。"),
                ("原生双架构兼容（x64 & ARM64）", "零非托管 x86 第三方依赖，原生编译支持 Windows 11 x64 与 Windows 11 on ARM64，同时提供独立便携版与 MSIX 打包形态。"),
                ("高精度离线折算与进阶备注", "与 Apple / Android 端共享一致的精确十进制折算算法与皮肤目录，支持纯币折算、进阶折算、底部 Acrylic 悬浮结果栏、可搜索历史与全局键盘快捷键。"),
                ("窗口置顶（Always-on-Top）", "标题栏一键置顶或按 Ctrl+Shift+T，方便对照交易聊天窗口实时算价。")
            };

            foreach (var (title, desc) in highlights)
            {
                var itemStack = new StackPanel { Spacing = 3 };
                itemStack.Children.Add(new TextBlock
                {
                    Text = $"• {title}",
                    FontSize = 14,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                });
                itemStack.Children.Add(new TextBlock
                {
                    Text = desc,
                    FontSize = 12,
                    Foreground = ThemeHelper.GetThemeBrush(this, "TextFillColorSecondaryBrush"),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(12, 0, 0, 0)
                });
                content.Children.Add(itemStack);
            }

            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme,
                Title = $"更新说明 · V{WindowsSettingsStorage.AppVersionLabel}",
                Content = new ScrollViewer { Content = content, MaxHeight = 420 },
                CloseButtonText = "知道了",
                DefaultButton = ContentDialogButton.Close
            };
            await dialog.ShowAsync();
        }
        finally
        {
            _isDialogOpen = false;
        }
    }

    private void SyncFromStore()
    {
        _isSyncing = true;
        try
        {
            StartPageCombo.SelectedIndex = _store.StartPage == StartPageOption.Advanced ? 1 : 0;

            if (DefaultRateBox.Text != _store.DefaultRateText)
                DefaultRateBox.Text = _store.DefaultRateText;
            ClearDefaultRateButton.Visibility = string.IsNullOrEmpty(_store.DefaultRateText)
                ? Visibility.Collapsed
                : Visibility.Visible;
            DefaultRateErrorText.Visibility = _store.IsDefaultRateInvalid
                ? Visibility.Visible
                : Visibility.Collapsed;

            DefaultUnitCombo.SelectedIndex = _store.DefaultCoinUnit switch
            {
                CoinUnit.None => 0,
                CoinUnit.K => 1,
                CoinUnit.M => 2,
                CoinUnit.B => 3,
                _ => 2
            };

            if (DefaultABigPriceBox.Text != _store.DefaultABigAmmoPriceText)
                DefaultABigPriceBox.Text = _store.DefaultABigAmmoPriceText;
            if (DefaultTier6PriceBox.Text != _store.DefaultTier6ArmorPriceText)
                DefaultTier6PriceBox.Text = _store.DefaultTier6ArmorPriceText;
            if (DefaultRedAmmoPriceBox.Text != _store.DefaultRedAmmoPriceText)
                DefaultRedAmmoPriceBox.Text = _store.DefaultRedAmmoPriceText;

            PrecisionCombo.SelectedIndex = _store.AmountPrecision switch
            {
                AmountPrecision.TwoDecimals => 0,
                AmountPrecision.OneDecimal => 1,
                AmountPrecision.Integer => 2,
                _ => 0
            };

            RoundingCombo.SelectedIndex = _store.AmountRounding switch
            {
                AmountRounding.HalfUp => 0,
                AmountRounding.Floor => 1,
                AmountRounding.Ceiling => 2,
                _ => 0
            };

            SeparatorCombo.SelectedIndex = _store.RemarkSeparator switch
            {
                RemarkSeparator.Pipe => 0,
                RemarkSeparator.Slash => 1,
                RemarkSeparator.Space => 2,
                RemarkSeparator.Newline => 3,
                _ => 0
            };

            CalcState sample = _store.SettingsSampleCalcState;
            if (sample.IsValid)
            {
                SampleCalcText.Text = $"示例（53.05M 按 1:53）：¥{sample.RmbFormatted}";
                SampleRemarkText.Text = sample.Remark ?? string.Empty;
            }

            IncludePriceToggle.IsOn = _store.IncludeSpecialItemPriceInRemark;

            ThemeCombo.SelectedIndex = _store.ThemeMode switch
            {
                ThemeMode.System => 0,
                ThemeMode.Light => 1,
                ThemeMode.Dark => 2,
                _ => 0
            };

            LayerSkinsToggle.IsChecked = _store.DefaultShowSkinsLayer;
            LayerSafeBoxToggle.IsChecked = _store.DefaultShowSafeBoxLayer;
            LayerBaseToggle.IsChecked = _store.DefaultShowBaseLayer;
            LayerSpecialToggle.IsChecked = _store.DefaultShowSpecialItemsLayer;

            AutoSaveHistoryToggle.IsOn = _store.AutoSaveHistory;
            HistoryLimitCombo.SelectedIndex = _store.HistoryLimit switch
            {
                20 => 0,
                50 => 1,
                100 => 2,
                _ => 1
            };

            int historyCount = _store.HistoryEntries.Count;
            ClearHistoryButton.Content = historyCount == 0 ? "清空历史" : $"清空历史 ({historyCount})";
            ClearHistoryButton.IsEnabled = historyCount > 0;

            AboutVersionSubtitle.Text = $"版本 V{WindowsSettingsStorage.AppVersionLabel} · Windows 11 原生版 (WinUI 3)";
            AboutBuildBadge.Text = WindowsSettingsStorage.ArchitectureLabel;
            RuntimeInfoText.Text = $"Windows {WindowsSettingsStorage.ArchitectureLabel} · {WindowsSettingsStorage.PackagingModeLabel}";
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
