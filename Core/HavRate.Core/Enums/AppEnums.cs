using System;
using System.Collections.Generic;
using HavRate.Core.Engine;

namespace HavRate.Core.Enums;

public enum AppDestination
{
    Pure,
    Advanced,
    History,
    Lab,
    Settings
}

public enum ThemeMode
{
    System,
    Light,
    Dark
}

public enum StartPageOption
{
    Pure,
    Advanced
}

public enum AmountPrecision
{
    TwoDecimals,
    OneDecimal,
    Integer
}

public enum AmountRounding
{
    HalfUp,
    Floor,
    Ceiling
}

public enum RemarkSeparator
{
    Pipe,
    Slash,
    Space,
    Newline
}

public enum CoinUnit
{
    None,
    K,
    M,
    B
}

public enum SkinCategory
{
    Red,
    SpecialGold,
    Gold,
    Knife
}

public static class EnumExtensions
{
    public static readonly IReadOnlyList<ThemeMode> AllThemeModes = new[]
    {
        ThemeMode.System, ThemeMode.Light, ThemeMode.Dark
    };

    public static readonly IReadOnlyList<StartPageOption> AllStartPageOptions = new[]
    {
        StartPageOption.Pure, StartPageOption.Advanced
    };

    public static readonly IReadOnlyList<AmountPrecision> AllAmountPrecisions = new[]
    {
        AmountPrecision.TwoDecimals, AmountPrecision.OneDecimal, AmountPrecision.Integer
    };

    public static readonly IReadOnlyList<AmountRounding> AllAmountRoundings = new[]
    {
        AmountRounding.HalfUp, AmountRounding.Floor, AmountRounding.Ceiling
    };

    public static readonly IReadOnlyList<RemarkSeparator> AllRemarkSeparators = new[]
    {
        RemarkSeparator.Pipe, RemarkSeparator.Slash, RemarkSeparator.Space, RemarkSeparator.Newline
    };

    public static readonly IReadOnlyList<CoinUnit> AllCoinUnits = new[]
    {
        CoinUnit.None, CoinUnit.K, CoinUnit.M, CoinUnit.B
    };

    public static string ToStorageValue(this ThemeMode mode) => mode switch
    {
        ThemeMode.System => "SYSTEM",
        ThemeMode.Light => "LIGHT",
        ThemeMode.Dark => "DARK",
        _ => "SYSTEM"
    };

    public static ThemeMode ParseThemeMode(string? raw, ThemeMode fallback = ThemeMode.System) => raw switch
    {
        "SYSTEM" => ThemeMode.System,
        "LIGHT" => ThemeMode.Light,
        "DARK" => ThemeMode.Dark,
        _ => fallback
    };

    public static string GetLabel(this ThemeMode mode) => mode switch
    {
        ThemeMode.System => "跟随系统",
        ThemeMode.Light => "浅色",
        ThemeMode.Dark => "深色",
        _ => "跟随系统"
    };

    public static string ToStorageValue(this StartPageOption option) => option switch
    {
        StartPageOption.Pure => "PURE",
        StartPageOption.Advanced => "ADVANCED",
        _ => "PURE"
    };

    public static StartPageOption ParseStartPageOption(string? raw, StartPageOption fallback = StartPageOption.Pure) => raw switch
    {
        "PURE" => StartPageOption.Pure,
        "ADVANCED" => StartPageOption.Advanced,
        _ => fallback
    };

    public static string GetLabel(this StartPageOption option) => option switch
    {
        StartPageOption.Pure => "纯币折算",
        StartPageOption.Advanced => "进阶折算",
        _ => "纯币折算"
    };

    public static AppDestination ToDestination(this StartPageOption option) => option switch
    {
        StartPageOption.Advanced => AppDestination.Advanced,
        _ => AppDestination.Pure
    };

    public static string ToStorageValue(this AmountPrecision precision) => precision switch
    {
        AmountPrecision.TwoDecimals => "TWO_DECIMALS",
        AmountPrecision.OneDecimal => "ONE_DECIMAL",
        AmountPrecision.Integer => "INTEGER",
        _ => "TWO_DECIMALS"
    };

    public static AmountPrecision ParseAmountPrecision(string? raw, AmountPrecision fallback = AmountPrecision.TwoDecimals) => raw switch
    {
        "TWO_DECIMALS" => AmountPrecision.TwoDecimals,
        "ONE_DECIMAL" => AmountPrecision.OneDecimal,
        "INTEGER" => AmountPrecision.Integer,
        _ => fallback
    };

    public static string GetLabel(this AmountPrecision precision) => precision switch
    {
        AmountPrecision.TwoDecimals => "2位小数",
        AmountPrecision.OneDecimal => "1位小数",
        AmountPrecision.Integer => "取整",
        _ => "2位小数"
    };

    public static int GetScale(this AmountPrecision precision) => precision switch
    {
        AmountPrecision.TwoDecimals => 2,
        AmountPrecision.OneDecimal => 1,
        AmountPrecision.Integer => 0,
        _ => 2
    };

