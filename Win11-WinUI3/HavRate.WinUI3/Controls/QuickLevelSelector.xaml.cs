using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace HavRate.WinUI3.Controls;

public sealed partial class QuickLevelSelector : UserControl
{
    private IReadOnlyList<int> _primaryOptions = Array.Empty<int>();
    private IReadOnlyList<int> _secondaryOptions = Array.Empty<int>();
    private string _secondaryLabel = string.Empty;
    private string _unitSuffix = string.Empty;
    private int _selectedValue;
    private bool _isSyncing;

    private readonly List<(int Value, ToggleButton Button)> _primaryButtons = new();
    private readonly List<(int Value, ToggleMenuFlyoutItem Item)> _secondaryItems = new();

    public event EventHandler<int>? SelectionChanged;

    public QuickLevelSelector()
    {
        InitializeComponent();
    }

    public void Configure(
        string title,
        string? subtitle,
        IReadOnlyList<int> primaryOptions,
        IReadOnlyList<int> secondaryOptions,
        string secondaryLabel,
        string unitSuffix,
        int selectedValue)
    {
        TitleText.Text = title;
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            SubtitleText.Text = subtitle;
            SubtitleText.Visibility = Visibility.Visible;
        }
        else
        {
            SubtitleText.Visibility = Visibility.Collapsed;
        }

        _primaryOptions = primaryOptions;
        _secondaryOptions = secondaryOptions;
        _secondaryLabel = secondaryLabel;
        _unitSuffix = unitSuffix;
        _selectedValue = selectedValue;

        RebuildControls();
        SyncSelectionVisuals();
    }

    public void SetSelectedValue(int value)
    {
        _selectedValue = value;
        SyncSelectionVisuals();
    }

    private void RebuildControls()
    {
        PrimaryButtonsGrid.Children.Clear();
        PrimaryButtonsGrid.ColumnDefinitions.Clear();
        _primaryButtons.Clear();

        Style? toggleStyle = Application.Current.Resources.TryGetValue("SegmentedToggleStyle", out object? styleObj)
            ? styleObj as Style
            : null;

        for (int i = 0; i < _primaryOptions.Count; i++)
        {
            PrimaryButtonsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            int option = _primaryOptions[i];
            var btn = new ToggleButton
            {
                Content = $"{option}{_unitSuffix}",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                MinHeight = 34
            };
            if (toggleStyle != null)
            {
                btn.Style = toggleStyle;
            }
            btn.Click += (_, _) =>
            {
                if (_isSyncing) return;
                _selectedValue = option;
                SyncSelectionVisuals();
                SelectionChanged?.Invoke(this, option);
            };
            Grid.SetColumn(btn, i);
            PrimaryButtonsGrid.Children.Add(btn);
            _primaryButtons.Add((option, btn));
        }

        var flyout = new MenuFlyout();
        _secondaryItems.Clear();
        foreach (int option in _secondaryOptions)
        {
            int captured = option;
            var item = new ToggleMenuFlyoutItem
            {
                Text = $"{captured}{_unitSuffix}"
            };
            item.Click += (_, _) =>
            {
                if (_isSyncing) return;
                _selectedValue = captured;
                SyncSelectionVisuals();
                SelectionChanged?.Invoke(this, captured);
            };
            flyout.Items.Add(item);
            _secondaryItems.Add((captured, item));
        }
        SecondaryDropDown.Flyout = flyout;
        SecondaryDropDown.Visibility = _secondaryOptions.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SyncSelectionVisuals()
    {
        _isSyncing = true;
        try
        {
            SelectedValueText.Text = $"{_selectedValue}{_unitSuffix}";

            foreach (var (value, button) in _primaryButtons)
            {
                button.IsChecked = value == _selectedValue;
            }

            bool secondarySelected = _secondaryOptions.Contains(_selectedValue);
            SecondaryButtonText.Text = secondarySelected ? $"{_selectedValue}{_unitSuffix}" : _secondaryLabel;

            foreach (var (value, item) in _secondaryItems)
            {
                item.IsChecked = value == _selectedValue;
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
