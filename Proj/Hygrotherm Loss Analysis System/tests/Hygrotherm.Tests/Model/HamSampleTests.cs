using Hygrotherm.Model.Core;
using Hygrotherm.Model.Ham3d;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.Tests.Model;

public class HamSampleTests
{
    [Fact]
    public void DewPoint_MatchesMagnusFormula()
    {
        var metric = new HamSample.HamMetric(20, 50);
        Assert.Equal(9.26, metric.DewPointC, 1);
        Assert.False(metric.IsMoldRisk);
    }

    [Fact]
    public void HighHumidity_IsMoldRisk() => Assert.True(new HamSample.HamMetric(20, 80).IsMoldRisk);

    [Fact]
    public void Ham3dRoom_FindsExtremesAndNeighbours()
    {
        var t = new DateTime(2026, 1, 1);
        HamSample[] samples =
        [
            new(new Point3D(0.5, 0.5, 1.2), t, 18, 60),
            new(new Point3D(1.5, 0.5, 1.2), t, 22, 40),
            new(new Point3D(3.5, 3.5, 1.2), t, 20, 50)
        ];
        var room = new Ham3dRoom(1, "Test", 0, BoundingBox3D.FromSize(4, 4, 2.5), 21, samples);

        Assert.Equal(22, room.Highest(s => s.Metric.TemperatureC).Metric.TemperatureC);
        Assert.Equal(18, room.Lowest(s => s.Metric.TemperatureC).Metric.TemperatureC);
        Assert.Equal(20, room.Median(s => s.Metric.TemperatureC));
        Assert.Equal(2, room.Get(new Point3D(1, 0.5, 1.2), 0.6).Count());

        var house = new Ham3dHouse(1, "Dom", new GeoLocation(50, 20), [room]);
        Assert.Equal(3, house.AllSamples.Count());
        Assert.Same(room, house.GetRoom(1));
    }

    [Fact]
    public void StatisticsExtensions_Percentile() =>
        Assert.Equal(2.5, new[] { 1.0, 2, 3, 4 }.Percentile(50));
}
