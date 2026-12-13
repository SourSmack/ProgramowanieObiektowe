using Hygrotherm.DAL;
using Hygrotherm.Logic.Extensions;
using Microsoft.EntityFrameworkCore;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis;

// Składa raport tylko z zamówionych części (AnalysisRequest.Parts).
// Bezstanowy: zamówienie i raport to wspólne DTO.
public class AnalysisService(
    IDataManager data,
    IEnumerable<IAnalysisPartBuilder> builders)
{
    public async Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default)
    {
        var building = await data.FetchBuildingAsync(request.BuildingId, ct);
        if (building is null)
            return null;

        var query = data.QueryMeasurements()
            .ForBuilding(request.BuildingId)
            .ForRoom(request.RoomId)
            .InPeriod(request.From, request.To);

        var context = new AnalysisContext(building, query);
        var report = new AnalysisReport(request, building.Name)
        {
            SampleCount = await query.CountAsync(ct)
        };

        if (report.SampleCount == 0)
            return report;

        foreach (var builder in builders.Where(b => request.Parts.HasFlag(b.Part)))
            await builder.BuildAsync(context, report, ct);

        report.Recommendations.AddRange(Analysis.Recommendations.Suggest(report));
        return report;
    }
}
