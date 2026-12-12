using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services.ReportParts;

public class LossesPartBuilder(ILossEstimationService losses) : IAnalysisPartBuilder
{
    public AnalysisParts Part => AnalysisParts.Losses;

    public async Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default) =>
        report.Losses = losses.Estimate(await context.GetHouseAsync(ct));
}