    public static string ToStorageValue(this AmountRounding rounding) => rounding switch
    {
        AmountRounding.HalfUp => "HALF_UP",
        AmountRounding.Floor => "FLOOR",
        AmountRounding.Ceiling => "CEILING",
        _ => "HALF_UP"
    };

    public static AmountRounding ParseAmountRounding(string? raw, AmountRounding fallback = AmountRounding.HalfUp) => raw switch
    {
        "HALF_UP" => AmountRounding.HalfUp,
        "FLOOR" => AmountRounding.Floor,
        "CEILING" => AmountRounding.Ceiling,
        _ => fallback
    };

    public static string GetLabel(this AmountRounding rounding) => rounding switch
    {
        AmountRounding.HalfUp => "四舍五入",
        AmountRounding.Floor => "向下取整",
        AmountRounding.Ceiling => "向上取整",
        _ => "四舍五入"
    };

    public static string ToStorageValue(this RemarkSeparator separator) => separator switch
    {
        RemarkSeparator.Pipe => "PIPE",
        RemarkSeparator.Slash => "SLASH",
        RemarkSeparator.Space => "SPACE",
        RemarkSeparator.Newline => "NEWLINE",
        _ => "PIPE"
    };

    public static RemarkSeparator ParseRemarkSeparator(string? raw, RemarkSeparator fallback = RemarkSeparator.Pipe) => raw switch
    {
        "PIPE" => RemarkSeparator.Pipe,
        "SLASH" => RemarkSeparator.Slash,
        "SPACE" => RemarkSeparator.Space,
        "NEWLINE" => RemarkSeparator.Newline,
        _ => fallback
    };

    public static string GetLabel(this RemarkSeparator separator) => separator switch
    {
        RemarkSeparator.Pipe => "竖线 |",
        RemarkSeparator.Slash => "斜杠 /",
        RemarkSeparator.Space => "空格",
        RemarkSeparator.Newline => "换行",
        _ => "竖线 |"
    };

    public static string GetSeparatorText(this RemarkSeparator separator) => separator switch
    {
        RemarkSeparator.Pipe => " | ",
        RemarkSeparator.Slash => " / ",
        RemarkSeparator.Space => " ",
        RemarkSeparator.Newline => "\n",
        _ => " | "
    };

    public static string ToStorageValue(this CoinUnit unit) => unit switch
    {
        CoinUnit.None => "NONE",
        CoinUnit.K => "K",
        CoinUnit.M => "M",
        CoinUnit.B => "B",
        _ => "M"
    };

    public static CoinUnit ParseCoinUnit(string? raw, CoinUnit fallback = CoinUnit.M) => raw switch
    {
        "NONE" => CoinUnit.None,
        "K" => CoinUnit.K,
        "M" => CoinUnit.M,
        "B" => CoinUnit.B,
        _ => fallback
    };

    public static string GetButtonLabel(this CoinUnit unit) => unit switch
    {
        CoinUnit.None => "无",
        CoinUnit.K => "K(千)",
        CoinUnit.M => "M(百万)",
        CoinUnit.B => "B(十亿)",
        _ => "M(百万)"
    };

    public static string GetSuffix(this CoinUnit unit) => unit switch
    {
        CoinUnit.None => "",
        CoinUnit.K => "K",
        CoinUnit.M => "M",
        CoinUnit.B => "B",
        _ => ""
    };

    public static string GetPlaceholder(this CoinUnit unit) => unit switch
    {
        CoinUnit.None => "例如 530000",
        CoinUnit.K => "例如 530",
        CoinUnit.M => "例如 53",
        CoinUnit.B => "例如 1.2",
        _ => "例如 53"
    };

    public static ExactDecimal GetToWanMultiplier(this CoinUnit unit) => unit switch
    {
        CoinUnit.None => new ExactDecimal(1, 4),        // 0.0001
        CoinUnit.K => new ExactDecimal(1, 1),           // 0.1
        CoinUnit.M => new ExactDecimal(100, 0),         // 100
        CoinUnit.B => new ExactDecimal(100_000, 0),     // 100000
        _ => new ExactDecimal(100, 0)
    };

    public static string GetSelectTitle(this SkinCategory category) => category switch
    {
        SkinCategory.Red => "选择红皮",
        SkinCategory.SpecialGold => "选择特殊金皮",
        SkinCategory.Gold => "选择金皮",
        SkinCategory.Knife => "选择刀皮",
        _ => "选择皮肤"
    };

    public static string GetLabel(this SkinCategory category) => category switch
    {
        SkinCategory.Red => "红皮",
        SkinCategory.SpecialGold => "特殊金皮",
        SkinCategory.Gold => "金皮",
        SkinCategory.Knife => "刀皮",
        _ => "皮肤"
    };

    public static string GetEmptyEntryTitle(this SkinCategory category) => category switch
    {
        SkinCategory.Red => "选择拥有的红皮",
        SkinCategory.SpecialGold => "选择拥有的特殊金皮",
        SkinCategory.Gold => "选择拥有的金皮",
        SkinCategory.Knife => "选择拥有的刀皮",
        _ => "选择皮肤"
    };
}
