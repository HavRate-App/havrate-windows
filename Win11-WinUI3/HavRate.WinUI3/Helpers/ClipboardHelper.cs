using Windows.ApplicationModel.DataTransfer;

namespace HavRate.WinUI3.Helpers;

public static class ClipboardHelper
{
    public static void CopyText(string text)
    {
        var package = new DataPackage
        {
            RequestedOperation = DataPackageOperation.Copy
        };
        package.SetText(text ?? string.Empty);
        Clipboard.SetContent(package);
        try
        {
            Clipboard.Flush();
        }
        catch
        {
            // Flush can occasionally fail if clipboard is locked by another app; SetContent already succeeded.
        }
    }
}
