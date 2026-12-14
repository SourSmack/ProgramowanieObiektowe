using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.DTO.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("home", Alias = "~", Usage = "home | ~", Description = "Powrót do menu startowego (czyści wybór budynku i pokoju)")]
public class HomeCommand : CommandBase
{
    public override Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        context.ClearSelection();
        return Task.FromResult(CommandRegistry.CommandResult.Show(FrameKind.Default));
    }
}
