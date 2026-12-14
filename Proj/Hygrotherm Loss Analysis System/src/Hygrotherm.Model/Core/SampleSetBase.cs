namespace Hygrotherm.Model.Core;

/// <summary>Wspólna implementacja zbioru próbek dowolnego typu.</summary>
public abstract class SampleSetBase<TSample>(int id, string name, IEnumerable<TSample> samples)
    : ISampleSet<TSample> where TSample : ISample
{
    private readonly List<TSample> _samples = samples.ToList();

    public int Id { get; } = id;
    public string Name { get; } = name;
    public IReadOnlyList<TSample> Samples => _samples;
    public bool HasSamples => _samples.Count > 0;

    public TSample Highest(Func<TSample, double> selector) =>
        HasSamples ? _samples.MaxBy(selector)! : throw NoSamples();

    public TSample Lowest(Func<TSample, double> selector) =>
        HasSamples ? _samples.MinBy(selector)! : throw NoSamples();

    public double Median(Func<TSample, double> selector) =>
        HasSamples ? _samples.Select(selector).Median() : throw NoSamples();

    private InvalidOperationException NoSamples() => new($"'{Name}' nie ma żadnych pomiarów.");
}
