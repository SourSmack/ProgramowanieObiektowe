using Hygrotherm.Logic.Extensions;
using Hygrotherm.Model.Enums;
using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Logic.Domain;

/// <summary>Pokój z próbkami temperatury i wilgotności (powiązanie TSample = HygroSample).</summary>
public class HygrothermalRoom(int id, string name, int floor, BoundingBox3D bounds, double targetTemperatureC,
    IEnumerable<HygroSample> samples) : SpatialRoomBase<HygroSample>(id, name, bounds, samples)
{
    public int Floor { get; } = floor;
    public double TargetTemperatureC { get; } = targetTemperatureC;

    public HygroSample Highest(HygroMetric metric) => Highest(s => s.Value(metric));
    public HygroSample Lowest(HygroMetric metric) => Lowest(s => s.Value(metric));

    /// <summary>Mediany kilku wielkości naraz: odpowiednik wariadycznego "Args..." ze szkicu.</summary>
    public IReadOnlyDictionary<HygroMetric, double> Medians(params HygroMetric[] metrics) =>
        metrics.Distinct().ToDictionary(m => m, m => Median(s => s.Value(m)));
}
