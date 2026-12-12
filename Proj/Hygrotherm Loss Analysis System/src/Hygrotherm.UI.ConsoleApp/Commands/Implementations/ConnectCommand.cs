using Hygrotherm.DAL.Options;
using Hygrotherm.Logic.Interfaces;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("db", Usage = "db sqlite [plik] | db memory | db external <url>", Description = "Wybiera bazę danych (lokalna XOR zewnętrzna)")]
public class ConnectCommand(IManager manager) : CommandBase
{
    private const string UsageText = "db sqlite [plik] | db memory | db external <url>";

    public override async Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        var args = invocation.Args;
        DataSourceOptions? options = args.FirstOrDefault()?.ToLowerInvariant() switch
        {
            "sqlite" => DataSourceOptions.Sqlite(args.Count > 1 ? args[1] : DataSourceOptions.DefaultSqliteFile),
            "memory" => DataSourceOptions.InMemory(),
            "external" when args.Count > 1 => DataSourceOptions.External(args[1]),
            _ => null
        };
        if (options is null)
            return CommandResult.Usage(UsageText);

        if (!await manager.ConnectAsync(options, ct))
            return CommandResult.Show(FrameKind.Error, $"Nie udało się połączyć z bazą {options.Kind}.");

        // po zmianie bazy poprzedni wybór budynku nie jest już aktualny
        context.ClearSelection();
        context.ClearHistory();
        return CommandResult.Show(FrameKind.Connected, options);
    }
}
