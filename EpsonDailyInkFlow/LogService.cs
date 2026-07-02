namespace EpsonDailyInkFlow;

internal sealed class LogService
{
    private readonly string _logPath;
    private readonly object _lock = new();

    public LogService(string logPath)
    {
        _logPath = logPath;
        try
        {
            Directory.CreateDirectory(_logPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"No se pudo crear la carpeta de logs '{logPath}': {ex.Message}");
        }
    }

    public void Info(string message) => Write(string.Empty, message);

    public void Error(string message) => Write("ERROR: ", message);

    public void Error(string message, Exception ex)
        => Write("ERROR: ", $"{message}{Environment.NewLine}{ex}");

    private void Write(string prefix, string message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {prefix}{message}";
        var file = Path.Combine(_logPath, $"{DateTime.Now:yyyy-MM-dd}.log");
        lock (_lock)
        {
            try
            {
                File.AppendAllText(file, line + Environment.NewLine);
            }
            catch
            {
                // Si el log falla, al menos lo enviamos a la consola para no romper el flujo.
                Console.Error.WriteLine(line);
            }
        }
        Console.WriteLine(line);
    }
}
