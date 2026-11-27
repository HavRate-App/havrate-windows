using System;
using System.Collections.Generic;
using HavRate.Core.Engine;
using HavRate.Core.Enums;
using HavRate.Core.Models;
using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;

namespace HavRate.WinUI3.Views;

public sealed partial class AdvancedConvertPage : Page
{
    private readonly HavocStore _store = App.Store;
    private readonly ToastService _toast = App.Toast;
    private bool _isSyncing;
    private bool _isDialogOpen;
    private bool _isStickyPreviewExpanded;

    public AdvancedConvertPage()
    {
        InitializeComponent();

        SafeSlotsSelector.Configure(
            title: "保险格数",
            subtitle: null,
            primaryOptions: new[] { 6, 9 },
            secondaryOptions: new[] { 2, 4 },
            secondaryLabel: "2/4格",
            unitSuffix: "格",
            selectedValue: _store.SafeSlots);

        StaminaSelector.Configure(
            title: "体力",
            subtitle: "训练中心",
            primaryOptions: new[] { 5, 6, 7 },
            secondaryOptions: new[] { 1, 2, 3, 4 },
            secondaryLabel: "1-4级",
            unitSuffix: "级",
            selectedValue: _store.StaminaLevel);

        WeightSelector.Configure(
            title: "负重",
            subtitle: "靶场",
            primaryOptions: new[] { 5, 6, 7 },
            secondaryOptions: new[] { 1, 2, 3, 4 },
            secondaryLabel: "1-4级",
            unitSuffix: "级",
            selectedValue: _store.WeightLevel);

        SafeSlotsSelector.SelectionChanged += SafeSlotsSelector_SelectionChanged;
        StaminaSelector.SelectionChanged += StaminaSelector_SelectionChanged;
        WeightSelector.SelectionChanged += WeightSelector_SelectionChanged;

        Loaded += Page_Loaded;
        Unloaded += Page_Unloaded;
        ActualThemeChanged += (_, _) => SyncFromStore();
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

    private void Page_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool isWide = e.NewSize.Width >= 780;
        WideResultColumn.Width = isWide ? new GridLength(340) : new GridLength(0);
        WideResultPane.Visibility = isWide ? Visibility.Visible : Visibility.Collapsed;
        StickyBottomBar.Visibility = isWide ? Visibility.Collapsed : Visibility.Visible;
        ContentGrid.ColumnSpacing = isWide ? 20 : 0;
    }

