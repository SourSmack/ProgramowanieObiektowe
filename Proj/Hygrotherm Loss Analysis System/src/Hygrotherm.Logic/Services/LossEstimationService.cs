using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Domain;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services;

/// <summary>
/// Uproszczony, poglądowy model strat (nie zastępuje audytu energetycznego):
/// <list type="bullet">
/// <item>niedogrzanie: każdy kelwin poniżej temperatury docelowej kosztuje <see cref="DeficitKWhPerM2K"/> kWh/m² rocznie,</item>
/// <item>rozrzut temperatur w pokoju ponad <see cref="AcceptableSpreadK"/> wskazuje na mostki termiczne
/// i kosztuje <see cref="SpreadKWhPerM2K"/> kWh/m² za każdy kelwin nadwyżki.</item>
/// </list>
/// </summary>
public class LossEstimationService : ILossEstimationService
{
    public const double DeficitKWhPerM2K = 30.0;
    public const double SpreadKWhPerM2K = 20.0;
    public const double AcceptableSpreadK = 1.5;
    public const double HeatPricePlnPerKWh = 0.45;
    public const double RepairEffectiveness = 0.6;

    public LossSection Estimate(House house)
    {
        var perRoom = house.GetRooms()
            .Where(r => r.HasSamples)
            .Select(r =>
            {
                var temps = r.Samples.Select(s => s.TemperatureC).ToList();
                var deficit = Math.Max(0, r.TargetTemperatureC - temps.Average());
                var spread = temps.Percentile(95) - temps.Percentile(5);
                var excessSpread = Math.Max(0, spread - AcceptableSpreadK);
                var loss = r.Bounds.FloorArea * (deficit * DeficitKWhPerM2K + excessSpread * SpreadKWhPerM2K);
                return new RoomLossDto(r.Name, deficit, spread, loss);
            })
            .OrderByDescending(r => r.AnnualLossKWh)
            .ToList();

        var totalKWh = perRoom.Sum(r => r.AnnualLossKWh);
        var cost = totalKWh * HeatPricePlnPerKWh;
        return new LossSection(perRoom, totalKWh, cost, cost * RepairEffectiveness);
    }
}
