using Hygrotherm.DTO.Navigation;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Navigation;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Views;

public class ConsoleView(IAnsiConsole console) : IView
{
    private const string KeysHint = "↑↓ wybór · →/Enter otwórz · ←/Esc poprzednie okno · Home menu główne · : wpisz komendę";

    // miejsce w menu z poprzedniego wyboru: po wykonaniu opcji zostajemy w tym samym (pod)menu
    private IReadOnlyList<string> _lastPath = [];
    private string? _lastSelected;

    public void WriteFrame(IRenderable frame) => console.Write(frame);

    /// <summary>Pętla wejścia: widok czyta użytkownika i przekazuje komendy kontrolerowi przez jego API.</summary>
    public async Task RunAsync(IController controller, CancellationToken ct = default)
    {
        while (controller.IsRunning && !ct.IsCancellationRequested)
        {
            var menu = await controller.GetMenuAsync(ct);
            var input = ReadInput(controller.Prompt, menu);
            await controller.SupplyInputAsync(input, ct);
        }
    }

    private string ReadInput(string prompt, Menu? menu)
    {
        // strzałki wymagają prawdziwego terminala; przy wejściu z pliku/potoku czytamy linie tekstu
        if (menu is null || Console.IsInputRedirected)
            return ReadLine(prompt);

        console.WriteLine();
        var navigator = new MenuNavigator(menu);
        navigator.Restore(_lastPath, _lastSelected);
        while (true)
        {
            var result = Navigate(navigator);
            Remember(navigator, result);
            switch (result.Kind)
            {
                case NavigationResultKind.Execute:
                    return result.Command!;

                case NavigationResultKind.NeedInput when result.Item is { } item:
                    if (NavigatorInput(item.InputPrompt!) is { } text && MenuNavigator.Complete(item, text) is { } command)
                        return command;
                    break;   // puste pole = anuluj i wróć do menu w tym samym miejscu

                case NavigationResultKind.FreeText:
                    if (NavigatorInput("Komenda") is { Length: > 0 } typed)
                        return typed;
                    break;
            }
        }
    }

    private void Remember(MenuNavigator navigator, NavigationResult result)
    {
        // "home" (klawisz Home lub pozycja "Menu główne") zaczyna od początku menu
        if (result is { Kind: NavigationResultKind.Execute, Command: MenuNavigator.HomeCommand })
        {
            _lastPath = [];
            _lastSelected = null;
            return;
        }

        _lastPath = navigator.LabelPath.ToList();
        _lastSelected = navigator.SelectedItem?.Label;
    }

    public void Clear()
    {
        if (!Console.IsOutputRedirected)
            console.Clear();
        else
            console.Write(new Rule().RuleStyle("grey"));
    }

    /// <summary>Pętla klawiszy wewnątrz Live: menu przerysowuje się w miejscu, bez przewijania ekranu.</summary>
    private NavigationResult Navigate(MenuNavigator navigator)
    {
        NavigationResult result = NavigationResult.Ignored;
        console.Live(Render(navigator))
            .AutoClear(true)
            .Overflow(VerticalOverflow.Ellipsis)
            .Start(live =>
            {
                // Live rysuje się sam dopiero z wątku w tle; Console.ReadKey potrafi go zablokować,
                // więc pierwszy obraz menu wysyłamy od razu, zanim zaczniemy czekać na klawisz.
                live.Refresh();

                while (true)
                {
                    result = navigator.Handle(Console.ReadKey(intercept: true));
                    if (result.Kind is NavigationResultKind.Execute or NavigationResultKind.NeedInput or NavigationResultKind.FreeText)
                        return;

                    live.UpdateTarget(Render(navigator));
                    live.Refresh();
                }
            });
        return result;
    }

    private string? NavigatorInput(string label) =>
        console.Prompt(new TextPrompt<string>($"[teal]{Markup.Escape(label)}[/] [grey](puste = anuluj)[/]:").AllowEmpty()).Trim();

    private string ReadLine(string prompt)
    {
        console.WriteLine();
        console.Markup($"[grey]{Markup.Escape(prompt)}[/]");
        // koniec strumienia wejścia (np. Ctrl+D lub plik na stdin) traktujemy jak "exit"
        return Console.ReadLine() ?? "exit";
    }

    private static IRenderable Render(MenuNavigator navigator)
    {
        var lines = new List<IRenderable>();
        for (var i = 0; i < navigator.Current.Items.Count; i++)
        {
            var item = navigator.Current.Items[i];
            var marker = item.IsSubmenu ? " ▸" : item.NeedsInput ? " …" : string.Empty;
            var label = Markup.Escape(item.Label.TrimEnd('…') + marker);
            var description = item.Description is { } d ? $"  [grey]{Markup.Escape(d)}[/]" : string.Empty;

            lines.Add(i == navigator.Selected
                ? new Markup($"[black on teal] ❯ {label} [/]{description}")
                : new Markup($"   {label}"));
        }

        if (lines.Count == 0)
            lines.Add(new Markup("[grey]   (pusto)[/]"));

        lines.Add(new Markup($"\n[grey]{KeysHint}[/]"));

        return new Panel(new Rows(lines))
            .Header($"[bold]{Markup.Escape(string.Join(" › ", navigator.Path))}[/]")
            .BorderColor(Color.Teal);
    }
}
