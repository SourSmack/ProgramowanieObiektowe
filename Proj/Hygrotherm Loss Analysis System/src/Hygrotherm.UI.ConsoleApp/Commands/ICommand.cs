using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands;

public interface ICommand
{
    Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default);
}

/// <summary>Wpisana komenda: nazwa (tak, jak ją wpisano) i argumenty.</summary>
public record CommandInvocation(string Name, IReadOnlyList<string> Args);
