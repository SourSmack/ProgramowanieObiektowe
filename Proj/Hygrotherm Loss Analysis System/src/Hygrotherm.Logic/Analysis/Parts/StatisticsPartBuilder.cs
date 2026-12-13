using Hygrotherm.Model.Core;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic;
using Hygrotherm.Logic.Analysis;
using Hygrotherm.Logic.Statistics;
using static Hygrotherm.DTO.Analysis.AnalysisReport;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis.Parts;

public class StatisticsPartBuilder(StatisticsService statistics) : IAnalysisPartBuilder
{
    public AnalysisRequest.Part Part => AnalysisRequest.Part.Statistics;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var perRoom = await statistics.PerRoomAsync(context.Query, ct);
        var perFloor = await statistics.PerFloorAsync(context.Query, ct);

        // mediana i odchylenie nie mają odpowiednika w SQL, więc liczymy je w pamięci
        var samples = (await context.GetHouseAsync(ct)).AllSamples.ToList();
        report.Statistics = new StatisticsSection(
            perRoom,
            perFloor,
            samples.Select(s => s.Metric.TemperatureC).Median(),
            samples.Select(s => s.Metric.TemperatureC).StdDev(),
            samples.Select(s => s.Metric.RelativeHumidity).Median());
    }
}
