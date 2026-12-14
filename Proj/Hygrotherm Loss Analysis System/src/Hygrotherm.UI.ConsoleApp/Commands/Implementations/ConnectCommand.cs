using Hygrotherm.DAL;
using Hygrotherm.DAL.Brokers;
using Hygrotherm.DTO.Frames;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("db", Usage = UsageText, Description = "Wybiera bazę danych (lokalna XOR zewnętrzna)")]
public class ConnectCommand(IManager manager) : CommandBase
{
    private const string UsageText = "db sqlite [plik] | db memory [nazwa] | db external <url>";

    public override async Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct = default)
    {
        var args = invocation.Args;
        (DataManager.DataSourceOptions Source, string Target)? choice = args.FirstOrDefault()?.ToLowerInvariant() switch
        {
            "sqlite" => (DataManager.DataSourceOptions.LocalDb, args.Count > 1 ? args[1] : LocalDbBroker.DefaultFile),
            "memory" => (DataManager.DataSourceOptions.LocalDb, LocalDbBroker.MemoryPrefix + (args.Count > 1 ? args[1] : "")),
            "external" when args.Count > 1 => (DataManager.DataSourceOptions.ExternalDb, args[1]),
            _ => null
        };
        if (choice is not { } c)
            return CommandRegistry.CommandResult.Usage(UsageText);

        if (!await manager.ConnectAsync(c.Source, c.Target, ct))
            return CommandRegistry.CommandResult.Show(FrameKind.Error, $"Nie udało się połączyć z bazą {c.Source} ({c.Target}).");

        // po zmianie bazy poprzedni wybór budynku nie jest już aktualny
        context.ClearSelection();
        context.ClearHistory();
        return CommandRegistry.CommandResult.Show(FrameKind.Connected, $"{c.Source} ({c.Target})");
    }
}
