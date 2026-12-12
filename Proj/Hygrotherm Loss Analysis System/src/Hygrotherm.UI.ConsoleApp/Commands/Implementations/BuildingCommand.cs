using Hygrotherm.Logic.Interfaces;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("b", Alias = "building", Usage = "b <id> [r <id>]", Description = "Wybiera budynek (opcjonalnie od razu pokój)", RequiresDb = true)]
public class BuildingCommand(IManager manager) : CommandBase
{
    public override async Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        if (!TryParseId(invocation.Args.FirstOrDefault(), out var buildingId))
            return CommandResult.Usage("b <id> [r <id>]");

        var building = await manager.FetchBuildingAsync(buildingId, ct);
        if (building is null)
            return CommandResult.Show(FrameKind.BuildingNotFound, buildingId);

        context.SelectBuilding(building);

        var roomId = ValueAfter(invocation, "r");
        return roomId is null
            ? CommandResult.Show(FrameKind.Building, building)
            : await RoomCommand.ShowRoomAsync(manager, context, buildingId, roomId.Value, ct);
    }
}
