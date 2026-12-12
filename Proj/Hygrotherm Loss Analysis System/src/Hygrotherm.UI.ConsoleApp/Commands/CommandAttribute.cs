namespace Hygrotherm.UI.ConsoleApp.Commands;

/// <summary>
/// Oznacza klasę jako komendę konsoli. CommandRegistry wyszukuje te klasy przez refleksję.
/// AllowMultiple: jedna klasa może obsłużyć kilka nazw (np. hottest/coldest).
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class CommandAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public string? Alias { get; init; }
    public string Usage { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool RequiresDb { get; init; }
}
