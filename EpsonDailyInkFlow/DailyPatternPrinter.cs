using System.Drawing;
using System.Drawing.Printing;

namespace EpsonDailyInkFlow;

internal sealed class DailyPatternPrinter
{
    private readonly AppConfig _config;
    private readonly LogService _log;

    public DailyPatternPrinter(AppConfig config, LogService log)
    {
        _config = config;
        _log = log;
    }

    public bool Print()
    {
        try
        {
            using var doc = new PrintDocument
            {
                PrinterSettings = { PrinterName = _config.PrinterName, Copies = (short)_config.GetSafeCopies() },
                DocumentName = "EpsonDailyInkFlow-Patron"
            };
            doc.PrintController = new StandardPrintController();
            doc.PrintPage += OnPrintPage;
            doc.Print();
            return true;
        }
        catch (Exception ex)
        {
            _log.Error("No se pudo enviar la impresión.", ex);
            return false;
        }
    }

    private void OnPrintPage(object sender, PrintPageEventArgs e)
    {
        var g = e.Graphics ?? throw new InvalidOperationException("PrintPageEventArgs.Graphics es null.");
        g.PageUnit = GraphicsUnit.Millimeter;

        var margin = 15f;
        var y = margin;

        using var titleFont = new Font("Arial", 7f, FontStyle.Bold);
        using var textFont = new Font("Arial", 7f, FontStyle.Regular);

        g.DrawString("EpsonDailyInkFlow - Patrón diario de flujo de tinta", titleFont, Brushes.Black, margin, y);
        y += 6f;
        g.DrawString($"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", textFont, Brushes.Black, margin, y);
        y += 6f;
        g.DrawString($"Impresora: {_config.PrinterName}", textFont, Brushes.Black, margin, y);
        y += 8f;

        var blockWidth = 40f;
        var blockHeight = 10f;
        var gap = 5f;
        var labelOffset = blockHeight + 3f;

        DrawColorBlock(g, Brushes.Cyan,    margin, y, blockWidth, blockHeight, "Cyan");
        DrawColorBlock(g, Brushes.Magenta, margin + blockWidth + gap,          y, blockWidth, blockHeight, "Magenta");
        DrawColorBlock(g, Brushes.Yellow,  margin + 2 * (blockWidth + gap),    y, blockWidth, blockHeight, "Yellow");
        DrawColorBlock(g, Brushes.Black,   margin + 3 * (blockWidth + gap),    y, blockWidth, blockHeight, "Black");

        y += labelOffset + 6f;

        var barX = margin;
        var barWidth = blockWidth * 4 + gap * 3;
        var barHeight = 4f;
        g.FillRectangle(Brushes.Cyan,    barX, y, barWidth / 4, barHeight); barX += barWidth / 4;
        g.FillRectangle(Brushes.Magenta, barX, y, barWidth / 4, barHeight); barX += barWidth / 4;
        g.FillRectangle(Brushes.Yellow,  barX, y, barWidth / 4, barHeight); barX += barWidth / 4;
        g.FillRectangle(Brushes.Black,   barX, y, barWidth / 4, barHeight);

        y += barHeight + 6f;

        g.DrawString("Prueba visual de líneas finas", titleFont, Brushes.Black, margin, y);
        y += 6f;

        var colors = new[]
        {
            (Color: Color.Cyan,    Label: "Cyan"),
            (Color: Color.Magenta, Label: "Magenta"),
            (Color: Color.Yellow,  Label: "Yellow"),
            (Color: Color.Black,   Label: "Black")
        };

        var hBlockWidth = 60f;
        var vBlockWidth = 30f;
        var gridWidth = 20f;
        var lineBlockHeight = 8f;
        var gap2 = 5f;

        foreach (var c in colors)
        {
            g.DrawString(c.Label, textFont, Brushes.Black, margin, y);

            var lineX = margin + 18f;
            using var pen = new Pen(c.Color, 0.25f);

            DrawHorizontalLines(g, pen, lineX, y, hBlockWidth, lineBlockHeight, 10, 0.8f);
            DrawVerticalLines(g, pen, lineX + hBlockWidth + gap2, y, vBlockWidth, lineBlockHeight, 10, 0.8f);
            DrawGrid(g, pen, lineX + hBlockWidth + gap2 + vBlockWidth + gap2, y, gridWidth, lineBlockHeight, 5, 5);

            y += lineBlockHeight + 4f;
        }

        e.HasMorePages = false;
    }

    private static void DrawHorizontalLines(Graphics g, Pen pen, float x, float y, float width, float height, int count, float spacing)
    {
        var step = count > 1 ? Math.Min(spacing, height / (count - 1)) : 0f;
        for (int i = 0; i < count; i++)
        {
            var ly = y + i * step;
            g.DrawLine(pen, x, ly, x + width, ly);
        }
    }

    private static void DrawVerticalLines(Graphics g, Pen pen, float x, float y, float width, float height, int count, float spacing)
    {
        var step = count > 1 ? Math.Min(spacing, width / (count - 1)) : 0f;
        for (int i = 0; i < count; i++)
        {
            var lx = x + i * step;
            g.DrawLine(pen, lx, y, lx, y + height);
        }
    }

    private static void DrawGrid(Graphics g, Pen pen, float x, float y, float width, float height, int hCount, int vCount)
    {
        DrawHorizontalLines(g, pen, x, y, width, height, hCount, height / Math.Max(1, hCount - 1));
        DrawVerticalLines(g, pen, x, y, width, height, vCount, width / Math.Max(1, vCount - 1));
    }

    private static void DrawColorBlock(Graphics g, Brush brush, float x, float y, float w, float h, string label)
    {
        g.FillRectangle(brush, x, y, w, h);
        using var pen = new Pen(Color.Black, 0.2f);
        g.DrawRectangle(pen, x, y, w, h);
        g.DrawString(label, new Font("Arial", 5f), Brushes.Black, x, y + h + 1f);
    }
}
