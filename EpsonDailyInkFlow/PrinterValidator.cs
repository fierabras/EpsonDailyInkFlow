using System.Drawing.Printing;

namespace EpsonDailyInkFlow;

internal static class PrinterValidator
{
    public static bool Exists(string printerName)
    {
        if (string.IsNullOrWhiteSpace(printerName))
            return false;

        foreach (string name in PrinterSettings.InstalledPrinters)
        {
            if (string.Equals(name, printerName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
