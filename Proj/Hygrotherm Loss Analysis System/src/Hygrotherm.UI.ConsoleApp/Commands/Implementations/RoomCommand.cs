using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("r", Alias = "room", Usage = "r <id>", Description = "Pokój w wybranym budynku: mapa cieplna ostatniego skanu", RequiresDb = true)]
public class RoomCommand(IManager manager) : CommandBase
{
    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        if (!TryParseId(invocation.Args.FirstOrDefault(), out var roomId))
            return CommandRegistry.CommandResult.Usage("r <id>");

        if (context.SelectedBuildingId is not { } buildingId)
            return CommandRegistry.CommandResult.Show(FrameKind.NoBuildingChosen);

        return await ShowRoomAsync(manager, context, buildingId, roomId, ct);
    }

    internal static async Task<CommandRegistry.CommandResult> ShowRoomAsync(IManager manager, ControllerContext context, int buildingId, int roomId,
        CancellationToken ct)
    {
        var room = await manager.FetchRoomAsync(buildingId, roomId, ct);
        if (room is null)
            return CommandRegistry.CommandResult.Show(FrameKind.RoomNotFound, roomId);

        context.SelectedRoomId = roomId;
        return CommandRegistry.CommandResult.Show(FrameKind.Room, room);
    }
}
