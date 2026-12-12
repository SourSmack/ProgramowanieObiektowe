namespace Hygrotherm.UI.ConsoleApp.Navigation;

public enum NavigationResultKind
{
    /// <summary>Zmiana zaznaczenia lub poziomu: trzeba przerysować menu.</summary>
    Redraw,
    /// <summary>Klawisz bez znaczenia.</summary>
    Ignored,
    /// <summary>Gotowa komenda do wykonania.</summary>
    Execute,
    /// <summary>Wybrana pozycja wymaga wpisania tekstu.</summary>
    NeedInput,
    /// <summary>Użytkownik chce wpisać komendę ręcznie.</summary>
    FreeText
}

public sealed record NavigationResult(NavigationResultKind Kind, string? Command = null, MenuItem? Item = null)
{
    public static readonly NavigationResult Redraw = new(NavigationResultKind.Redraw);
    public static readonly NavigationResult Ignored = new(NavigationResultKind.Ignored);
    public static readonly NavigationResult FreeText = new(NavigationResultKind.FreeText);
    public static NavigationResult Execute(string command) => new(NavigationResultKind.Execute, command);
    public static NavigationResult NeedInput(MenuItem item) => new(NavigationResultKind.NeedInput, Item: item);
}
