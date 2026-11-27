using System;
using HavRate.Core.Store;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HavRate.WinUI3.Views;

public sealed partial class LabPage : Page
{
    private readonly HavocStore _store = App.Store;
    private bool _isSyncing;

    public LabPage()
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

    private void LabScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        double available = Math.Max(0, Math.Floor(e.NewSize.Width) - ViewportGrid.Padding.Left - ViewportGrid.Padding.Right);
        if (available > 0)
        {
            ContentStack.Width = Math.Min(available, 860);
        }
    }

    private void AutoDetectToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetAutoDetectCoinUnit(AutoDetectToggle.IsOn);
    }

    private void SpecialGoldToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetShowSpecialGoldSkin(SpecialGoldToggle.IsOn);
    }

    private void GoldToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_isSyncing) return;
        _store.SetShowGoldSkin(GoldToggle.IsOn);
    }

    private void SyncFromStore()
    {
        _isSyncing = true;
        try
        {
            AutoDetectToggle.IsOn = _store.AutoDetectCoinUnit;
            SpecialGoldToggle.IsOn = _store.ShowSpecialGoldSkin;
            GoldToggle.IsOn = _store.ShowGoldSkin;
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
