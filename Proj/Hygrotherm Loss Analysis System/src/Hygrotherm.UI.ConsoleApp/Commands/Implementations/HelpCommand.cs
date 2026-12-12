using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("help", Alias = "h", Usage = "help", Description = "Lista komend")]
public class HelpCommand(CommandRegistry registry) : CommandBase
{
    public override Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        Task.FromResult(CommandResult.Show(FrameKind.Help, registry.Descriptors));
}
