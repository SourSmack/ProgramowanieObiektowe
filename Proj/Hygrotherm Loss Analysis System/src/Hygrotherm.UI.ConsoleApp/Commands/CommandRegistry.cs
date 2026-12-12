using System.Reflection;
using Hygrotherm.DTO.Attributes;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.UI.ConsoleApp.Commands;

public record ResolvedCommand(ICommand Command, CommandAttribute Attribute, CommandInvocation Invocation);

public record CommandDescriptor(
    [property: DisplayColumn("Komenda", Order = 0)] string Name,
    [property: DisplayColumn("Alias", Order = 1)] string? Alias,
    [property: DisplayColumn("Użycie", Order = 2)] string Usage,
    [property: DisplayColumn("Opis", Order = 3)] string Description,
    [property: DisplayColumn("Wymaga bazy", Order = 4)] bool RequiresDb);

/// <summary>Rejestr komend budowany przez refleksję: nowa komenda = nowa klasa z atrybutem [Command].</summary>
public class CommandRegistry
{
    private readonly Dictionary<string, (ICommand Command, CommandAttribute Attribute)> _map =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly List<CommandDescriptor> _descriptors = [];

    public IReadOnlyList<CommandDescriptor> Descriptors => _descriptors;

    public CommandRegistry DiscoverFrom(Assembly assembly, IServiceProvider services)
    {
        var commandTypes = assembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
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
                ? (ICommand)ActivatorUtilities.CreateInstance(services, type, this)
                : (ICommand)ActivatorUtilities.CreateInstance(services, type);
            foreach (var attribute in attributes)
                Register(instance, attribute);
        }
        return this;
    }

    public void Register(ICommand command, CommandAttribute attribute)
    {
        if (!_map.TryAdd(attribute.Name, (command, attribute)))
            throw new InvalidOperationException($"Komenda '{attribute.Name}' jest zarejestrowana dwa razy.");
        if (attribute.Alias is not null && !_map.TryAdd(attribute.Alias, (command, attribute)))
            throw new InvalidOperationException($"Alias '{attribute.Alias}' jest zarejestrowany dwa razy.");

        _descriptors.Add(new CommandDescriptor(attribute.Name, attribute.Alias, attribute.Usage, attribute.Description, attribute.RequiresDb));
    }

    public bool TryResolve(string input, out ResolvedCommand resolved)
    {
        resolved = null!;
        var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0 || !_map.TryGetValue(tokens[0], out var entry))
            return false;

        resolved = new ResolvedCommand(entry.Command, entry.Attribute, new CommandInvocation(tokens[0].ToLowerInvariant(), tokens[1..]));
        return true;
    }
}
