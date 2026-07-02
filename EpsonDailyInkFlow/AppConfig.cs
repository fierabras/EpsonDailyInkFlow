using System.Text.Json.Serialization;

namespace EpsonDailyInkFlow;

internal sealed class AppConfig
{
    [JsonPropertyName("PrinterName")]
    public string PrinterName { get; set; } = string.Empty;

    [JsonPropertyName("EnablePrint")]
    public bool EnablePrint { get; set; } = true;

    [JsonPropertyName("Copies")]
    public int Copies { get; set; } = 1;

    [JsonPropertyName("LogPath")]
    public string LogPath { get; set; } = "logs";

    public int GetSafeCopies() => Copies < 1 ? 1 : (Copies > 10 ? 10 : Copies);
}
