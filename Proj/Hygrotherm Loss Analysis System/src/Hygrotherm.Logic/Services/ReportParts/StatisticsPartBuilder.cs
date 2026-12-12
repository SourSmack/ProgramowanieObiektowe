using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services.ReportParts;

public class StatisticsPartBuilder(IStatisticsService statistics) : IAnalysisPartBuilder
{
    public AnalysisParts Part => AnalysisParts.Statistics;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var perRoom = await statistics.PerRoomAsync(context.Query, ct);
        var perFloor = await statistics.PerFloorAsync(context.Query, ct);

        // mediana i odchylenie nie mają odpowiednika w SQL, więc liczymy je w pamięci
        var samples = (await context.GetHouseAsync(ct)).AllSamples.ToList();
        report.Statistics = new StatisticsSection(
            perRoom,
            perFloor,
            samples.Select(s => s.TemperatureC).Median(),
            samples.Select(s => s.TemperatureC).StdDev(),
            samples.Select(s => s.RelativeHumidity).Median());
    }
}
