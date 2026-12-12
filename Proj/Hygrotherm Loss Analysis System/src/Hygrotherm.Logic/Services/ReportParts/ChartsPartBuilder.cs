using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services.ReportParts;

/// <summary>Serie do wykresów. Liczone w całości w bazie, bez ładowania próbek.</summary>
public class ChartsPartBuilder(IStatisticsService statistics) : IAnalysisPartBuilder
{
    public AnalysisParts Part => AnalysisParts.Charts;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var perRoom = await statistics.PerRoomAsync(context.Query, ct);
        var hourly = await statistics.PerHourOfDayAsync(context.Query, ct);
        var daily = await statistics.DailyTrendAsync(context.Query, ct);

        report.Charts = new ChartsSection(
        [
            new ChartSeries("Średnia temperatura pokoi", "°C",
                perRoom.Select(r => new ChartPoint(r.RoomName, r.AvgTemperatureC)).ToList()),
            new ChartSeries("Średnia wilgotność pokoi", "%",
                perRoom.Select(r => new ChartPoint(r.RoomName, r.AvgHumidity)).ToList()),
            new ChartSeries("Profil dobowy temperatury", "°C",
                hourly.Select(h => new ChartPoint($"{h.Hour:00}:00", h.AvgTemperatureC)).ToList()),
            new ChartSeries("Trend dzienny: minimalna temperatura", "°C",
                daily.Select(d => new ChartPoint(d.Day.ToString("MM-dd"), d.MinTemperatureC)).ToList())
        ]);
    }
}
