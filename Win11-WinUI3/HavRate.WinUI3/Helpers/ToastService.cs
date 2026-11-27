using System;

namespace HavRate.WinUI3.Helpers;

public enum ToastKind
{
    Success,
    Informational
}

public sealed class ToastMessageEventArgs : EventArgs
{
    public string Message { get; }
    public ToastKind Kind { get; }

    public ToastMessageEventArgs(string message, ToastKind kind)
    {
        Message = message;
        Kind = kind;
    }
}

public sealed class ToastService
{
    public event EventHandler<ToastMessageEventArgs>? MessageRequested;

    public void Show(string message, ToastKind kind = ToastKind.Success)
    {
        if (string.IsNullOrWhiteSpace(message)) return;
        MessageRequested?.Invoke(this, new ToastMessageEventArgs(message, kind));
    }
}
