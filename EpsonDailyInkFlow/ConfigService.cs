using System.Text.Json;

namespace EpsonDailyInkFlow;

internal static class ConfigService
{
    private const string FileName = "appsettings.json";

    public static AppConfig Load(LogService log)
    {
        var path = Path.Combine(AppContext.BaseDirectory, FileName);
        if (!File.Exists(path))
        {
            log.Error($"No se encontró el archivo de configuración: {path}");
            throw new FileNotFoundException("appsettings.json no encontrado", path);
        }

        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<AppConfig>(json);
        if (config is null)
        {
            log.Error("El archivo appsettings.json no contiene una configuración válida.");
            throw new InvalidOperationException("appsettings.json inválido");
        }

        if (string.IsNullOrWhiteSpace(config.PrinterName))
        {
            log.Error("PrinterName no está configurado en appsettings.json.");
            throw new InvalidOperationException("PrinterName vacío");
        }

        if (string.IsNullOrWhiteSpace(config.LogPath))
            config.LogPath = "logs";

        return config;
    }
}
