namespace Hygrotherm.UI.ConsoleApp.Navigation;

/// <summary>Poziom menu wybieranego strzałkami.</summary>
/// <param name="Title">Nagłówek (pokazywany w ścieżce, np. "Menu › Budynki").</param>
/// <param name="Items">Pozycje menu.</param>
/// <param name="BackCommand">Komenda wykonywana przez ← / Esc na najwyższym poziomie ("back": poprzedni ekran); null, gdy nie ma dokąd wrócić.</param>
public sealed record Menu(string Title, IReadOnlyList<MenuItem> Items, string? BackCommand = null);

/// <summary>
/// Pozycja menu. Dokładnie jedno z: <see cref="Command"/> (wykonaj), <see cref="Submenu"/> (otwórz)
/// albo <see cref="InputPrompt"/> (dopytaj o tekst i wstaw go w miejsce {0} w <see cref="Command"/>).
/// </summary>
public sealed record MenuItem(
    string Label,
    string? Command = null,
    Menu? Submenu = null,
    string? InputPrompt = null,
    string? Description = null)
{
    public static MenuItem Run(string label, string command, string? description = null) => new(label, command, Description: description);
    public static MenuItem Open(string label, Menu submenu, string? description = null) => new(label, Submenu: submenu, Description: description);
    public static MenuItem Ask(string label, string prompt, string commandFormat, string? description = null) =>
        new(label, commandFormat, InputPrompt: prompt, Description: description);

    public bool IsSubmenu => Submenu is not null;
    public bool NeedsInput => InputPrompt is not null;
}
