using System;
using System.IO;
using System.Text.Json;
using HavRate.Core.Engine;
using HavRate.Core.Enums;
using HavRate.Core.Models;
using Xunit;

namespace HavRate.Core.Tests;

public sealed class HavocCalculatorTests
{
    [Fact]
    public void SharedSpecVectors_AllPass()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "calc_test_vectors.json");
        Assert.True(File.Exists(path), $"Test vectors file not found at {path}");

        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
        JsonElement vectors = doc.RootElement.GetProperty("vectors");

        foreach (JsonElement vec in vectors.EnumerateArray())
        {
            string name = vec.GetProperty("name").GetString() ?? "(unnamed)";
            string coinText = vec.GetProperty("coinText").GetString() ?? string.Empty;
            CoinUnit coinUnit = EnumExtensions.ParseCoinUnit(vec.GetProperty("coinUnit").GetString());
            string rateText = vec.GetProperty("rateText").GetString() ?? string.Empty;
            AmountPrecision precision = EnumExtensions.ParseAmountPrecision(vec.GetProperty("precision").GetString());
            AmountRounding rounding = EnumExtensions.ParseAmountRounding(vec.GetProperty("rounding").GetString());
            RemarkSeparator separator = EnumExtensions.ParseRemarkSeparator(vec.GetProperty("separator").GetString());
            string extraRmbStr = vec.GetProperty("extraRmb").GetString() ?? "0";
            ExactDecimal extraRmb = HavocCalculator.ParseDecimal(extraRmbStr) ?? ExactDecimal.Zero;
            string? attrs = vec.TryGetProperty("attributesSummary", out JsonElement attrEl) && attrEl.ValueKind == JsonValueKind.String
                ? attrEl.GetString()
                : null;

            CalcState result = HavocCalculator.CalculateResult(
                coinText: coinText,
                coinUnit: coinUnit,
                rateText: rateText,
                attributesSummary: attrs,
                extraRmb: extraRmb,
                precision: precision,
                rounding: rounding,
                remarkSeparator: separator);

            string expectedStatus = vec.GetProperty("expectedStatus").GetString()!;
            switch (expectedStatus)
            {
                case "valid":
                    Assert.True(result.IsValid, $"Vector '{name}' expected valid, got {result.Status} ({result.ErrorMessage})");
                    Assert.Equal(vec.GetProperty("expectedRmb").GetString(), result.RmbFormatted);
                    Assert.Equal(vec.GetProperty("expectedRemark").GetString(), result.Remark);
                    string? expectedBreakdown = vec.GetProperty("expectedBreakdown").ValueKind == JsonValueKind.String
                        ? vec.GetProperty("expectedBreakdown").GetString()
                        : null;
                    Assert.Equal(expectedBreakdown, result.BreakdownText);
                    break;

                case "incomplete":
                    Assert.True(result.IsIncomplete, $"Vector '{name}' expected incomplete");
                    break;

                case "error":
                    Assert.True(result.IsError, $"Vector '{name}' expected error");
                    Assert.Equal(vec.GetProperty("expectedError").GetString(), result.ErrorMessage);
                    break;

                default:
                    Assert.Fail($"Unknown expectedStatus '{expectedStatus}' in vector '{name}'");
                    break;
            }
        }
    }

    [Fact]
    public void ParseCoinInput_DetectsUnitsAndSanitizes()
    {
        CoinParseResult res = HavocCalculator.ParseCoinInput("53.2m");
        Assert.Equal("53.2", res.NumericOnly);
        Assert.Equal(CoinUnit.M, res.DetectedUnit);

        CoinParseResult resK = HavocCalculator.ParseCoinInput("120K");
        Assert.Equal("120", resK.NumericOnly);
        Assert.Equal(CoinUnit.K, resK.DetectedUnit);

        CoinParseResult resB = HavocCalculator.ParseCoinInput("1.5.8B");
        Assert.Equal("1.58", resB.NumericOnly);
        Assert.Equal(CoinUnit.B, resB.DetectedUnit);
    }

    [Fact]
    public void FormatAttributesSummary_MatchesCrossPlatformFormat()
    {
        string summary = HavocCalculator.FormatAttributesSummary(
            hasRedSkin: true,
            selectedRedSkins: new[] { "蚀金玫瑰", "水墨云图" },
            showSpecialGoldSkin: true,
            hasSpecialGoldSkin: true,
            selectedSpecialGoldSkins: new[] { "飞虎" },
            showGoldSkin: false,
            hasGoldSkin: true,
            selectedGoldSkins: new[] { "壮志凌云" },
            hasKnifeSkin: true,
            selectedKnifeSkins: Array.Empty<string>(),
            safeSlots: 9,
            hasNineSlotTrialCard: true,
            nineSlotTrialCardCountText: "3",
            staminaLevel: 6,
            weightLevel: 7,
            divingCenterLevel: 2,
            decontaminationLevel: null,
            hasABigAmmo: true,
            aBigAmmoCountText: "20",
            aBigAmmoUnitPriceText: "0.5",
            hasTier6Armor: true,
            tier6ArmorCountText: "",
            tier6ArmorUnitPriceText: "2",
            hasRedAmmo: false,
            redAmmoCountText: "",
            redAmmoUnitPriceText: "",
            includeSpecialItemPriceInRemark: true);

        Assert.Equal(
            "红皮:蚀金玫瑰/水墨云图 特殊金皮:飞虎 刀皮:有 保险:9格 9格体验卡:3张 体力:6级 负重:7级 潜水中心:2级 A大子弹:20发(0.5元/发) 六套:有(2元/套)",
            summary);
    }

    [Fact]
    public void SkinCatalog_ToggleSelection_PreservesCatalogOrder()
    {
        var first = SkinCatalog.ToggleSelection(Array.Empty<string>(), "凌霄戍卫", SkinCatalog.RedSkins);
        var second = SkinCatalog.ToggleSelection(first, "蚀金玫瑰", SkinCatalog.RedSkins);
        Assert.Equal(new[] { "蚀金玫瑰", "凌霄戍卫" }, second);

        var removed = SkinCatalog.ToggleSelection(second, "蚀金玫瑰", SkinCatalog.RedSkins);
        Assert.Equal(new[] { "凌霄戍卫" }, removed);
    }
}
