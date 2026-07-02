namespace EpsonDailyInkFlow;

internal static class Program
{
    private const int ExitOk = 0;
    private const int ExitDisabled = 0;
    private const int ExitConfigError = 2;
    private const int ExitPrinterMissing = 3;
    private const int ExitPrintError = 4;
    private const int ExitUnexpected = 99;

    private static int Main(string[] args)
    {
        LogService? log = null;
        try
        {
            var bootstrapLog = new LogService("logs");
            log = bootstrapLog;
            log.Info("Inicio de ejecución");

            var config = ConfigService.Load(log);
            if (!string.Equals(config.LogPath, "logs", StringComparison.Ordinal))
            {
                log = new LogService(config.LogPath);
                log.Info("Inicio de ejecución");
            }
            log.Info($"Impresora configurada: {config.PrinterName}, EnablePrint={config.EnablePrint}, Copies={config.GetSafeCopies()}");

            if (!config.EnablePrint)
            {
                log.Info("Impresión deshabilitada (EnablePrint=false). No se imprime.");
                log.Info("Fin de ejecución");
                return ExitDisabled;
            }

            if (!PrinterValidator.Exists(config.PrinterName))
            {
                log.Error($"No se encontró la impresora configurada: {config.PrinterName}");
                log.Info("Fin de ejecución");
                return ExitPrinterMissing;
            }

            log.Info("Impresora validada correctamente.");

            var printer = new DailyPatternPrinter(config, log);
            bool ok = printer.Print();
            if (!ok)
            {
                log.Info("Fin de ejecución");
                return ExitPrintError;
            }

            log.Info("Impresión enviada correctamente.");
            log.Info("Fin de ejecución");
            return ExitOk;
        }
        catch (Exception ex)
        {
            (log ?? new LogService("logs")).Error("Error inesperado durante la ejecución.", ex);
            (log ?? new LogService("logs")).Info("Fin de ejecución");
            return ExitUnexpected;
        }
    }
}
