using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("ls", Alias = "buildings", Usage = "ls", Description = "Lista budynków", RequiresDb = true)]
public class ListBuildingsCommand(IManager manager) : CommandBase
{
    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        CommandRegistry.CommandResult.Show(FrameKind.BuildingList, await manager.ListBuildingsAsync(ct));
}
