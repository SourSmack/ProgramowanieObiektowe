using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands;

/// <summary>Wspólne pomocnicze parsowanie argumentów dla komend.</summary>
public abstract class CommandBase : ICommand
{
    public abstract Task<CommandResult> ExecuteAsync(CommandInvocation invocation, ControllerContext context, CancellationToken ct = default);

    protected static bool TryParseId(string? text, out int id) => int.TryParse(text, out id) && id > 0;

    protected static bool HasFlag(CommandInvocation invocation, string flag) =>
        invocation.Args.Any(a => string.Equals(a, flag, StringComparison.OrdinalIgnoreCase));

    /// <summary>Wartość po słowie kluczowym, np. "r 2" zwraca 2.</summary>
    protected static int? ValueAfter(CommandInvocation invocation, string keyword)
    {
        var args = invocation.Args;
        for (var i = 0; i < args.Count - 1; i++)
            if (string.Equals(args[i], keyword, StringComparison.OrdinalIgnoreCase) && TryParseId(args[i + 1], out var id))
                return id;
        return null;
    }

    /// <summary>Liczby, które nie są wartością po słowie kluczowym (np. id budynku w "scan 1 r 2").</summary>
    protected static IEnumerable<int> PositionalIds(CommandInvocation invocation, params string[] keywords)
    {
        var args = invocation.Args;
        for (var i = 0; i < args.Count; i++)
        {
            if (keywords.Contains(args[i], StringComparer.OrdinalIgnoreCase))
            {
                i++;   // pomiń wartość słowa kluczowego
                continue;
            }
            if (TryParseId(args[i], out var id))
                yield return id;
        }
    }
}
