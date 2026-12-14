using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("back", Alias = "<", Usage = "back | <", Description = "Cofnięcie do poprzedniego ekranu (← / Esc w menu)")]
public class BackCommand : CommandBase
{
    public override Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        // brak historii: zostajemy na bieżącym ekranie
        context.TryGoBack(out var screen);
        return Task.FromResult(CommandRegistry.CommandResult.Restore(screen.Kind, screen.Model));
    }
}
