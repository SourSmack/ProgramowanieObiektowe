using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Frames;
using Hygrotherm.DTO.Statistics;
using Hygrotherm.UI.ConsoleApp.Commands;
using Hygrotherm.UI.ConsoleApp.Extensions;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Frames;

/// <summary>Tworzy ramki ekranu (odpowiednik JSONFrameGenerator ze szkicu).</summary>
public class SpectreFrameGenerator : IFrameGenerator
{
    public IRenderable Generate(FrameKind kind, object? model = null) => (kind, model) switch
    {
        (FrameKind.Default, _) => Welcome(),
        (FrameKind.Help, IReadOnlyList<CommandRegistry.Descriptor> commands) => new Rows(Controls(), commands.ToTable("Komendy (do wpisania po klawiszu :)")),
        (FrameKind.BuildingList, IReadOnlyList<Building> buildings) => buildings.ToTable("Budynki"),
        (FrameKind.Building, Building building) => Building(building),
        (FrameKind.Room, Room room) => Room(room),
        (FrameKind.ScanResult, IReadOnlyList<ScanSession> scans) => ScanResult(scans),
        (FrameKind.Analysis, AnalysisReport report) => Analysis(report),
        (FrameKind.Ranking, RankingFrameModel ranking) => ranking.Rows.ToTable(RankingTitle(ranking.Kind)),
        (FrameKind.Connected, var source) =>
            Message($"Połączono z bazą [bold]{Markup.Escape(source?.ToString() ?? "")}[/]. Wybierz [bold]Budynki[/] w menu poniżej.", Color.Green, "Baza danych"),
        (FrameKind.BuildingNotFound, var id) => Message($"Nie znaleziono budynku [bold]{id}[/].", Color.Yellow, "Brak budynku"),
        (FrameKind.RoomNotFound, var id) => Message($"Nie znaleziono pokoju [bold]{id}[/] w wybranym budynku.", Color.Yellow, "Brak pokoju"),
        (FrameKind.NoDbSet, _) => Message("Nie wybrano bazy danych. Wybierz [bold]Baza danych[/] w menu.", Color.Yellow, "Brak bazy"),
        (FrameKind.NoBuildingChosen, _) => Message("Najpierw wybierz budynek: [bold]Budynki[/] w menu.", Color.Yellow, "Brak budynku"),
        (FrameKind.IncorrectInput, var text) => Message($"Nie rozumiem: [bold]{Markup.Escape(text?.ToString() ?? "")}[/]. Wpisz [bold]help[/].", Color.Red, "Błędne polecenie"),
        (FrameKind.Error, var text) => Message(Markup.Escape(text?.ToString() ?? "Nieznany błąd."), Color.Red, "Błąd"),
        _ => Message($"Brak szablonu dla ramki {kind}.", Color.Red, "Błąd")
    };

    private static IRenderable Welcome() => new Rows(
        new FigletText("Hygrotherm").Color(Color.Teal),
        new Markup("[grey]System analizy wilgotności i temperatury budynków na podstawie skanów drona.[/]\n"),
        new Markup("Zacznij od [bold]Baza danych[/] w menu poniżej, potem wybierz budynek.\n"),
        Controls());

    private static IRenderable Controls()
    {
        var grid = new Grid().AddColumn(new GridColumn().NoWrap()).AddColumn();
        grid.AddRow("[bold]↑ ↓[/]", "wybór pozycji");
        grid.AddRow("[bold]→[/] / [bold]Enter[/]", "otwórz podmenu albo wykonaj");
        grid.AddRow("[bold]←[/] / [bold]Esc[/]", "poprzednie okno: zamyka podmenu, a potem cofa do poprzedniego ekranu");
        grid.AddRow("[bold]Home[/]", "menu główne");
        grid.AddRow("[bold]:[/]", "wpisz komendę ręcznie (np. [bold]b 1 r 4[/], [bold]analyze --all[/]); lista: [bold]help[/]");
        return new Panel(grid).Header("[bold]Sterowanie[/]").BorderColor(Color.Grey);
    }

    private static IRenderable Building(Building b)
    {
        var info = new Grid().AddColumn().AddColumn();
        info.AddRow("[grey]Adres[/]", Markup.Escape(b.Address));
        info.AddRow("[grey]Położenie[/]", b.Location.ToString());
        info.AddRow("[grey]Rok budowy[/]", b.YearBuilt.ToString());
        info.AddRow("[grey]Kondygnacje[/]", b.Floors.ToString());
        info.AddRow("[grey]Pow. ogrzewana[/]", $"{b.HeatedAreaM2:F0} m²");
        info.AddRow("[grey]Śr. temperatura[/]", b.CurrentAvgTemperature is { } t ? $"{t:F1} °C" : "–");
        info.AddRow("[grey]Śr. wilgotność[/]", b.CurrentAvgHumidity.HumidityMarkup());

        return new Rows(
            new Panel(info).Header($"[bold]{Markup.Escape(b.Name)}[/]").BorderColor(Color.Teal),
            b.Rooms.ToTable("Pokoje (ostatni przelot drona)"),
            new Markup("[grey]W menu poniżej: [bold]Pokoje[/], [bold]Skan drona[/], [bold]Analiza budynku[/].[/]"));
    }

