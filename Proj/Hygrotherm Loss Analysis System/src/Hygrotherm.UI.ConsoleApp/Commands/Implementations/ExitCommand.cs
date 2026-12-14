using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("exit", Alias = "q", Usage = "exit", Description = "Zamyka aplikację (jedyne wyjście z pętli)")]
public class ExitCommand : CommandBase
{
    public override Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        Task.FromResult(CommandRegistry.CommandResult.Quit());
}
