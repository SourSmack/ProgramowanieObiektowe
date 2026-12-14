using Hygrotherm.Model.Core;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;

/// <summary>
/// Próbka modułu HAM (humidity-air-moisture): położenie XYZ, czas i zmierzone wielkości.
/// Encja Measurement ją ZAWIERA (typ złożony EF), więc analiza dostaje ten sam obiekt, który EF zbudował z wiersza.
/// </summary>
public record HamSample : ISample
{
    // Konstruktor bezparametrowy jest potrzebny EF Core dla typów złożonych.
    public HamSample() { }

    public HamSample(Point3D position, DateTime timestamp, HamMetric metric)
    {
        Position = position;
        Timestamp = timestamp;
        Metric = metric;
    }

    public HamSample(Point3D position, DateTime timestamp, double temperatureC, double relativeHumidity)
        : this(position, timestamp, new HamMetric(temperatureC, relativeHumidity)) { }

    public Point3D Position { get; init; }
    public DateTime Timestamp { get; init; }
    public HamMetric Metric { get; init; }

    /// <summary>Zmierzone wielkości i wartości z nich wyliczane (punkt rosy, ryzyko pleśni).</summary>
    public readonly record struct HamMetric
    {
        // stałe Magnusa (Sonntag 1990), zakres -45..60 °C
        private const double A = 17.62;
        private const double B = 243.12;

        public const double MoldHumidityThreshold = 75.0;
        public const double MoldDewPointMarginK = 3.0;

        public HamMetric() { }

        public HamMetric(double temperatureC, double relativeHumidity)
        {
            TemperatureC = temperatureC;
            RelativeHumidity = relativeHumidity;
        }

        public double TemperatureC { get; init; }
        public double RelativeHumidity { get; init; }

        /// <summary>Temperatura punktu rosy wg wzoru Magnusa.</summary>
        public double DewPointC
        {
            get
            {
                var rh = Math.Clamp(RelativeHumidity, 0.1, 100);
                var gamma = Math.Log(rh / 100.0) + A * TemperatureC / (B + TemperatureC);
                return B * gamma / (A - gamma);
            }
        }

        /// <summary>Zapas temperatury do punktu rosy. Im mniejszy, tym bliżej kondensacji.</summary>
        public double DewPointMarginK => TemperatureC - DewPointC;

        /// <summary>Ryzyko pleśni: wysoka wilgotność albo mały zapas do punktu rosy.</summary>
        public bool IsMoldRisk => RelativeHumidity >= MoldHumidityThreshold || DewPointMarginK <= MoldDewPointMarginK;
    }
}
