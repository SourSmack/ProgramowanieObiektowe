namespace Hygrotherm.DTO.Attributes;

/// <summary>
/// Oznacza właściwość DTO jako kolumnę tabeli. UI odczytuje ten atrybut przez refleksję
/// (ReflectionTableRenderer), więc nowe kolumny nie wymagają zmian w widoku.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public sealed class DisplayColumnAttribute(string header) : Attribute
{
    public string Header { get; } = header;
    public string? Format { get; init; }
    public int Order { get; init; }
}