    private static IRenderable Room(Room room)
    {
        var info = new Grid().AddColumn().AddColumn();
        info.AddRow("[grey]Budynek[/]", Markup.Escape(room.Building?.Name ?? $"{room.BuildingId}"));
        info.AddRow("[grey]Piętro[/]", room.Floor.ToString());
        info.AddRow("[grey]Wymiary[/]", $"{room.Bounds.SizeX:F1} × {room.Bounds.SizeY:F1} × {room.Bounds.SizeZ:F1} m");
        info.AddRow("[grey]Temperatura docelowa[/]", $"{room.TargetTemperatureC:F1} °C");
        info.AddRow("[grey]Ostatni skan[/]", room.LastScanAt?.ToString("yyyy-MM-dd HH:mm") ?? "–");
        info.AddRow("[grey]Śr. temperatura[/]", room.LastTemperatureC is { } t ? $"{t:F1} °C" : "–");
        info.AddRow("[grey]Śr. wilgotność[/]", room.LastHumidity.HumidityMarkup());

        var latest = room.LatestScan?.Measurements.ToList() ?? [];
        var coldest = latest.OrderBy(m => m.TemperatureC).Take(5).ToList();

        return new Rows(
            new Panel(info).Header($"[bold]{Markup.Escape(room.Name)}[/]").BorderColor(Color.Teal),
            new Panel(latest.Select(m => m.Sample).ToList().ToHeatmap()).Header("Mapa cieplna (ostatni skan)").BorderColor(Color.Grey),
            coldest.ToTable("Najzimniejsze punkty"));
    }

    private static IRenderable ScanResult(IReadOnlyList<ScanSession> scans) => new Rows(
        scans.ToTable("Przelot drona zapisany w bazie"),
        new Markup($"[green]Zapisano pomiarów: {scans.Sum(s => s.PointCount)} (pokoje: {scans.Count}).[/]"));

    private static IRenderable Analysis(AnalysisReport report)
    {
        var parts = new List<IRenderable>
        {
            new Rule($"[bold]Analiza: {Markup.Escape(report.BuildingName)}[/]").RuleStyle("teal"),
            new Markup($"[grey]Sekcje: {report.Request.Parts}. Pomiarów: {report.SampleCount}. Wygenerowano: {report.GeneratedAt:HH:mm:ss}.[/]")
        };

        if (report.SampleCount == 0)
        {
            parts.Add(new Markup("[yellow]Brak pomiarów w wybranym zakresie. Wybierz „Skan drona” w menu.[/]"));
            return new Rows(parts);
        }

        if (report.Statistics is { } stats)
        {
            parts.Add(new Markup($"\n[bold]Statystyki[/]  mediana {stats.MedianTemperatureC:F1} °C, odchylenie {stats.TemperatureStdDev:F2} K, mediana RH {stats.MedianHumidity:F0}%"));
            parts.Add(stats.PerRoom.ToTable("Pokoje"));
            parts.Add(stats.PerFloor.ToTable("Piętra"));
        }

        if (report.Extremes is { } ex)
            parts.Add(new[] { ex.Hottest, ex.Coldest, ex.Driest, ex.Wettest }.ToTable("Skrajne punkty: najcieplej, najzimniej, najsuszej, najwilgotniej"));

        if (report.Charts is { } charts)
            parts.AddRange(charts.Series.Select(s => (IRenderable)new Padder(s.ToBarChart(), new Padding(0, 1, 0, 0))));

        if (report.MoldRisk is { } mold)
        {
            parts.Add(new Markup($"\n[bold]Ryzyko pleśni[/]  ryzykowne pomiary: {mold.RiskySampleCount} z {mold.TotalSampleCount}"));
            parts.Add(mold.RiskyRooms.Count > 0
                ? mold.RiskyRooms.ToTable("Pokoje zagrożone")
                : new Markup("[green]Żaden pokój nie przekracza progu ryzyka.[/]"));
        }

        if (report.Losses is { } loss)
        {
            parts.Add(loss.PerRoom.ToTable("Szacowane straty ciepła (model uproszczony)"));
            parts.Add(new Panel(new Markup(
                    $"Strata: [bold]{loss.EstimatedAnnualLossKWh:F0} kWh/rok[/], koszt: [bold]{loss.EstimatedAnnualCostPln:F0} zł/rok[/]\n" +
                    $"Potencjalna oszczędność po naprawach: [green bold]{loss.PotentialSavingsPln:F0} zł/rok[/]"))
                .Header("Straty i zyski").BorderColor(Color.Orange1));
        }

        if (report.Recommendations.Count > 0)
            parts.Add(new Panel(new Rows(report.Recommendations.Select(r => new Markup($"• {Markup.Escape(r)}"))))
                .Header("Zalecenia").BorderColor(Color.Green));

        return new Rows(parts);
    }

    private static string RankingTitle(RankingKind kind) => kind switch
    {
        RankingKind.Hottest => "Najcieplejsze pokoje",
        RankingKind.Coldest => "Najzimniejsze pokoje",
        RankingKind.Driest => "Najsuchsze pokoje",
        RankingKind.Wettest => "Najwilgotniejsze pokoje",
        _ => kind.ToString()
    };

    private static IRenderable Message(string markup, Color color, string header) =>
        new Panel(new Markup(markup)).Header($"[bold]{header}[/]").BorderColor(color);
}
