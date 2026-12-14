using Hygrotherm.DTO.Statistics;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("hottest", Usage = "hottest [n]", Description = "Najcieplejsze pokoje (wszystkie budynki)", RequiresDb = true)]
[Command("coldest", Usage = "coldest [n]", Description = "Najzimniejsze pokoje", RequiresDb = true)]
[Command("driest", Usage = "driest [n]", Description = "Najsuchsze pokoje", RequiresDb = true)]
[Command("wettest", Usage = "wettest [n]", Description = "Najwilgotniejsze pokoje", RequiresDb = true)]
public class RankCommand(IManager manager) : CommandBase
{
    private const int DefaultTop = 5;

    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        if (!Enum.TryParse<RankingKind>(invocation.Name, ignoreCase: true, out var kind))
            return CommandRegistry.CommandResult.Usage("hottest|coldest|driest|wettest [n]");

        var top = TryParseId(invocation.Args.FirstOrDefault(), out var n) ? n : DefaultTop;
        var rows = await manager.RankRoomsAsync(kind, top, ct);
        return CommandRegistry.CommandResult.Show(FrameKind.Ranking, new RankingFrameModel(kind, rows));
    }
}
