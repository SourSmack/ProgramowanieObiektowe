namespace Hygrotherm.Logic.Extensions;

/// <summary>Statystyki, których brakuje w LINQ.</summary>
public static class StatisticsExtensions
{
    public static double Median(this IEnumerable<double> source) => source.Percentile(50);

    /// <summary>Odchylenie standardowe populacji.</summary>
    public static double StdDev(this IEnumerable<double> source)
    {
        var values = source as IReadOnlyCollection<double> ?? source.ToList();
        if (values.Count == 0) throw new InvalidOperationException("Sekwencja jest pusta.");

        var mean = values.Average();
        return Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / values.Count);
    }

    /// <summary>Percentyl z interpolacją liniową (p od 0 do 100).</summary>
    public static double Percentile(this IEnumerable<double> source, double p)
    {
        if (p is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(p));

        var sorted = source.OrderBy(v => v).ToArray();
        if (sorted.Length == 0) throw new InvalidOperationException("Sekwencja jest pusta.");

        var rank = p / 100.0 * (sorted.Length - 1);
        var lower = (int)Math.Floor(rank);
        var upper = (int)Math.Ceiling(rank);
        return sorted[lower] + (sorted[upper] - sorted[lower]) * (rank - lower);
    }
}
