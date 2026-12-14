namespace Hygrotherm.Model.Core;

/// <summary>
/// Generyczny zbiór próbek (np. pokój). Wielkość wybiera selektor, np. <c>s =&gt; s.Metric.TemperatureC</c>,
/// więc ten sam kontrakt obsłuży temperaturę, wilgotność albo dowolną inną wielkość.
/// </summary>
public interface ISampleSet<TSample> where TSample : ISample
{
    int Id { get; }
    string Name { get; }
    IReadOnlyList<TSample> Samples { get; }

    TSample Highest(Func<TSample, double> selector);
    TSample Lowest(Func<TSample, double> selector);
    double Median(Func<TSample, double> selector);
}
