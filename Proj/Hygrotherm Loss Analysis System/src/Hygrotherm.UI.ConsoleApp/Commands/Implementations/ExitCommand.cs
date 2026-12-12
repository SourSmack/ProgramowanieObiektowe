using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("exit", Alias = "q", Usage = "exit", Description = "Zamyka aplikację (jedyne wyjście z pętli)")]
public class ExitCommand : CommandBase
{
    public override Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        Task.FromResult(CommandResult.Quit());
}
