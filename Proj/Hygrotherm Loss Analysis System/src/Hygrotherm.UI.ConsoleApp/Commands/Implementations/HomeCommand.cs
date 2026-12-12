using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands.Implementations;

[Command("home", Alias = "~", Usage = "home | ~", Description = "Powrót do menu startowego (czyści wybór budynku i pokoju)")]
public class HomeCommand : CommandBase
{
    public override Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default)
    {
        context.ClearSelection();
        return Task.FromResult(CommandResult.Show(FrameKind.Default));
    }
}
