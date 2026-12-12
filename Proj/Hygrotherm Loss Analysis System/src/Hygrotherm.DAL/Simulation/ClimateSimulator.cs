using Hygrotherm.Model.Spatial;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Simulation;

/// <summary>Model klimatu pokoju: z niego korzysta dron (symulacja lotu) i generator danych przykładowych.</summary>
public static class ClimateSimulator
{
    private static readonly double[] ZLevels = [0.3, 1.2, 2.2];

    /// <summary>Punkty pomiarowe: środki komórek siatki XY na trzech wysokościach.</summary>
    public static IEnumerable<Point3D> Grid(BoundingBox3D bounds, double stepM)
    {
        if (stepM <= 0) throw new ArgumentOutOfRangeException(nameof(stepM));

        foreach (var z in ZLevels.Where(z => z <= bounds.Max.Z))
            for (var y = bounds.Min.Y + stepM / 2; y < bounds.Max.Y; y += stepM)
                for (var x = bounds.Min.X + stepM / 2; x < bounds.Max.X; x += stepM)
                    yield return new Point3D(Math.Round(x, 2), Math.Round(y, 2), z);
    }

    public static Measurement Measure(RoomClimateProfile p, Point3D point, DateTime time, Random random)
    {
        var hour = time.Hour + time.Minute / 60.0;
        var daily = p.DailyAmplitudeK * Math.Cos(2 * Math.PI * (hour - p.PeakHour) / 24.0);
        var coldWall = p.ColdWallDropK * Math.Exp(-point.Y / 0.9);       // im bliżej ściany Y=0, tym zimniej
        var stratification = 0.5 * (point.Z - 1.2);                       // cieplej pod sufitem

        var temperature = p.BaseTemperatureC + daily - coldWall + stratification + Gaussian(random, 0.2);

        var peak = p.HumidityPeakHours?.Contains(time.Hour) == true ? p.HumidityPeakBoost : 0.0;
        var condensation = (p.BaseTemperatureC - temperature) * 2.5;      // zimniej => wyższe RH
        var humidity = p.BaseHumidity + peak + condensation + Gaussian(random, 1.5);

        return new Measurement
        {
            Timestamp = time,
            Position = point,
            TemperatureC = Math.Round(temperature, 2),
            RelativeHumidity = Math.Round(Math.Clamp(humidity, 15, 99), 1)
        };
    }

    private static double Gaussian(Random random, double sigma)
    {
        // transformacja Boxa-Mullera
        var u1 = 1.0 - random.NextDouble();
        var u2 = random.NextDouble();
        return sigma * Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
    }
}
