using System;

namespace HavRate.Core.Models;

public sealed class HistoryEntry : IEquatable<HistoryEntry>
{
    public long Id { get; }
    public string TimestampText { get; }
    public string RmbFormatted { get; }
    public string Remark { get; }

    public HistoryEntry(long id, string timestampText, string rmbFormatted, string remark)
    {
        Id = id;
        TimestampText = timestampText ?? string.Empty;
        RmbFormatted = rmbFormatted ?? string.Empty;
        Remark = remark ?? string.Empty;
    }

    public bool Equals(HistoryEntry? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id
            && string.Equals(TimestampText, other.TimestampText, StringComparison.Ordinal)
            && string.Equals(RmbFormatted, other.RmbFormatted, StringComparison.Ordinal)
            && string.Equals(Remark, other.Remark, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as HistoryEntry);

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = Id.GetHashCode();
            hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(TimestampText);
            hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(RmbFormatted);
            hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(Remark);
            return hash;
        }
    }
}

public enum CalcStatus
{
    Incomplete,
    Error,
    Valid
}

public sealed class CalcState : IEquatable<CalcState>
{
    public CalcStatus Status { get; }
    public string? ErrorMessage { get; }
    public string? RmbFormatted { get; }
    public string? Remark { get; }
    public string? BreakdownText { get; }

    public bool IsValid => Status == CalcStatus.Valid;
    public bool IsError => Status == CalcStatus.Error;
    public bool IsIncomplete => Status == CalcStatus.Incomplete;

    private CalcState(
        CalcStatus status,
        string? errorMessage,
        string? rmbFormatted,
        string? remark,
        string? breakdownText)
    {
        Status = status;
        ErrorMessage = errorMessage;
        RmbFormatted = rmbFormatted;
        Remark = remark;
        BreakdownText = breakdownText;
    }

    public static CalcState Incomplete() =>
        new CalcState(CalcStatus.Incomplete, null, null, null, null);

    public static CalcState Error(string message) =>
        new CalcState(CalcStatus.Error, message, null, null, null);

    public static CalcState Valid(string rmbFormatted, string remark, string? breakdownText = null) =>
        new CalcState(CalcStatus.Valid, null, rmbFormatted, remark, breakdownText);

    public bool Equals(CalcState? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Status == other.Status
            && string.Equals(ErrorMessage, other.ErrorMessage, StringComparison.Ordinal)
            && string.Equals(RmbFormatted, other.RmbFormatted, StringComparison.Ordinal)
            && string.Equals(Remark, other.Remark, StringComparison.Ordinal)
            && string.Equals(BreakdownText, other.BreakdownText, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as CalcState);

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = (int)Status;
            hash = (hash * 397) ^ (ErrorMessage != null ? StringComparer.Ordinal.GetHashCode(ErrorMessage) : 0);
            hash = (hash * 397) ^ (RmbFormatted != null ? StringComparer.Ordinal.GetHashCode(RmbFormatted) : 0);
            hash = (hash * 397) ^ (Remark != null ? StringComparer.Ordinal.GetHashCode(Remark) : 0);
            hash = (hash * 397) ^ (BreakdownText != null ? StringComparer.Ordinal.GetHashCode(BreakdownText) : 0);
            return hash;
        }
    }
}