    private void CoinTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing) return;
        int caret = CoinTextBox.SelectionStart;
        _store.UpdateAdvancedCoinInput(CoinTextBox.Text);
        if (CoinTextBox.Text != _store.CoinText)
        {
            _isSyncing = true;
            CoinTextBox.Text = _store.CoinText;
            CoinTextBox.SelectionStart = Math.Min(caret, CoinTextBox.Text.Length);
            _isSyncing = false;
        }
    }

    private void CoinTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            RateTextBox.Focus(FocusState.Programmatic);
            e.Handled = true;
        }
    }

    private void RateTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing) return;
        int caret = RateTextBox.SelectionStart;
        _store.UpdateAdvancedRate(RateTextBox.Text);
        if (RateTextBox.Text != _store.RateText)
        {
            _isSyncing = true;
            RateTextBox.Text = _store.RateText;
            RateTextBox.SelectionStart = Math.Min(caret, RateTextBox.Text.Length);
            _isSyncing = false;
        }
    }

    private void UnitButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        if (sender == UnitNoneButton) _store.SelectAdvancedCoinUnit(CoinUnit.None);
        else if (sender == UnitKButton) _store.SelectAdvancedCoinUnit(CoinUnit.K);
        else if (sender == UnitMButton) _store.SelectAdvancedCoinUnit(CoinUnit.M);
        else if (sender == UnitBButton) _store.SelectAdvancedCoinUnit(CoinUnit.B);
    }

    private void LayerExpander_Expanding(Expander sender, ExpanderExpandingEventArgs args)
    {
        if (_isSyncing) return;
        SetLayerExpanded(sender, true);
    }

    private void LayerExpander_Collapsed(Expander sender, ExpanderCollapsedEventArgs args)
    {
        if (_isSyncing) return;
        SetLayerExpanded(sender, false);
    }

    private void SetLayerExpanded(Expander sender, bool isExpanded)
    {
        if (sender == SkinsExpander) _store.ShowSkinsLayer = isExpanded;
        else if (sender == SafeBoxExpander) _store.ShowSafeBoxLayer = isExpanded;
        else if (sender == BaseExpander) _store.ShowBaseLayer = isExpanded;
        else if (sender == SpecialItemsExpander) _store.ShowSpecialItemsLayer = isExpanded;
    }

    private void SafeSlotsSelector_SelectionChanged(object? sender, int value)
    {
        if (_isSyncing) return;
        _store.SafeSlots = value;
    }

    private void StaminaSelector_SelectionChanged(object? sender, int value)
    {
        if (_isSyncing) return;
        _store.StaminaLevel = value;
    }

    private void WeightSelector_SelectionChanged(object? sender, int value)
    {
        if (_isSyncing) return;
        _store.WeightLevel = value;
    }

    private void TrialCardToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.HasNineSlotTrialCard = TrialCardToggle.IsOn;
    }

    private void TrialCardCountBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing) return;
        int caret = TrialCardCountBox.SelectionStart;
        _store.UpdateNineSlotTrialCardCount(TrialCardCountBox.Text);
        if (TrialCardCountBox.Text != _store.NineSlotTrialCardCountText)
        {
            _isSyncing = true;
            TrialCardCountBox.Text = _store.NineSlotTrialCardCountText;
            TrialCardCountBox.SelectionStart = Math.Min(caret, TrialCardCountBox.Text.Length);
            _isSyncing = false;
        }
    }

    private void DivingCenterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        int idx = DivingCenterCombo.SelectedIndex;
        _store.DivingCenterLevel = idx > 0 ? idx : null;
    }

    private void DecontaminationCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;
        int idx = DecontaminationCombo.SelectedIndex;
        _store.DecontaminationLevel = idx > 0 ? idx : null;
    }

    private void SpecialItemToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        if (sender == ABigToggle) _store.HasABigAmmo = ABigToggle.IsOn;
        else if (sender == Tier6Toggle) _store.HasTier6Armor = Tier6Toggle.IsOn;
        else if (sender == RedAmmoToggle) _store.HasRedAmmo = RedAmmoToggle.IsOn;
    }

    private void SpecialItemInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing || sender is not TextBox tb) return;
        int caret = tb.SelectionStart;
        string expected;

        if (tb == ABigCountBox)
        {
            _store.UpdateABigAmmoCount(tb.Text);
            expected = _store.ABigAmmoCountText;
        }
        else if (tb == ABigPriceBox)
        {
            _store.UpdateABigAmmoUnitPrice(tb.Text);
            expected = _store.ABigAmmoUnitPriceText;
        }
        else if (tb == Tier6CountBox)
        {
            _store.UpdateTier6ArmorCount(tb.Text);
            expected = _store.Tier6ArmorCountText;
        }
        else if (tb == Tier6PriceBox)
        {
            _store.UpdateTier6ArmorUnitPrice(tb.Text);
            expected = _store.Tier6ArmorUnitPriceText;
        }
        else if (tb == RedAmmoCountBox)
        {
            _store.UpdateRedAmmoCount(tb.Text);
            expected = _store.RedAmmoCountText;
        }
        else
        {
            _store.UpdateRedAmmoUnitPrice(tb.Text);
            expected = _store.RedAmmoUnitPriceText;
        }

        if (tb.Text != expected)
        {
            _isSyncing = true;
            tb.Text = expected;
            tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            _isSyncing = false;
        }
    }

    private void CopyRemarkButton_Click(object sender, RoutedEventArgs e)
    {
        CalcState state = _store.AdvancedCalcState;
        if (!state.IsValid || state.RmbFormatted == null || state.Remark == null) return;

        ClipboardHelper.CopyText(state.Remark);
        _store.RecordHistory(state.RmbFormatted, state.Remark);
        _toast.Show(_store.AutoSaveHistory ? "已复制备注并保存到折算历史" : "已复制备注到剪贴板");
    }

    private void CopyAmountButton_Click(object sender, RoutedEventArgs e)
    {
        CalcState state = _store.AdvancedCalcState;
        if (!state.IsValid || state.RmbFormatted == null || state.Remark == null) return;

        ClipboardHelper.CopyText(state.RmbFormatted);
        _store.RecordHistory(state.RmbFormatted, state.Remark);
        _toast.Show(_store.AutoSaveHistory ? "已复制金额并保存到折算历史" : "已复制金额到剪贴板");
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        _store.ResetAdvanced();
        _isStickyPreviewExpanded = false;
        _toast.Show("已重置进阶折算", ToastKind.Informational);
    }

    private void ToggleStickyPreview_Click(object sender, RoutedEventArgs e)
    {
        if (!_store.AdvancedCalcState.IsValid) return;
        _isStickyPreviewExpanded = !_isStickyPreviewExpanded;
        SyncResultPanels();
    }

    private async void OpenSkinDialogAsync(SkinCategory category)
    {
        if (_isDialogOpen || XamlRoot == null) return;
        _isDialogOpen = true;
        try
        {
            var dialog = new SkinSelectDialog(_store, category)
            {
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme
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
            // Section 1: Inputs
            if (CoinTextBox.Text != _store.CoinText) CoinTextBox.Text = _store.CoinText;
            CoinTextBox.PlaceholderText = _store.AutoDetectCoinUnit && _store.CoinUnit == CoinUnit.None
                ? "例如 530000 或 53M"
                : _store.CoinUnit.GetPlaceholder();

            string suffix = _store.CoinUnit.GetSuffix();
            UnitSuffixBadge.Visibility = string.IsNullOrEmpty(suffix) ? Visibility.Collapsed : Visibility.Visible;
            UnitSuffixBadgeText.Text = $"单位：{suffix}";

            UnitNoneButton.IsChecked = _store.CoinUnit == CoinUnit.None;
            UnitKButton.IsChecked = _store.CoinUnit == CoinUnit.K;
            UnitMButton.IsChecked = _store.CoinUnit == CoinUnit.M;
            UnitBButton.IsChecked = _store.CoinUnit == CoinUnit.B;

            if (RateTextBox.Text != _store.RateText) RateTextBox.Text = _store.RateText;
            bool rateInvalid = _store.IsAdvancedRateInvalid;
            RateErrorText.Visibility = rateInvalid ? Visibility.Visible : Visibility.Collapsed;
            RateFieldLabel.Foreground = ThemeHelper.GetThemeBrush(
                this,
                rateInvalid ? "SystemFillColorCriticalBrush" : "TextFillColorSecondaryBrush");

            // Expander states
            SkinsExpander.IsExpanded = _store.ShowSkinsLayer;
            SafeBoxExpander.IsExpanded = _store.ShowSafeBoxLayer;
            BaseExpander.IsExpanded = _store.ShowBaseLayer;
            SpecialItemsExpander.IsExpanded = _store.ShowSpecialItemsLayer;

            // Section 2: Skins
            SyncSkinsSection();

            // Section 3: Safe Box
            SafeSlotsSelector.SetSelectedValue(_store.SafeSlots);
            TrialCardToggle.IsOn = _store.HasNineSlotTrialCard;
            TrialCardCountRow.Visibility = _store.HasNineSlotTrialCard ? Visibility.Visible : Visibility.Collapsed;
            if (TrialCardCountBox.Text != _store.NineSlotTrialCardCountText)
                TrialCardCountBox.Text = _store.NineSlotTrialCardCountText;
            SafeBoxSummaryText.Text = BuildSafeBoxSummary();

            // Section 4: Base
            StaminaSelector.SetSelectedValue(_store.StaminaLevel);
            WeightSelector.SetSelectedValue(_store.WeightLevel);
            DivingCenterCombo.SelectedIndex = _store.DivingCenterLevel ?? 0;
            DecontaminationCombo.SelectedIndex = _store.DecontaminationLevel ?? 0;
            BaseSummaryText.Text = BuildBaseSummary();

            // Section 5: Special Items
            SyncSpecialItemsSection();

            // Results
            SyncResultPanels();
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private void SyncSkinsSection()
    {
        var categories = new List<SkinCategory> { SkinCategory.Red };
        if (_store.ShowSpecialGoldSkin) categories.Add(SkinCategory.SpecialGold);
        if (_store.ShowGoldSkin) categories.Add(SkinCategory.Gold);
        categories.Add(SkinCategory.Knife);

        var ownedParts = new List<string>();
        foreach (SkinCategory cat in categories)
        {
            if (!_store.HasSkin(cat)) continue;
            int count = _store.SelectedSkins(cat).Count;
            ownedParts.Add(count > 0 ? $"{cat.GetLabel()}{count}款" : $"{cat.GetLabel()}有");
        }
        SkinsSummaryText.Text = ownedParts.Count == 0 ? "无" : string.Join(" · ", ownedParts);

        SkinsRowsPanel.Children.Clear();
        Brush cardFill = ThemeHelper.GetThemeBrush(this, "ControlFillColorDefaultBrush");
        Brush cardStroke = ThemeHelper.GetThemeBrush(this, "ControlStrokeColorDefaultBrush");
        Brush primaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorPrimaryBrush");
        Brush secondaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorSecondaryBrush");
        Brush accentBrush = ThemeHelper.GetThemeBrush(this, "AccentTextFillColorPrimaryBrush");

        foreach (SkinCategory category in categories)
        {
            SkinCategory captured = category;
            bool isOwned = _store.HasSkin(captured);
            IReadOnlyList<string> selected = _store.SelectedSkins(captured);

            string badgeText = !isOwned
                ? "无"
                : (selected.Count == 0 ? "有" : $"已选 {selected.Count} 款");

            var stack = new StackPanel { Spacing = 4 };
            var topGrid = new Grid { ColumnSpacing = 8 };
            topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            topGrid.Children.Add(new TextBlock
            {
                Text = captured.GetLabel(),
                FontSize = 14,
                Foreground = primaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            });

            var badgeBlock = new TextBlock
            {
                Text = badgeText,
                FontSize = 13,
                FontWeight = isOwned ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal,
                Foreground = isOwned ? accentBrush : secondaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(badgeBlock, 1);
            topGrid.Children.Add(badgeBlock);

            var chevron = new FontIcon
            {
                Glyph = "\uE76C",
                FontSize = 11,
                Foreground = secondaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(chevron, 2);
            topGrid.Children.Add(chevron);

            stack.Children.Add(topGrid);

            if (isOwned && selected.Count > 0)
            {
                stack.Children.Add(new TextBlock
                {
                    Text = string.Join("、", selected),
                    FontSize = 12,
                    Foreground = secondaryBrush,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxLines = 1
                });
            }

            var btn = new Button
            {
                Content = stack,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Padding = new Thickness(12, 10, 12, 10),
                CornerRadius = new CornerRadius(4),
                Background = cardFill,
                BorderBrush = cardStroke,
                BorderThickness = new Thickness(1)
            };
            btn.Click += (_, _) => OpenSkinDialogAsync(captured);
            SkinsRowsPanel.Children.Add(btn);
        }
    }

    private string BuildSafeBoxSummary()
    {
        var parts = new List<string> { $"{_store.SafeSlots}格" };
        if (_store.HasNineSlotTrialCard)
        {
            if (int.TryParse(_store.NineSlotTrialCardCountText, out int count) && count > 0)
                parts.Add($"体验卡{count}张");
            else
                parts.Add("9格体验卡");
        }
        return string.Join(" · ", parts);
    }

    private string BuildBaseSummary()
    {
        var parts = new List<string> { $"体力{_store.StaminaLevel}级", $"负重{_store.WeightLevel}级" };
        if (_store.DivingCenterLevel.HasValue) parts.Add($"潜水{_store.DivingCenterLevel.Value}级");
        if (_store.DecontaminationLevel.HasValue) parts.Add($"洗消{_store.DecontaminationLevel.Value}级");
        return string.Join(" · ", parts);
    }

    private void SyncSpecialItemsSection()
    {
        ABigToggle.IsOn = _store.HasABigAmmo;
        ABigInputsGrid.Visibility = _store.HasABigAmmo ? Visibility.Visible : Visibility.Collapsed;
        if (ABigCountBox.Text != _store.ABigAmmoCountText) ABigCountBox.Text = _store.ABigAmmoCountText;
        if (ABigPriceBox.Text != _store.ABigAmmoUnitPriceText) ABigPriceBox.Text = _store.ABigAmmoUnitPriceText;
        ExactDecimal aBigSub = HavocCalculator.CalcSpecialItemSubtotal(_store.HasABigAmmo, _store.ABigAmmoCountText, _store.ABigAmmoUnitPriceText);
        ABigSubtotalBadge.Visibility = aBigSub.IsPositive ? Visibility.Visible : Visibility.Collapsed;
        if (aBigSub.IsPositive) ABigSubtotalText.Text = $"+¥{HavocCalculator.CleanString(aBigSub)}";

        Tier6Toggle.IsOn = _store.HasTier6Armor;
        Tier6InputsGrid.Visibility = _store.HasTier6Armor ? Visibility.Visible : Visibility.Collapsed;
        if (Tier6CountBox.Text != _store.Tier6ArmorCountText) Tier6CountBox.Text = _store.Tier6ArmorCountText;
        if (Tier6PriceBox.Text != _store.Tier6ArmorUnitPriceText) Tier6PriceBox.Text = _store.Tier6ArmorUnitPriceText;
        ExactDecimal tier6Sub = HavocCalculator.CalcSpecialItemSubtotal(_store.HasTier6Armor, _store.Tier6ArmorCountText, _store.Tier6ArmorUnitPriceText);
        Tier6SubtotalBadge.Visibility = tier6Sub.IsPositive ? Visibility.Visible : Visibility.Collapsed;
        if (tier6Sub.IsPositive) Tier6SubtotalText.Text = $"+¥{HavocCalculator.CleanString(tier6Sub)}";

        RedAmmoToggle.IsOn = _store.HasRedAmmo;
        RedAmmoInputsGrid.Visibility = _store.HasRedAmmo ? Visibility.Visible : Visibility.Collapsed;
        if (RedAmmoCountBox.Text != _store.RedAmmoCountText) RedAmmoCountBox.Text = _store.RedAmmoCountText;
        if (RedAmmoPriceBox.Text != _store.RedAmmoUnitPriceText) RedAmmoPriceBox.Text = _store.RedAmmoUnitPriceText;
        ExactDecimal redSub = HavocCalculator.CalcSpecialItemSubtotal(_store.HasRedAmmo, _store.RedAmmoCountText, _store.RedAmmoUnitPriceText);
        RedAmmoSubtotalBadge.Visibility = redSub.IsPositive ? Visibility.Visible : Visibility.Collapsed;
        if (redSub.IsPositive) RedAmmoSubtotalText.Text = $"+¥{HavocCalculator.CleanString(redSub)}";

        int enabledCount = (_store.HasABigAmmo ? 1 : 0) + (_store.HasTier6Armor ? 1 : 0) + (_store.HasRedAmmo ? 1 : 0);
        if (enabledCount == 0)
        {
            SpecialItemsSummaryText.Text = "未添加";
        }
        else if (_store.SpecialItemsRmb.IsPositive)
        {
            SpecialItemsSummaryText.Text = $"{enabledCount}项 · 小计 ¥{HavocCalculator.CleanString(_store.SpecialItemsRmb)}";
        }
        else
        {
            SpecialItemsSummaryText.Text = $"已启用 {enabledCount} 项";
        }
    }

    private void SyncResultPanels()
    {
        CalcState calc = _store.AdvancedCalcState;
        Brush accentBrush = ThemeHelper.GetThemeBrush(this, "AccentTextFillColorPrimaryBrush");
        Brush primaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorPrimaryBrush");
        Brush secondaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorSecondaryBrush");
        Brush tertiaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorTertiaryBrush");
        Brush errorBrush = ThemeHelper.GetThemeBrush(this, "SystemFillColorCriticalBrush");

        if (calc.IsValid)
        {
            string amountDisplay = $"¥{calc.RmbFormatted}";
            string remark = calc.Remark ?? string.Empty;

            WideAmountText.Text = amountDisplay;
            WideAmountText.Foreground = accentBrush;
            WideBreakdownText.Text = calc.BreakdownText ?? string.Empty;
            WideBreakdownText.Visibility = string.IsNullOrEmpty(calc.BreakdownText) ? Visibility.Collapsed : Visibility.Visible;
            WideRemarkText.Text = remark;
            WideRemarkText.Foreground = primaryBrush;
            WideCopyRemarkButton.IsEnabled = true;
            WideCopyAmountButton.IsEnabled = true;

            StickyAmountText.Text = amountDisplay;
            StickyAmountText.Foreground = accentBrush;
            StickySubtitleText.Text = !string.IsNullOrEmpty(calc.BreakdownText)
                ? calc.BreakdownText
                : remark.Replace("\n", " · ");
            StickySubtitleText.Foreground = secondaryBrush;
            StickyChevronIcon.Visibility = Visibility.Visible;
            StickyChevronIcon.Glyph = _isStickyPreviewExpanded ? "\uE70D" : "\uE70E";
            StickyRemarkPreviewPanel.Visibility = _isStickyPreviewExpanded ? Visibility.Visible : Visibility.Collapsed;
            StickyRemarkText.Text = remark;
            StickyCopyRemarkButton.IsEnabled = true;
        }
        else
        {
            _isStickyPreviewExpanded = false;
            string message = calc.IsError && !string.IsNullOrEmpty(calc.ErrorMessage)
                ? calc.ErrorMessage
                : "请输入哈夫币数量与比例后生成备注";

            WideAmountText.Text = "¥--";
            WideAmountText.Foreground = tertiaryBrush;
            WideBreakdownText.Visibility = Visibility.Collapsed;
            WideRemarkText.Text = message;
            WideRemarkText.Foreground = calc.IsError ? errorBrush : secondaryBrush;
            WideCopyRemarkButton.IsEnabled = false;
            WideCopyAmountButton.IsEnabled = false;

            StickyAmountText.Text = "¥--";
            StickyAmountText.Foreground = tertiaryBrush;
            StickySubtitleText.Text = message;
            StickySubtitleText.Foreground = calc.IsError ? errorBrush : secondaryBrush;
            StickyChevronIcon.Visibility = Visibility.Collapsed;
            StickyRemarkPreviewPanel.Visibility = Visibility.Collapsed;
            StickyCopyRemarkButton.IsEnabled = false;
        }
    }
}
