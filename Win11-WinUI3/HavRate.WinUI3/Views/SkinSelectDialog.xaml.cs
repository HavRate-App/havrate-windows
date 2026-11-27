using System;
using System.Collections.Generic;
using System.Linq;
using HavRate.Core.Enums;
using HavRate.Core.Models;
using HavRate.Core.Store;
using HavRate.WinUI3.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace HavRate.WinUI3.Views;

public sealed partial class SkinSelectDialog : ContentDialog
{
    private readonly HavocStore _store;
    private readonly SkinCategory _category;
    private string _searchQuery = string.Empty;
    private bool _isSyncing;

    public SkinSelectDialog(HavocStore store, SkinCategory category)
    {
        _store = store;
        _category = category;
        InitializeComponent();
        RefreshAll();
    }

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        _searchQuery = sender.Text ?? string.Empty;
        RefreshAll();
    }

    private void OwnedToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetHasSkin(OwnedToggle.IsOn, _category);
        RefreshAll();
    }

    private void OnClearClicked(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        // Keep dialog open after clearing selections so user can continue picking if desired.
        args.Cancel = true;
        _store.ClearSkins(_category);
        RefreshAll();
    }

    private void RefreshAll()
    {
        _isSyncing = true;
        try
        {
            bool hasSkin = _store.HasSkin(_category);
            IReadOnlyList<string> selectedNames = _store.SelectedSkins(_category);
            var selectedSet = new HashSet<string>(selectedNames, StringComparer.Ordinal);
            string label = _category.GetLabel();

            Title = selectedNames.Count == 0
                ? _category.GetSelectTitle()
                : $"{_category.GetSelectTitle()}（{selectedNames.Count}）";

            IsSecondaryButtonEnabled = selectedNames.Count > 0;

            bool isSearching = !string.IsNullOrWhiteSpace(_searchQuery);
            OwnershipBanner.Visibility = isSearching ? Visibility.Collapsed : Visibility.Visible;

            OwnedToggleLabel.Text = $"拥有{label}";
            OwnedToggle.IsOn = hasSkin;
            OwnershipHintText.Text = hasSkin
                ? (selectedNames.Count == 0
                    ? $"未勾选具体款式时，备注将显示为「{label}:有」。"
                    : $"已选：{string.Join("、", selectedNames)}")
                : "关闭状态备注将记为无；直接勾选下方皮肤也会自动开启。";

            IReadOnlyList<SkinCatalogItem> catalog = SkinCatalog.GetCatalog(_category);
            string query = _searchQuery.Trim();
            List<SkinCatalogItem> filtered = string.IsNullOrEmpty(query)
                ? catalog.ToList()
                : catalog.Where(item =>
                    item.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || item.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (item.Group != null && item.Group.Contains(query, StringComparison.OrdinalIgnoreCase)))
                  .ToList();

            SkinListPanel.Children.Clear();
            if (filtered.Count == 0)
            {
                EmptySearchPanel.Visibility = Visibility.Visible;
                EmptySearchText.Text = $"没有与“{query}”匹配的皮肤";
                return;
            }

            EmptySearchPanel.Visibility = Visibility.Collapsed;

            Brush cardFill = ThemeHelper.GetThemeBrush(this, "CardBackgroundFillColorDefaultBrush");
            Brush cardStroke = ThemeHelper.GetThemeBrush(this, "CardStrokeColorDefaultBrush");
            Brush selectedFill = ThemeHelper.GetThemeBrush(this, "HavocBadgeSurfaceBrush");
            Brush primaryText = ThemeHelper.GetThemeBrush(this, "TextFillColorPrimaryBrush");
            Brush secondaryText = ThemeHelper.GetThemeBrush(this, "TextFillColorSecondaryBrush");
            Brush accentBrush = ThemeHelper.GetThemeBrush(this, "AccentTextFillColorPrimaryBrush");

            foreach (SkinCatalogItem item in filtered)
            {
                bool isSelected = hasSkin && selectedSet.Contains(item.Name);
                string skinName = item.Name;

                var rowGrid = new Grid { ColumnSpacing = 12 };
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var checkIcon = new FontIcon
                {
                    Glyph = isSelected ? "\uE73A" : "\uE739", // CheckboxComposite / Checkbox
                    FontSize = 18,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = isSelected ? accentBrush : secondaryText
                };
                Grid.SetColumn(checkIcon, 0);
                rowGrid.Children.Add(checkIcon);

                var textStack = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
                textStack.Children.Add(new TextBlock
                {
                    Text = item.Name,
                    FontSize = 14,
                    FontWeight = isSelected ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal,
                    Foreground = primaryText
                });
                textStack.Children.Add(new TextBlock
                {
                    Text = item.Subtitle,
                    FontSize = 12,
                    Foreground = secondaryText
                });
                Grid.SetColumn(textStack, 1);
                rowGrid.Children.Add(textStack);

                var button = new Button
                {
                    Content = rowGrid,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Padding = new Thickness(12, 9, 12, 9),
                    CornerRadius = new CornerRadius(4),
                    Background = isSelected ? selectedFill : cardFill,
                    BorderBrush = isSelected ? accentBrush : cardStroke,
                    BorderThickness = new Thickness(1)
                };
                button.Click += (_, _) =>
                {
                    _store.ToggleSkin(skinName, _category);
                    RefreshAll();
                };

                SkinListPanel.Children.Add(button);
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
