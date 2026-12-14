using Hygrotherm.DTO.Navigation;
namespace Hygrotherm.UI.ConsoleApp.Navigation;

/// <summary>
/// Logika poruszania się po menu, oddzielona od konsoli (łatwa do testowania):
/// ↑ ↓ wybór, → / Enter otwórz lub wykonaj, ← / Esc / Backspace wróć do poprzedniego okna
/// (najpierw zamyka podmenu, potem cofa do poprzedniego ekranu), Home menu główne, ":" lub "/" wpisanie komendy.
/// </summary>
public class MenuNavigator
{
    public const string HomeCommand = "home";
    public const string BackCommand = "back";

    private readonly Stack<(Menu Menu, int Selected)> _parents = new();
    private readonly List<string> _labelPath = [];

    public MenuNavigator(Menu root) => Current = root;

    public Menu Current { get; private set; }
    public int Selected { get; private set; }
    public MenuItem? SelectedItem => Current.Items.Count > 0 ? Current.Items[Selected] : null;

    /// <summary>Etykiety otwartych podmenu od korzenia (do odtworzenia miejsca po przebudowaniu menu).</summary>
    public IReadOnlyList<string> LabelPath => _labelPath;

    /// <summary>
    /// Odtwarza miejsce w nowo zbudowanym menu: otwiera kolejno podmenu o tych etykietach
    /// i zaznacza pozycję o etykiecie <paramref name="selectedLabel"/>. Czego nie ma, to pomija.
    /// </summary>
    public void Restore(IEnumerable<string> labelPath, string? selectedLabel)
    {
        foreach (var label in labelPath)
        {
            var index = IndexOf(label, submenuOnly: true);
            if (index < 0)
                break;
            Selected = index;
            Activate();
        }

        if (selectedLabel is not null)
            Selected = Math.Max(0, IndexOf(selectedLabel, submenuOnly: false));
    }

    private int IndexOf(string label, bool submenuOnly)
    {
        for (var i = 0; i < Current.Items.Count; i++)
            if (Current.Items[i].Label == label && (!submenuOnly || Current.Items[i].IsSubmenu))
                return i;
        return -1;
    }

    /// <summary>Tytuły od korzenia do bieżącego poziomu.</summary>
    public IReadOnlyList<string> Path => _parents.Reverse().Select(p => p.Menu.Title).Append(Current.Title).ToList();

    public NavigationResult Handle(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                return Move(-1);
            case ConsoleKey.DownArrow:
                return Move(+1);
            case ConsoleKey.RightArrow:
            case ConsoleKey.Enter:
                return Activate();
            case ConsoleKey.LeftArrow:
            case ConsoleKey.Escape:
            case ConsoleKey.Backspace:
                return Back();
            case ConsoleKey.Home:
                return NavigationResult.Execute(HomeCommand);
        }

        return key.KeyChar is ':' or '/' ? NavigationResult.FreeText : NavigationResult.Ignored;
    }

    private NavigationResult Move(int delta)
    {
        if (Current.Items.Count == 0)
            return NavigationResult.Ignored;

        Selected = (Selected + delta + Current.Items.Count) % Current.Items.Count;   // zawijanie
        return NavigationResult.Redraw;
    }

    private NavigationResult Activate()
    {
        var item = SelectedItem;
        if (item is null)
            return NavigationResult.Ignored;

        if (item.Submenu is { } submenu)
        {
            _parents.Push((Current, Selected));
            _labelPath.Add(item.Label);
            Current = submenu;
            Selected = 0;
            return NavigationResult.Redraw;
        }

        if (item.NeedsInput)
            return NavigationResult.NeedInput(item);

        return item.Command is { } command ? NavigationResult.Execute(command) : NavigationResult.Ignored;
    }

    private NavigationResult Back()
    {
        if (_parents.Count > 0)
        {
            (Current, Selected) = _parents.Pop();
            _labelPath.RemoveAt(_labelPath.Count - 1);
            return NavigationResult.Redraw;
        }

        return Current.BackCommand is { } back ? NavigationResult.Execute(back) : NavigationResult.Ignored;
    }

    /// <summary>Komenda dla pozycji wymagającej tekstu, np. "db external {0}" + adres.</summary>
    public static string? Complete(MenuItem item, string input) =>
        string.IsNullOrWhiteSpace(input) ? null : string.Format(item.Command ?? "{0}", input.Trim());
}
