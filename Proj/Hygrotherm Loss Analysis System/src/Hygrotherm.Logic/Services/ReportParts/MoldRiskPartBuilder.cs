using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services.ReportParts;

public class MoldRiskPartBuilder(IMoldRiskService moldRisk) : IAnalysisPartBuilder
{
    public AnalysisParts Part => AnalysisParts.MoldRisk;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default) =>
        report.MoldRisk = moldRisk.Evaluate((await context.GetHouseAsync(ct)).GetRooms());
}
