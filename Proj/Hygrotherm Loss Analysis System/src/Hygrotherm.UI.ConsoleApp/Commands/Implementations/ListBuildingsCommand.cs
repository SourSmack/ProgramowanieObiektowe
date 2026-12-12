using Hygrotherm.Logic.Interfaces;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("ls", Alias = "buildings", Usage = "ls", Description = "Lista budynków", RequiresDb = true)]
public class ListBuildingsCommand(IManager manager) : CommandBase
{
    public override async Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        CommandResult.Show(FrameKind.BuildingList, await manager.ListBuildingsAsync(ct));
}
