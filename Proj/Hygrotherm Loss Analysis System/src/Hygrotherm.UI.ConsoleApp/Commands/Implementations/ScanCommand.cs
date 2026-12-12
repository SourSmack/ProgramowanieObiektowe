using Hygrotherm.Logic.Interfaces;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("scan", Usage = "scan [<id budynku>] [r <id pokoju>]", Description = "Przelot drona i zapis pomiarów do aktywnej bazy", RequiresDb = true)]
public class ScanCommand(IManager manager) : CommandBase
{
    public override async Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        var buildingId = PositionalIds(invocation, "r").Cast<int?>().FirstOrDefault() ?? context.SelectedBuildingId;
        if (buildingId is null)
            return CommandResult.Show(FrameKind.NoBuildingChosen);

        var roomId = ValueAfter(invocation, "r");
        var results = await manager.ScanAsync(buildingId.Value, roomId, ct);
        if (results is null)
            return roomId is null
                ? CommandResult.Show(FrameKind.BuildingNotFound, buildingId)
                : CommandResult.Show(FrameKind.RoomNotFound, roomId);

        // odśwież wybrany budynek, żeby "Ostatnio °C" pokazywało nowy skan
        if (await manager.FetchBuildingAsync(buildingId.Value, ct) is { } building)
        {
            context.SelectBuilding(building);
            context.SelectedRoomId = roomId;   // skan pokoju nie wyrzuca użytkownika z widoku pokoju
        }

        return CommandResult.Show(FrameKind.ScanResult, results);
    }
}
