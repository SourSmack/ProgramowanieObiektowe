using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Frames;
using Hygrotherm.Logic;
using Hygrotherm.Model.Ham3d.GeoSpatial;
using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("ar", Usage = AddUsage, Description = "Dodaje pokój do wybranego budynku (pola rozdzielone średnikami)", RequiresDb = true)]
[Command("rr", Usage = RemoveUsage, Description = "Usuwa pokój z wybranego budynku (wymaga potwierdzenia: tak)", RequiresDb = true)]
public class EditRoomsCommand(IManager manager) : CommandBase
{
    public const string AddUsage = "ar <nazwa>; <piętro>; <szer. X m>; <dł. Y m>; [wys. Z m]; [cel °C]";
    public const string RemoveUsage = "rr <id> tak";

    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct = default)
    {
        if (context.SelectedBuildingId is not { } buildingId)
            return CommandRegistry.CommandResult.Show(FrameKind.NoBuildingChosen);

        return invocation.Name == "rr"
            ? await RemoveAsync(invocation, context, buildingId, ct)
            : await AddAsync(invocation, context, buildingId, ct);
    }

    private async Task<CommandRegistry.CommandResult> AddAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, int buildingId, CancellationToken ct)
    {
        var f = Fields(invocation);
        if (f.Count < 4 || !int.TryParse(f[1], out var floor) ||
            !TryNumber(f[2], out var x) || !TryNumber(f[3], out var y) || x <= 0 || y <= 0)
            return CommandRegistry.CommandResult.Usage(AddUsage);

        var z = f.Count > 4 && TryNumber(f[4], out var h) && h > 0 ? h : 2.5;
        var target = f.Count > 5 && TryNumber(f[5], out var t) ? t : 21.0;

        var room = await manager.AddRoomAsync(buildingId, new Room
        {
            Name = f[0],
            Floor = floor,
            Bounds = BoundingBox3D.FromSize(x, y, z),
            TargetTemperatureC = target
        }, ct);
        if (room is null)
            return CommandRegistry.CommandResult.Show(FrameKind.BuildingNotFound, buildingId);

        return await RefreshBuildingAsync(context, buildingId, ct);
    }

    private async Task<CommandRegistry.CommandResult> RemoveAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, int buildingId, CancellationToken ct)
    {
        var roomId = PositionalIds(invocation).Cast<int?>().FirstOrDefault() ?? context.SelectedRoomId;
        if (roomId is null || !IsConfirmed(invocation))
            return CommandRegistry.CommandResult.Usage(RemoveUsage);

        if (!await manager.RemoveRoomAsync(buildingId, roomId.Value, ct))
            return CommandRegistry.CommandResult.Show(FrameKind.RoomNotFound, roomId);

        context.ForgetScreens(buildingId, roomId);
        return await RefreshBuildingAsync(context, buildingId, ct);
    }

    private async Task<CommandRegistry.CommandResult> RefreshBuildingAsync(ControllerContext context, int buildingId,
        CancellationToken ct)
    {
        var building = await manager.FetchBuildingAsync(buildingId, ct);
        if (building is null)
            return CommandRegistry.CommandResult.Show(FrameKind.BuildingNotFound, buildingId);

        context.SelectBuilding(building);
        return CommandRegistry.CommandResult.Show(FrameKind.Building, building);
    }
}
