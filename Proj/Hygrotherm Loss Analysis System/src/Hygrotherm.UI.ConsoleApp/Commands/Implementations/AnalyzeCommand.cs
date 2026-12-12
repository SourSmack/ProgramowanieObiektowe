using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Interfaces;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("analyze", Alias = "a",
    Usage = "analyze [<id>] [r <id>] [--stats] [--extremes] [--charts] [--mold] [--loss] [--all]",
    Description = "Analiza na żądanie: liczone są tylko wybrane sekcje (domyślnie --stats --extremes)",
    RequiresDb = true)]
public class AnalyzeCommand(IManager manager) : CommandBase
{
    private static readonly (string Flag, AnalysisParts Part)[] Flags =
    [
        ("--stats", AnalysisParts.Statistics),
        ("--extremes", AnalysisParts.Extremes),
        ("--charts", AnalysisParts.Charts),
        ("--mold", AnalysisParts.MoldRisk),
        ("--loss", AnalysisParts.Losses),
        ("--all", AnalysisParts.All)
    ];

    public override async Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        var buildingId = PositionalIds(invocation, "r").Cast<int?>().FirstOrDefault() ?? context.SelectedBuildingId;
        if (buildingId is null)
            return CommandResult.Show(FrameKind.NoBuildingChosen);

        var parts = Flags.Where(f => HasFlag(invocation, f.Flag)).Aggregate(AnalysisParts.None, (acc, f) => acc | f.Part);
        if (parts == AnalysisParts.None)
            parts = AnalysisParts.Statistics | AnalysisParts.Extremes;

        var report = await manager.AnalyzeAsync(new AnalysisRequest(buildingId.Value, parts, ValueAfter(invocation, "r")), ct);
        return report is null
            ? CommandResult.Show(FrameKind.BuildingNotFound, buildingId)
            : CommandResult.Show(FrameKind.Analysis, report);
    }
}
