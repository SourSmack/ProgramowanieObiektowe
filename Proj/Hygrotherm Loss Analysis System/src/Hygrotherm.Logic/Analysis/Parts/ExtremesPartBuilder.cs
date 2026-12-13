using Hygrotherm.Logic;
using Hygrotherm.Logic.Analysis;
using Hygrotherm.Model.Ham3d;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.Model.Ham3d.GeoSpatial;
using static Hygrotherm.DTO.Analysis.AnalysisReport;
using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Entities;

namespace Hygrotherm.Logic.Analysis.Parts;

// Najcieplejszy, najzimniejszy, najsuchszy i najwilgotniejszy punkt budynku (IRoom.Highest/Lowest).
public class ExtremesPartBuilder : IAnalysisPartBuilder
{
    public AnalysisRequest.Part Part => AnalysisRequest.Part.Extremes;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var rooms = (await context.GetHouseAsync(ct)).GetRooms().Where(r => r.HasSamples).ToList();

        var hottest = rooms.Select(r => (Room: r, Sample: r.Highest(s => s.Metric.TemperatureC))).MaxBy(x => x.Sample.Metric.TemperatureC);
        var coldest = rooms.Select(r => (Room: r, Sample: r.Lowest(s => s.Metric.TemperatureC))).MinBy(x => x.Sample.Metric.TemperatureC);
        var driest = rooms.Select(r => (Room: r, Sample: r.Lowest(s => s.Metric.RelativeHumidity))).MinBy(x => x.Sample.Metric.RelativeHumidity);
        var wettest = rooms.Select(r => (Room: r, Sample: r.Highest(s => s.Metric.RelativeHumidity))).MaxBy(x => x.Sample.Metric.RelativeHumidity);

        report.Extremes = new ExtremesSection(
            new ExtremesSection.Spot(hottest.Room.Name, hottest.Sample),
            new ExtremesSection.Spot(coldest.Room.Name, coldest.Sample),
            new ExtremesSection.Spot(driest.Room.Name, driest.Sample),
            new ExtremesSection.Spot(wettest.Room.Name, wettest.Sample));
    }
}
