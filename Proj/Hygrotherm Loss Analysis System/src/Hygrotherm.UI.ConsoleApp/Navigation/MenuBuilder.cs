using Hygrotherm.DAL.Brokers;
using Hygrotherm.DTO.Navigation;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Navigation;

/// <summary>
/// Menu wybierane strzałkami. Każda pozycja to zwykła komenda tekstowa (np. "b 1", "analyze r 4 --mold"),
/// więc dalej działa cały mechanizm komend: Dispatch → Execute → RenderFrame.
/// </summary>
public class MenuBuilder(IManager manager)
{
    public async Task<Menu> BuildAsync(ControllerContext context, CancellationToken ct = default)
    {
        var buildings = manager.IsDbSet ? await BuildingsMenuAsync(ct) : null;

        if (context.LastBuilding is { } building && context.SelectedRoomId is { } roomId &&
            building.Rooms.FirstOrDefault(r => r.Id == roomId) is { } room)
        {
            // poziom pokoju: ← wraca do budynku
            return new Menu(room.Name,
            [
                MenuItem.Run("Skan drona: ten pokój", $"scan r {room.Id}", "Przelot drona i zapis do aktywnej bazy"),
                MenuItem.Open("Analiza pokoju", AnalysisMenu($"analyze r {room.Id}")),
                MenuItem.Open("Pokoje", RoomsMenu(context)),
                MenuItem.Run($"Wróć do budynku: {building.Name}", $"b {building.Id}"),
                MenuItem.Ask("Usuń ten pokój…", $"Wpisz \"tak\", aby usunąć pokój {room.Name} z pomiarami", $"rr {room.Id} {{0}}"),
                .. Common(buildings, atHome: false)
            ], Back(context));
        }

        if (context.LastBuilding is { } selected)
        {
            // poziom budynku: ← wraca do menu głównego
            return new Menu(selected.Name,
            [
                MenuItem.Open("Pokoje", RoomsMenu(context), $"{selected.Rooms.Count} pokoi"),
                MenuItem.Run("Skan drona: cały budynek", "scan", "Przelot nad wszystkimi pokojami"),
                MenuItem.Open("Analiza budynku", AnalysisMenu("analyze")),
                MenuItem.Ask("Usuń ten budynek…", $"Wpisz \"tak\", aby usunąć budynek {selected.Name} z pokojami i pomiarami", $"rb {selected.Id} {{0}}"),
                .. Common(buildings, atHome: false)
            ], Back(context));
        }

        return new Menu("Menu główne", Common(buildings, atHome: true), Back(context));
    }

    /// <summary>← / Esc na najwyższym poziomie zawsze cofa do poprzedniego ekranu (o ile jakiś był).</summary>
    private static string? Back(ControllerContext context) => context.CanGoBack ? MenuNavigator.BackCommand : null;

    private static List<MenuItem> Common(Menu? buildings, bool atHome)
    {
        var items = new List<MenuItem>();
        if (buildings is not null)
        {
            items.Add(MenuItem.Open("Budynki", buildings));
            items.Add(MenuItem.Open("Rankingi pokoi", RankingMenu()));
        }
        items.Add(MenuItem.Open("Baza danych", DatabaseMenu(), "Wybór: lokalna XOR zewnętrzna"));
        items.Add(MenuItem.Run("Pomoc: lista komend", "help"));
        items.Add(MenuItem.Ask("Wpisz komendę…", "Komenda", "{0}", "Skrót: klawisz :"));
        if (!atHome)
            items.Add(MenuItem.Run("Menu główne", MenuNavigator.HomeCommand, "Skrót: Home"));
        items.Add(MenuItem.Run("Wyjście", "exit"));
        return items;
    }

    private async Task<Menu> BuildingsMenuAsync(CancellationToken ct)
    {
        var buildings = await manager.ListBuildingsAsync(ct);
        return new Menu("Budynki",
        [
            .. buildings.Select(b => MenuItem.Run(b.Name, $"b {b.Id}", $"{b.Address}, pokoje: {b.RoomCount}")),
            MenuItem.Ask("+ Dodaj budynek…", "nazwa; adres; [kondygnacje]; [rok]; [pow. m²]", "ab {0}", "Pola rozdzielone średnikami")
        ]);
    }

    private static Menu RoomsMenu(ControllerContext context) => new("Pokoje",
        context.LastBuilding!.Rooms
            .Select(r => MenuItem.Run(r.Name, $"r {r.Id}", $"piętro {r.Floor}" + (r.LastTemperatureC is { } t ? $", {t:F1} °C" : "")))
            .Append(MenuItem.Ask("+ Dodaj pokój…", "nazwa; piętro; X m; Y m; [Z m]; [cel °C]", "ar {0}", "Pola rozdzielone średnikami"))
            .ToList());

    private static Menu AnalysisMenu(string command) => new("Analiza",
    [
        MenuItem.Run("Podstawowa", $"{command} --stats --extremes", "Statystyki i skrajne punkty"),
        MenuItem.Run("Wykresy", $"{command} --charts"),
        MenuItem.Run("Ryzyko pleśni", $"{command} --mold"),
        MenuItem.Run("Straty ciepła i zalecenia", $"{command} --loss"),
        MenuItem.Run("Pełna", $"{command} --all", "Wszystkie sekcje")
    ]);

    private static Menu RankingMenu() => new("Rankingi",
    [
        MenuItem.Run("Najcieplejsze pokoje", "hottest"),
        MenuItem.Run("Najzimniejsze pokoje", "coldest"),
        MenuItem.Run("Najsuchsze pokoje", "driest"),
        MenuItem.Run("Najwilgotniejsze pokoje", "wettest")
    ]);

    private static Menu DatabaseMenu() => new("Baza danych",
    [
        MenuItem.Run("SQLite (plik)", "db sqlite", LocalDbBroker.DefaultFile),
        MenuItem.Ask("SQLite: inny plik…", "Nazwa pliku", "db sqlite {0}"),
        MenuItem.Run("W pamięci", "db memory", "Dane znikają po zamknięciu"),
        MenuItem.Ask("Zewnętrzna…", "Adres URL", "db external {0}", "Jeszcze niezaimplementowana")
    ]);
}
