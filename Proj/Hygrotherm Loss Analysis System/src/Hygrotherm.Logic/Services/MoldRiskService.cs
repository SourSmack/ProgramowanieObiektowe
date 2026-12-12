using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Domain;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services;

public class MoldRiskService : IMoldRiskService
{
    /// <summary>Pokój uznajemy za zagrożony, gdy co najmniej tyle procent pomiarów jest ryzykownych.</summary>
    public const double RiskySharePercentThreshold = 5.0;

    public MoldRiskSection Evaluate(IEnumerable<HygrothermalRoom> rooms)
    {
        var withSamples = rooms.Where(r => r.HasSamples).ToList();

        var perRoom = withSamples
            .Select(r => new
            {
                Room = r,
                Risky = r.Samples.Count(s => s.IsMoldRisk()),
                MaxRh = r.Samples.Max(s => s.RelativeHumidity),
                MinMargin = r.Samples.Min(s => s.DewPointMargin())
            })
            .Select(x => new RoomRiskDto(x.Room.Name, x.MaxRh, x.MinMargin, 100.0 * x.Risky / x.Room.Samples.Count))
            .ToList();

        return new MoldRiskSection(
            perRoom.Where(r => r.RiskySharePercent >= RiskySharePercentThreshold)
                   .OrderByDescending(r => r.RiskySharePercent)
                   .ToList(),
            withSamples.Sum(r => r.Samples.Count(s => s.IsMoldRisk())),
            withSamples.Sum(r => r.Samples.Count));
    }
}
