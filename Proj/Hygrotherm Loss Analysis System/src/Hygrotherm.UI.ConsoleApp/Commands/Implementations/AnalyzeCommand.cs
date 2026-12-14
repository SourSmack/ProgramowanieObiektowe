using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("analyze", Alias = "a",
    Usage = "analyze [<id>] [r <id>] [--stats] [--extremes] [--charts] [--mold] [--loss] [--all]",
    Description = "Analiza na żądanie: liczone są tylko wybrane sekcje (domyślnie --stats --extremes)",
    RequiresDb = true)]
public class AnalyzeCommand(IManager manager) : CommandBase
{
    private static readonly (string Flag, AnalysisRequest.Part Part)[] Flags =
    [
        ("--stats", AnalysisRequest.Part.Statistics),
        ("--extremes", AnalysisRequest.Part.Extremes),
        ("--charts", AnalysisRequest.Part.Charts),
        ("--mold", AnalysisRequest.Part.MoldRisk),
        ("--loss", AnalysisRequest.Part.Losses),
        ("--all", AnalysisRequest.Part.All)
    ];

    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        var buildingId = PositionalIds(invocation, "r").Cast<int?>().FirstOrDefault() ?? context.SelectedBuildingId;
        if (buildingId is null)
            return CommandRegistry.CommandResult.Show(FrameKind.NoBuildingChosen);

        var parts = Flags.Where(f => HasFlag(invocation, f.Flag)).Aggregate(AnalysisRequest.Part.None, (acc, f) => acc | f.Part);
        if (parts == AnalysisRequest.Part.None)
            parts = AnalysisRequest.Part.Statistics | AnalysisRequest.Part.Extremes;

        var report = await manager.AnalyzeAsync(new AnalysisRequest(buildingId.Value, parts, ValueAfter(invocation, "r")), ct);
        return report is null
            ? CommandRegistry.CommandResult.Show(FrameKind.BuildingNotFound, buildingId)
            : CommandRegistry.CommandResult.Show(FrameKind.Analysis, report);
    }
}
