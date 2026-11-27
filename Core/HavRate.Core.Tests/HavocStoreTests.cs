using System;
using System.IO;
using HavRate.Core.Enums;
using HavRate.Core.Store;
using Xunit;

namespace HavRate.Core.Tests;

public sealed class HavocStoreTests
{
    [Fact]
    public void Store_AutoDetectUnit_SwitchesAndResetsCleanly()
    {
        var store = new HavocStore(new InMemorySettingsStorage());
        store.SetAutoDetectCoinUnit(true);

        store.UpdatePureCoinInput("53m");
        Assert.Equal("53", store.PureCoinText);
        Assert.Equal(CoinUnit.M, store.PureCoinUnit);

        store.UpdatePureCoinInput("");
        Assert.Equal(string.Empty, store.PureCoinText);
        Assert.Equal(CoinUnit.None, store.PureCoinUnit);
    }

    [Fact]
    public void Store_History_DeduplicatesAndRespectsLimit()
    {
        var store = new HavocStore(new InMemorySettingsStorage());
        store.SetHistoryLimit(20);

        store.RecordHistory("100.00", "53M | 1:53 | 100.00元", new DateTime(2026, 11, 27, 10, 0, 0));
        store.RecordHistory("200.00", "106M | 1:53 | 200.00元", new DateTime(2026, 11, 27, 10, 1, 0));
        store.RecordHistory("100.00", "53M | 1:53 | 100.00元", new DateTime(2026, 11, 27, 10, 2, 0));

        Assert.Equal(2, store.HistoryEntries.Count);
        Assert.Equal("53M | 1:53 | 100.00元", store.HistoryEntries[0].Remark);
        Assert.Equal("11-27 10:02", store.HistoryEntries[0].TimestampText);
    }

    [Fact]
    public void Store_ResetDefaultSettings_PreservesLabAndHistory()
    {
        var storage = new InMemorySettingsStorage();
        var store = new HavocStore(storage);

        store.SetShowGoldSkin(true);
        store.SetDefaultRate("55");
        store.SetAmountPrecision(AmountPrecision.Integer);
        store.RecordHistory("100.00", "53M | 1:53 | 100.00元");

        store.ResetDefaultSettings();

        Assert.True(store.ShowGoldSkin);
        Assert.Single(store.HistoryEntries);
        Assert.Equal(string.Empty, store.DefaultRateText);
        Assert.Equal(AmountPrecision.TwoDecimals, store.AmountPrecision);
    }

    [Fact]
    public void JsonFileSettingsStorage_PersistsAndReloadsAcrossInstances()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"havrate_test_{Guid.NewGuid():N}.json");
        try
        {
            var storage1 = new JsonFileSettingsStorage(tempFile);
            var store1 = new HavocStore(storage1);
            store1.SetDefaultRate("53.5");
            store1.SetThemeMode(ThemeMode.Dark);
            store1.SetRemarkSeparator(RemarkSeparator.Newline);
            store1.RecordHistory("100.00", "53M\n1:53\n100.00元");

            var storage2 = new JsonFileSettingsStorage(tempFile);
            var store2 = new HavocStore(storage2);
            Assert.Equal("53.5", store2.DefaultRateText);
            Assert.Equal(ThemeMode.Dark, store2.ThemeMode);
            Assert.Equal(RemarkSeparator.Newline, store2.RemarkSeparator);
            Assert.Single(store2.HistoryEntries);
            Assert.Equal("53M\n1:53\n100.00元", store2.HistoryEntries[0].Remark);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}
