using System.Globalization;
using System.Reflection;
using Hygrotherm.DTO.Attributes;
using Spectre.Console;

namespace Hygrotherm.UI.ConsoleApp.Reflection;

/// <summary>
/// Buduje tabelę Spectre z dowolnego DTO przez refleksję: kolumny to właściwości
/// oznaczone [DisplayColumn]. Metadane typu są liczone raz (statyczne pole generyczne = cache per T).
/// </summary>
public static class ReflectionTableRenderer<T>
{
    private static readonly (PropertyInfo Property, DisplayColumnAttribute Column)[] Columns = Discover();

    public static IReadOnlyList<string> Headers => Columns.Select(c => c.Column.Header).ToList();

    public static Table Render(IEnumerable<T> items, string? title = null)
    {
        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey);
        if (title is not null)
            table.Title($"[bold]{Markup.Escape(title)}[/]");

        foreach (var (_, column) in Columns)
            table.AddColumn(new TableColumn($"[bold]{Markup.Escape(column.Header)}[/]"));

        foreach (var item in items)
            table.AddRow(Columns.Select(c => Markup.Escape(Format(c.Property.GetValue(item), c.Column.Format))).ToArray());

        return table;
    }

    public static string Format(object? value, string? format) => value switch
    {
        null => "–",
        bool b => b ? "tak" : "nie",
        IFormattable f when format is not null => f.ToString(format, CultureInfo.CurrentCulture),
        _ => value.ToString() ?? string.Empty
    };

    private static (PropertyInfo, DisplayColumnAttribute)[] Discover()
    {
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var annotated = properties
            .Select(p => (Property: p, Column: p.GetCustomAttribute<DisplayColumnAttribute>(inherit: true)))
            .Where(x => x.Column is not null)
            .OrderBy(x => x.Column!.Order)
            .Select(x => (x.Property, x.Column!))
            .ToArray();

        // brak atrybutów: wszystkie proste właściwości w kolejności deklaracji
        return annotated.Length > 0
            ? annotated
            : properties
                .Where(p => p.PropertyType.IsPrimitive || p.PropertyType == typeof(string) || p.PropertyType == typeof(DateTime))
                .Select((p, i) => (p, new DisplayColumnAttribute(p.Name) { Order = i }))
                .ToArray();
    }
}
