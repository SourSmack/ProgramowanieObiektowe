using Hygrotherm.DTO.Analysis;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.UI.ConsoleApp.Reflection;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Extensions;

/// <summary>Zamiana DTO na elementy Spectre.Console.</summary>
public static class SpectreExtensions
{
    private const double HumanHeightZ = 1.2;

    public static Table ToTable<T>(this IEnumerable<T> items, string? title = null) =>
        ReflectionTableRenderer<T>.Render(items, title);

    public static BarChart ToBarChart(this AnalysisReport.ChartSeries series, int width = 70)
    {
        var chart = new BarChart()
            .Width(width)
            .Label($"[bold]{Markup.Escape(series.Title)}[/] [grey]({Markup.Escape(series.Unit)})[/]");

        if (series.Points.Count == 0)
            return chart;

        var min = series.Points.Min(p => p.Value);
        var max = series.Points.Max(p => p.Value);
        foreach (var point in series.Points)
        {
            var color = series.Unit == "%" ? point.Value.HumidityColor() : point.Value.TemperatureColor(min, max);
            chart.AddItem(Markup.Escape(point.Label), Math.Round(point.Value, 1), color);
        }
        return chart;
    }

    /// <summary>Mapa cieplna rzutu pokoju (XY) na wysokości człowieka. Ściana Y = 0 jest na górze.</summary>
    public static IRenderable ToHeatmap(this IReadOnlyList<HamSample> samples, int targetWidth = 24)
    {
        if (samples.Count == 0)
            return new Markup("[grey]Brak skanu dla tego pokoju. Wybierz „Skan drona” w menu.[/]");

        var level = samples.Select(s => s.Position.Z).Distinct().MinBy(z => Math.Abs(z - HumanHeightZ));
        var layer = samples.Where(s => s.Position.Z == level).ToList();
        var xs = layer.Select(s => s.Position.X).Distinct().Order().ToList();
        var ys = layer.Select(s => s.Position.Y).Distinct().Order().ToList();
        var scale = Math.Max(1, targetWidth / xs.Count);

        var min = layer.Min(s => s.Metric.TemperatureC);
        var max = layer.Max(s => s.Metric.TemperatureC);
        var canvas = new Canvas(xs.Count * scale, ys.Count * scale);

        foreach (var sample in layer)
        {
            var color = sample.Metric.TemperatureC.TemperatureColor(min, max);
            var cx = xs.IndexOf(sample.Position.X) * scale;
            var cy = ys.IndexOf(sample.Position.Y) * scale;
            for (var dx = 0; dx < scale; dx++)
                for (var dy = 0; dy < scale; dy++)
                    canvas.SetPixel(cx + dx, cy + dy, color);
        }

        var legend = new Markup(
            $"[grey]Wysokość {level:F1} m. Ściana Y=0 na górze.[/]\n" +
            $"[rgb(40,90,255)]■[/] {min:F1} °C  …  [rgb(255,60,40)]■[/] {max:F1} °C");
        return new Rows(canvas, legend);
    }

    /// <summary>Kolor od niebieskiego (najzimniej) do czerwonego (najcieplej) w zadanym zakresie.</summary>
    public static Color TemperatureColor(this double value, double min, double max)
    {
        var t = max - min < 0.01 ? 0.5 : Math.Clamp((value - min) / (max - min), 0, 1);
        return new Color(
            (byte)(40 + t * 215),
            (byte)(90 + (1 - Math.Abs(t - 0.5) * 2) * 110 - t * 50),
            (byte)(255 - t * 215));
    }

    public static Color HumidityColor(this double relativeHumidity) => relativeHumidity switch
    {
        >= 75 => Color.Red,
        >= 60 => Color.Yellow,
        < 30 => Color.Orange1,
        _ => Color.Green
    };

    public static string HumidityMarkup(this double? relativeHumidity) =>
        relativeHumidity is { } rh ? $"[{rh.HumidityColor().ToMarkup()}]{rh:F0}%[/]" : "[grey]–[/]";
}
