using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Frames;
using Hygrotherm.Logic;
using Hygrotherm.Model.Ham3d.GeoSpatial;
using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("ab", Usage = AddUsage, Description = "Dodaje budynek (pola rozdzielone średnikami)", RequiresDb = true)]
[Command("rb", Usage = RemoveUsage, Description = "Usuwa budynek z pokojami i pomiarami (wymaga potwierdzenia: tak)", RequiresDb = true)]
public class EditBuildingsCommand(IManager manager) : CommandBase
{
    public const string AddUsage = "ab <nazwa>; <adres>; [kondygnacje]; [rok budowy]; [pow. m²]; [szer. geogr.]; [dł. geogr.]";
    public const string RemoveUsage = "rb <id> tak";

    public override Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct = default) =>
        invocation.Name == "rb" ? RemoveAsync(invocation, context, ct) : AddAsync(invocation, context, ct);

    private async Task<CommandRegistry.CommandResult> AddAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct)
    {
        var f = Fields(invocation);
        if (f.Count < 2)
            return CommandRegistry.CommandResult.Usage(AddUsage);

        double Number(int i, double fallback) => f.Count > i && TryNumber(f[i], out var v) ? v : fallback;

        var building = await manager.AddBuildingAsync(new Building
        {
            Name = f[0],
            Address = f[1],
            Floors = (int)Number(2, 1),
            YearBuilt = (int)Number(3, DateTime.Now.Year),
            HeatedAreaM2 = Number(4, 0),
            Location = new GeoLocation(Number(5, 0), Number(6, 0))
        }, ct);

        context.SelectBuilding(building);
        return CommandRegistry.CommandResult.Show(FrameKind.Building, building);
    }

    private async Task<CommandRegistry.CommandResult> RemoveAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct)
    {
        var id = PositionalIds(invocation).Cast<int?>().FirstOrDefault() ?? context.SelectedBuildingId;
        if (id is null || !IsConfirmed(invocation))
            return CommandRegistry.CommandResult.Usage(RemoveUsage);

        if (!await manager.RemoveBuildingAsync(id.Value, ct))
            return CommandRegistry.CommandResult.Show(FrameKind.BuildingNotFound, id);

        context.ForgetScreens(id.Value, null);
        if (context.SelectedBuildingId == id)
            context.ClearSelection();
        return CommandRegistry.CommandResult.Show(FrameKind.BuildingList, await manager.ListBuildingsAsync(ct));
    }
}
