using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic.Interfaces;
using Hygrotherm.Model.Enums;

namespace Hygrotherm.Logic.Services.ReportParts;

/// <summary>Najcieplejszy, najzimniejszy, najsuchszy i najwilgotniejszy punkt budynku (IRoom.Highest/Lowest).</summary>
public class ExtremesPartBuilder : IAnalysisPartBuilder
{
    public AnalysisParts Part => AnalysisParts.Extremes;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default)
    {
        var rooms = (await context.GetHouseAsync(ct)).GetRooms().Where(r => r.HasSamples).ToList();

        var hottest = rooms.Select(r => (Room: r, Sample: r.Highest(HygroMetric.Temperature))).MaxBy(x => x.Sample.TemperatureC);
        var coldest = rooms.Select(r => (Room: r, Sample: r.Lowest(HygroMetric.Temperature))).MinBy(x => x.Sample.TemperatureC);
        var driest = rooms.Select(r => (Room: r, Sample: r.Lowest(HygroMetric.RelativeHumidity))).MinBy(x => x.Sample.RelativeHumidity);
        var wettest = rooms.Select(r => (Room: r, Sample: r.Highest(HygroMetric.RelativeHumidity))).MaxBy(x => x.Sample.RelativeHumidity);

        report.Extremes = new ExtremesSection(
            hottest.Sample.ToSpotDto(hottest.Room.Name),
            coldest.Sample.ToSpotDto(coldest.Room.Name),
            driest.Sample.ToSpotDto(driest.Room.Name),
            wettest.Sample.ToSpotDto(wettest.Room.Name));
    }
}
