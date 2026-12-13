using Hygrotherm.Logic;
using Hygrotherm.Logic.Analysis;
using Hygrotherm.Logic.Statistics;
using static Hygrotherm.DTO.Analysis.AnalysisReport;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis.Parts;

// Serie do wykresów. Liczone w całości w bazie, bez ładowania próbek.
public class ChartsPartBuilder(StatisticsService statistics) : IAnalysisPartBuilder
{
    public AnalysisRequest.Part Part => AnalysisRequest.Part.Charts;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var perRoom = await statistics.PerRoomAsync(context.Query, ct);
        var hourly = await statistics.PerHourOfDayAsync(context.Query, ct);
        var daily = await statistics.DailyTrendAsync(context.Query, ct);

        report.Charts = new ChartsSection(
        [
            new ChartSeries("Średnia temperatura pokoi", "°C",
                perRoom.Select(r => new ChartSeries.Point(r.RoomName, r.AvgTemperatureC)).ToList()),
            new ChartSeries("Średnia wilgotność pokoi", "%",
                perRoom.Select(r => new ChartSeries.Point(r.RoomName, r.AvgHumidity)).ToList()),
            new ChartSeries("Profil dobowy temperatury", "°C",
                hourly.Select(h => new ChartSeries.Point($"{h.Hour:00}:00", h.AvgTemperatureC)).ToList()),
            new ChartSeries("Trend dzienny: minimalna temperatura", "°C",
                daily.Select(d => new ChartSeries.Point(d.Day.ToString("MM-dd"), d.MinTemperatureC)).ToList())
        ]);
    }
}
