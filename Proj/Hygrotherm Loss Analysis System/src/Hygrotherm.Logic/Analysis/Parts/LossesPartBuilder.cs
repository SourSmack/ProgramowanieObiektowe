using Hygrotherm.Model.Core;
using Hygrotherm.Model.Ham3d;
using static Hygrotherm.DTO.Analysis.AnalysisReport;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis.Parts;

// Uproszczony, poglądowy model strat (nie zastępuje audytu energetycznego):
// - niedogrzanie: każdy kelwin poniżej temperatury docelowej kosztuje DeficitKWhPerM2K kWh/m² rocznie,
// - rozrzut temperatur w pokoju ponad AcceptableSpreadK wskazuje na mostki termiczne
//   i kosztuje SpreadKWhPerM2K kWh/m² za każdy kelwin nadwyżki.
public class LossesPartBuilder : IAnalysisPartBuilder
{
    public const double DeficitKWhPerM2K = 30.0;
    public const double SpreadKWhPerM2K = 20.0;
    public const double AcceptableSpreadK = 1.5;
    public const double HeatPricePlnPerKWh = 0.45;
    public const double RepairEffectiveness = 0.6;

    public AnalysisRequest.Part Part => AnalysisRequest.Part.Losses;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default) =>
        report.Losses = LossesPartBuilder.Estimate(await context.GetHouseAsync(ct));

    public static LossSection Estimate(Ham3dHouse house)
    {
        var perRoom = house.GetRooms()
            .Where(r => r.HasSamples)
            .Select(r =>
            {
                var temps = r.Samples.Select(s => s.Metric.TemperatureC).ToList();
                var deficit = Math.Max(0, r.TargetTemperatureC - temps.Average());
                var spread = temps.Percentile(95) - temps.Percentile(5);
                var excessSpread = Math.Max(0, spread - AcceptableSpreadK);
                var loss = r.Bounds.FloorArea * (deficit * DeficitKWhPerM2K + excessSpread * SpreadKWhPerM2K);
                return new LossSection.RoomLoss(r.Name, deficit, spread, loss);
            })
            .OrderByDescending(r => r.AnnualLossKWh)
            .ToList();

        var totalKWh = perRoom.Sum(r => r.AnnualLossKWh);
        var cost = totalKWh * HeatPricePlnPerKWh;
        return new LossSection(perRoom, totalKWh, cost, cost * RepairEffectiveness);
    }
}
