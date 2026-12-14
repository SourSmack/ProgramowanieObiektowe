using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("help", Alias = "h", Usage = "help", Description = "Lista komend")]
public class HelpCommand(CommandRegistry registry) : CommandBase
{
    public override Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default) =>
        Task.FromResult(CommandRegistry.CommandResult.Show(FrameKind.Help, registry.Descriptors));
}
