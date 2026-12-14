using Hygrotherm.Model.Core;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.Model.Ham3d;

/// <summary>Pokój z próbkami HAM (powiązanie TSample = HamSample).</summary>
public class Ham3dRoom(int id, string name, int floor, BoundingBox3D bounds, double targetTemperatureC,
    IEnumerable<HamSample> samples) : SampleSetBase<HamSample>(id, name, samples)
{
    public int Floor { get; } = floor;
    public double TargetTemperatureC { get; } = targetTemperatureC;
    public BoundingBox3D Bounds { get; } = bounds;

    /// <summary>Próbki w promieniu <paramref name="radius"/> metrów od punktu.</summary>
    public IEnumerable<HamSample> Get(Point3D point, double radius) =>
        Samples.Where(s => s.Position.DistanceTo(point) <= radius);
}
