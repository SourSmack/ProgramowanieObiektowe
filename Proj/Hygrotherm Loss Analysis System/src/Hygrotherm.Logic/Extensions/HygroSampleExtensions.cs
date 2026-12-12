using Hygrotherm.Logic.Domain;
using Hygrotherm.Model.Enums;

namespace Hygrotherm.Logic.Extensions;

public static class HygroSampleExtensions
{
    // stałe Magnusa (Sonntag 1990), zakres -45..60 °C
    private const double A = 17.62;
    private const double B = 243.12;

    public const double MoldHumidityThreshold = 75.0;
    public const double MoldDewPointMarginK = 3.0;

    /// <summary>Temperatura punktu rosy wg wzoru Magnusa.</summary>
    public static double DewPoint(this HygroSample sample)
    {
        var rh = Math.Clamp(sample.RelativeHumidity, 0.1, 100);
        var gamma = Math.Log(rh / 100.0) + A * sample.TemperatureC / (B + sample.TemperatureC);
        return B * gamma / (A - gamma);
    }

    /// <summary>Zapas temperatury do punktu rosy. Im mniejszy, tym bliżej kondensacji.</summary>
    public static double DewPointMargin(this HygroSample sample) => sample.TemperatureC - sample.DewPoint();

    /// <summary>Ryzyko pleśni: wysoka wilgotność albo mały zapas do punktu rosy.</summary>
    public static bool IsMoldRisk(this HygroSample sample) =>
        sample.RelativeHumidity >= MoldHumidityThreshold || sample.DewPointMargin() <= MoldDewPointMarginK;

    public static double Value(this HygroSample sample, HygroMetric metric) => metric switch
    {
        HygroMetric.Temperature => sample.TemperatureC,
        HygroMetric.RelativeHumidity => sample.RelativeHumidity,
        HygroMetric.DewPoint => sample.DewPoint(),
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, null)
    };
}
