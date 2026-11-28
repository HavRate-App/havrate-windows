using System;
using System.Collections.Generic;
using System.Linq;
using HavRate.Core.Models;
using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;

namespace HavRate.WinUI3.Views;

public sealed partial class HistoryPage : Page
{
    private readonly HavocStore _store = App.Store;
    private readonly ToastService _toast = App.Toast;
    private string _searchQuery = string.Empty;
    private bool _isDialogOpen;

    public HistoryPage()
    {
        InitializeComponent();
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

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        _searchQuery = sender.Text ?? string.Empty;
        SyncFromStore();
    }

    private async void ClearAllButton_Click(object sender, RoutedEventArgs e)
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
                PrimaryButtonText = "清空全部",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Close
            };
            ContentDialogResult result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                _store.ClearHistory();
                _toast.Show("已清空历史记录", ToastKind.Informational);
            }
        }
        finally
        {
            _isDialogOpen = false;
        }
    }

    private void CopyRemark(HistoryEntry entry)
    {
        ClipboardHelper.CopyText(entry.Remark);
        _toast.Show("已复制备注到剪贴板");
    }

    private void CopyAmount(HistoryEntry entry)
    {
        ClipboardHelper.CopyText(entry.RmbFormatted);
        _toast.Show("已复制金额到剪贴板");
    }

    private void DeleteEntry(HistoryEntry entry)
    {
        _store.DeleteHistoryEntry(entry.Id);
        _toast.Show("已删除该条历史记录", ToastKind.Informational);
    }

    private void SyncFromStore()
    {
        IReadOnlyList<HistoryEntry> allEntries = _store.HistoryEntries;
        int totalCount = allEntries.Count;

        CountBadge.Visibility = totalCount > 0 ? Visibility.Visible : Visibility.Collapsed;
        CountBadgeText.Text = $"{totalCount} 条";
        ClearAllButton.Visibility = totalCount > 0 ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.IsEnabled = totalCount > 0;

        string query = _searchQuery.Trim();
        List<HistoryEntry> filtered = string.IsNullOrEmpty(query)
            ? allEntries.ToList()
            : allEntries.Where(entry =>
                entry.Remark.Contains(query, StringComparison.OrdinalIgnoreCase)
                || entry.RmbFormatted.Contains(query, StringComparison.OrdinalIgnoreCase)
                || entry.TimestampText.Contains(query, StringComparison.OrdinalIgnoreCase))
              .ToList();

        HistoryListPanel.Children.Clear();

        if (totalCount == 0)
        {
            HistoryScrollViewer.Visibility = Visibility.Collapsed;
            EmptyStatePanel.Visibility = Visibility.Visible;
            EmptyStateIcon.Glyph = "\uE81C";
            EmptyStateTitle.Text = "暂无折算历史";
            EmptyStateDescription.Text = _store.AutoSaveHistory
                ? "在「纯币折算」或「进阶折算」点击复制后会自动保存。"
                : "当前已关闭自动保存历史，可在「设置」中重新开启。";
            return;
        }

        if (filtered.Count == 0)
        {
            HistoryScrollViewer.Visibility = Visibility.Collapsed;
            EmptyStatePanel.Visibility = Visibility.Visible;
            EmptyStateIcon.Glyph = "\uE721";
            EmptyStateTitle.Text = "未找到匹配记录";
            EmptyStateDescription.Text = $"没有包含“{query}”的折算历史。";
            return;
        }

        HistoryScrollViewer.Visibility = Visibility.Visible;
        EmptyStatePanel.Visibility = Visibility.Collapsed;

        Brush cardFill = ThemeHelper.GetThemeBrush(this, "CardBackgroundFillColorDefaultBrush");
        Brush cardStroke = ThemeHelper.GetThemeBrush(this, "CardStrokeColorDefaultBrush");
        Brush primaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorPrimaryBrush");
        Brush secondaryBrush = ThemeHelper.GetThemeBrush(this, "TextFillColorSecondaryBrush");
        Brush accentBrush = ThemeHelper.GetThemeBrush(this, "AccentTextFillColorPrimaryBrush");
        Brush dangerBrush = ThemeHelper.GetThemeBrush(this, "SystemFillColorCriticalBrush");

        foreach (HistoryEntry entry in filtered)
        {
            HistoryEntry captured = entry;

            var cardGrid = new Grid { ColumnSpacing = 12 };
            cardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Left clickable body
            var bodyStack = new StackPanel { Spacing = 6 };
            var topRow = new Grid { ColumnSpacing = 10 };
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var amountBlock = new TextBlock
            {
                Text = $"¥{captured.RmbFormatted}",
                FontSize = 18,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                Foreground = accentBrush
            };
            Typography.SetNumeralAlignment(amountBlock, FontNumeralAlignment.Tabular);
            topRow.Children.Add(amountBlock);

            var timeBlock = new TextBlock
            {
                Text = captured.TimestampText,
                FontSize = 12,
                Foreground = secondaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            };
            Typography.SetNumeralAlignment(timeBlock, FontNumeralAlignment.Tabular);
            Grid.SetColumn(timeBlock, 1);
            topRow.Children.Add(timeBlock);

            bodyStack.Children.Add(topRow);

            var remarkBlock = new TextBlock
            {
                Text = captured.Remark,
                FontSize = 13,
                Foreground = primaryBrush,
                TextWrapping = TextWrapping.Wrap,
                MaxLines = 3,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            bodyStack.Children.Add(remarkBlock);

            var mainButton = new Button
            {
                Content = bodyStack,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(4, 2, 4, 2)
            };
            mainButton.Click += (_, _) => CopyRemark(captured);
            ToolTipService.SetToolTip(mainButton, "点击复制完整备注");
            Grid.SetColumn(mainButton, 0);
            cardGrid.Children.Add(mainButton);

            // Right quick action buttons
            var actionsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                VerticalAlignment = VerticalAlignment.Center
            };

            var copyRemarkBtn = new Button
            {
                Content = new FontIcon { Glyph = "\uE8C8", FontSize = 14 },
                Padding = new Thickness(8),
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                BorderThickness = new Thickness(0)
            };
            ToolTipService.SetToolTip(copyRemarkBtn, "复制备注");
            AutomationProperties.SetName(copyRemarkBtn, "复制备注");
            copyRemarkBtn.Click += (_, _) => CopyRemark(captured);
            actionsPanel.Children.Add(copyRemarkBtn);

            var deleteBtn = new Button
            {
                Content = new FontIcon { Glyph = "\uE74D", FontSize = 14, Foreground = dangerBrush },
                Padding = new Thickness(8),
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                BorderThickness = new Thickness(0)
            };
            ToolTipService.SetToolTip(deleteBtn, "删除此条");
            AutomationProperties.SetName(deleteBtn, "删除此条");
            deleteBtn.Click += (_, _) => DeleteEntry(captured);
            actionsPanel.Children.Add(deleteBtn);

            Grid.SetColumn(actionsPanel, 1);
            cardGrid.Children.Add(actionsPanel);

            // Native Win11 right-click MenuFlyout
            var contextMenu = new MenuFlyout();
            var menuCopyRemark = new MenuFlyoutItem { Text = "复制备注", Icon = new FontIcon { Glyph = "\uE8C8" } };
            menuCopyRemark.Click += (_, _) => CopyRemark(captured);
            var menuCopyAmount = new MenuFlyoutItem { Text = "仅复制金额", Icon = new FontIcon { Glyph = "\uE8EF" } };
            menuCopyAmount.Click += (_, _) => CopyAmount(captured);
            var menuDelete = new MenuFlyoutItem { Text = "删除", Icon = new FontIcon { Glyph = "\uE74D" } };
            menuDelete.Click += (_, _) => DeleteEntry(captured);
            contextMenu.Items.Add(menuCopyRemark);
            contextMenu.Items.Add(menuCopyAmount);
            contextMenu.Items.Add(new MenuFlyoutSeparator());
            contextMenu.Items.Add(menuDelete);

            var cardBorder = new Border
            {
                Background = cardFill,
                BorderBrush = cardStroke,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(12, 10, 10, 10),
                Child = cardGrid,
                ContextFlyout = contextMenu
            };

            HistoryListPanel.Children.Add(cardBorder);
        }
    }
}
