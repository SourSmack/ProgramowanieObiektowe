using System.Reflection;
using Hygrotherm.DTO.Attributes;
using Hygrotherm.DTO.Frames;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.UI.ConsoleApp.Commands;

/// <summary>Rejestr komend budowany przez refleksję: nowa komenda = nowa klasa z atrybutem [Command].</summary>
public class CommandRegistry
{
    /// <summary>Wpisana komenda: nazwa (tak, jak ją wpisano) i argumenty.</summary>
    public record CommandInvocation(string Name, IReadOnlyList<string> Args);

    /// <summary>Wynik komendy: którą ramkę pokazać, albo czy zakończyć pętlę.</summary>
    public record CommandResult(FrameKind Frame, object? Model = null, bool Exit = false, bool FromHistory = false)
    {
        /// <summary>Ponowne pokazanie ekranu z historii (cofnięcie): nie trafia drugi raz na stos.</summary>
        public static CommandResult Restore(FrameKind frame, object? model) => new(frame, model, FromHistory: true);
        public static CommandResult Show(FrameKind frame, object? model = null) => new(frame, model);
        public static CommandResult Quit() => new(FrameKind.Default, Exit: true);
        public static CommandResult Usage(string usage) => new(FrameKind.IncorrectInput, $"Użycie: {usage}");
    }

    /// <summary>Komenda rozpoznana w stanie Dispatch, wykonywana w stanie Execute.</summary>
    public record Resolved(CommandBase Command, CommandAttribute Attribute, CommandInvocation Invocation);

    /// <summary>Opis komendy do ekranu pomocy.</summary>
    public record Descriptor(
        [property: DisplayColumn("Komenda", Order = 0)] string Name,
        [property: DisplayColumn("Alias", Order = 1)] string? Alias,
        [property: DisplayColumn("Użycie", Order = 2)] string Usage,
        [property: DisplayColumn("Opis", Order = 3)] string Description,
        [property: DisplayColumn("Wymaga bazy", Order = 4)] bool RequiresDb);

    private readonly Dictionary<string, (CommandBase Command, CommandAttribute Attribute)> _map =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Descriptor> _descriptors = [];

    public IReadOnlyList<Descriptor> Descriptors => _descriptors;

    public CommandRegistry DiscoverFrom(Assembly assembly, IServiceProvider services)
    {
        var commandTypes = assembly.GetTypes()
            .Where(t => typeof(CommandBase).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
            .Select(t => (Type: t, Attributes: t.GetCustomAttributes<CommandAttribute>().ToList()))
            .Where(x => x.Attributes.Count > 0)
            .OrderBy(x => x.Type.Name);

        foreach (var (type, attributes) in commandTypes)
        {
            // jedna instancja na klasę, zależności wstrzykuje kontener DI;
            // rejestr (np. dla HelpCommand) przekazujemy ręcznie, bo właśnie jest budowany
            var needsRegistry = type.GetConstructors()
                .Any(c => c.GetParameters().Any(p => p.ParameterType == typeof(CommandRegistry)));
            var instance = needsRegistry
                ? (CommandBase)ActivatorUtilities.CreateInstance(services, type, this)
                : (CommandBase)ActivatorUtilities.CreateInstance(services, type);
            foreach (var attribute in attributes)
                Register(instance, attribute);
        }
        return this;
    }

    public void Register(CommandBase command, CommandAttribute attribute)
    {
        if (!_map.TryAdd(attribute.Name, (command, attribute)))
            throw new InvalidOperationException($"Komenda '{attribute.Name}' jest zarejestrowana dwa razy.");
        if (attribute.Alias is not null && !_map.TryAdd(attribute.Alias, (command, attribute)))
            throw new InvalidOperationException($"Alias '{attribute.Alias}' jest zarejestrowany dwa razy.");

        _descriptors.Add(new Descriptor(attribute.Name, attribute.Alias, attribute.Usage, attribute.Description, attribute.RequiresDb));
    }

    public bool TryResolve(string input, out Resolved resolved)
    {
        resolved = null!;
        var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0 || !_map.TryGetValue(tokens[0], out var entry))
            return false;

        resolved = new Resolved(entry.Command, entry.Attribute, new CommandInvocation(tokens[0].ToLowerInvariant(), tokens[1..]));
        return true;
    }
}
