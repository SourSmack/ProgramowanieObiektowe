using System.Globalization;
using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Commands;

/// <summary>Baza komend: wykonanie i wspólne pomocnicze parsowanie argumentów.</summary>
public abstract class CommandBase
{
    public abstract Task<CommandRegistry.CommandResult> ExecuteAsync(CommandRegistry.CommandInvocation invocation,
        ControllerContext context, CancellationToken ct = default);

    protected static bool TryParseId(string? text, out int id) => int.TryParse(text, out id) && id > 0;

    protected static bool HasFlag(CommandRegistry.CommandInvocation invocation, string flag) =>
        invocation.Args.Any(a => string.Equals(a, flag, StringComparison.OrdinalIgnoreCase));

    /// <summary>Wartość po słowie kluczowym, np. "r 2" zwraca 2.</summary>
    protected static int? ValueAfter(CommandRegistry.CommandInvocation invocation, string keyword)
    {
        var args = invocation.Args;
        for (var i = 0; i < args.Count - 1; i++)
            if (string.Equals(args[i], keyword, StringComparison.OrdinalIgnoreCase) && TryParseId(args[i + 1], out var id))
                return id;
        return null;
    }

    /// <summary>Liczby, które nie są wartością po słowie kluczowym (np. id budynku w "scan 1 r 2").</summary>
    protected static IEnumerable<int> PositionalIds(CommandRegistry.CommandInvocation invocation, params string[] keywords)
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

    /// <summary>Pola rozdzielone średnikami, np. "ab Dom; ul. Polna 1; 2" daje ["Dom", "ul. Polna 1", "2"].</summary>
    protected static IReadOnlyList<string> Fields(CommandRegistry.CommandInvocation invocation) =>
        string.Join(' ', invocation.Args)
            .Split(';', StringSplitOptions.TrimEntries)
            .Where(f => f.Length > 0)
            .ToList();

    /// <summary>Liczba z kropką albo przecinkiem dziesiętnym.</summary>
    protected static bool TryNumber(string? text, out double value) =>
        double.TryParse(text?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    /// <summary>Usuwanie wymaga potwierdzenia słowem "tak" (albo "yes").</summary>
    protected static bool IsConfirmed(CommandRegistry.CommandInvocation invocation) =>
        HasFlag(invocation, "tak") || HasFlag(invocation, "yes");
}
