using Hygrotherm.Logic.Extensions;
using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Logic.Domain;

/// <summary>Wspólna implementacja pokoju z próbkami dowolnego typu.</summary>
public abstract class SpatialRoomBase<TSample>(int id, string name, BoundingBox3D bounds, IEnumerable<TSample> samples)
    : IRoom<TSample> where TSample : ISpatialSample
{
    private readonly List<TSample> _samples = samples.ToList();

    public int Id { get; } = id;
    public string Name { get; } = name;
    public BoundingBox3D Bounds { get; } = bounds;
    public IReadOnlyList<TSample> Samples => _samples;
    public bool HasSamples => _samples.Count > 0;

    public TSample Highest(Func<TSample, double> selector) =>
        HasSamples ? _samples.MaxBy(selector)! : throw NoSamples();

    public TSample Lowest(Func<TSample, double> selector) =>
        HasSamples ? _samples.MinBy(selector)! : throw NoSamples();

    public double Median(Func<TSample, double> selector) =>
        HasSamples ? _samples.Select(selector).Median() : throw NoSamples();

    public IEnumerable<TSample> Get(Point3D point, double radius) =>
        _samples.Where(s => s.Position.DistanceTo(point) <= radius);

    private InvalidOperationException NoSamples() => new($"Pokój '{Name}' nie ma żadnych pomiarów.");
}
