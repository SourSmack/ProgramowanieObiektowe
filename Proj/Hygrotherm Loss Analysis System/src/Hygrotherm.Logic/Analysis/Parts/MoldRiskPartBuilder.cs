using Hygrotherm.Model.Ham3d;
using static Hygrotherm.DTO.Analysis.AnalysisReport;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis.Parts;

// Sekcja ryzyka pleśni: udział pomiarów z HamMetric.IsMoldRisk w każdym pokoju.
public class MoldRiskPartBuilder : IAnalysisPartBuilder
{
    // Pokój uznajemy za zagrożony, gdy co najmniej tyle procent pomiarów jest ryzykownych.
    public const double RiskySharePercentThreshold = 5.0;

    public AnalysisRequest.Part Part => AnalysisRequest.Part.MoldRisk;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default) =>
        report.MoldRisk = MoldRiskPartBuilder.Evaluate((await context.GetHouseAsync(ct)).GetRooms());

    public static MoldRiskSection Evaluate(IEnumerable<Ham3dRoom> rooms)
    {
        var withSamples = rooms.Where(r => r.HasSamples).ToList();

        var perRoom = withSamples
            .Select(r => new MoldRiskSection.RoomRisk(
                r.Name,
                r.Samples.Max(s => s.Metric.RelativeHumidity),
                r.Samples.Min(s => s.Metric.DewPointMarginK),
                100.0 * r.Samples.Count(s => s.Metric.IsMoldRisk) / r.Samples.Count))
            .ToList();

        return new MoldRiskSection(
            perRoom.Where(r => r.RiskySharePercent >= RiskySharePercentThreshold)
                   .OrderByDescending(r => r.RiskySharePercent)
                   .ToList(),
            withSamples.Sum(r => r.Samples.Count(s => s.Metric.IsMoldRisk)),
            withSamples.Sum(r => r.Samples.Count));
    }
}
