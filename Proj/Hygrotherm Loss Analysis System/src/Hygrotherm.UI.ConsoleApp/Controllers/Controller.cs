using Hygrotherm.DTO.Frames;
using Hygrotherm.DTO.Navigation;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp.Commands;
using Hygrotherm.UI.ConsoleApp.Frames;
using Hygrotherm.UI.ConsoleApp.Navigation;
using Hygrotherm.UI.ConsoleApp.Views;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>
/// Maszyna stanów z diagramu ControllerStateMachine:
/// ReadInput → Dispatch → Execute → RenderFrame → ReadInput. Kończy ją tylko komenda "exit".
/// W stanie ReadInput kontroler nie czyta sam: czeka, aż widok wywoła <see cref="SupplyInputAsync"/>.
/// </summary>
public class Controller(IView view, IFrameGenerator frames, CommandRegistry commands, IManager manager, MenuBuilder menus)
    : IController
{
    /// <summary>Stany z diagramu ControllerStateMachine.</summary>
    public enum ControllerState
    {
        Default,
        ReadInput,
        Dispatch,
        Execute,
        RenderFrame,
        Exiting
    }

    private readonly ControllerContext _ctx = new();

    public ControllerState State { get; private set; } = ControllerState.Default;
    public ControllerContext Context => _ctx;

    public bool IsRunning => State != ControllerState.Exiting;

    public string Prompt
    {
        get
        {
            var db = manager.ActiveSource?.ToString() ?? "brak bazy";
            var building = _ctx.LastBuilding is { } b ? $" | budynek {b.Id}" : string.Empty;
            return $"[{db}{building}] > ";
        }
    }

    /// <summary>
    /// Uruchomienie aplikacji: ekran startowy, komendy z argumentów wywołania,
    /// a potem sterowanie przejmuje widok (jego pętla wejścia woła <see cref="SupplyInputAsync"/>).
    /// </summary>
    public async Task RunAsync(IEnumerable<string>? startupInput = null, CancellationToken ct = default)
    {
        await StartAsync(ct);
        foreach (var line in startupInput ?? [])
        {
            if (!IsRunning)
                return;
            await SupplyInputAsync(line, ct);
        }

        if (IsRunning)
            await view.RunAsync(this, ct);
    }

    /// <summary>Stan Default: ekran startowy, potem oczekiwanie na wejście (ReadInput).</summary>
    public Task StartAsync(CancellationToken ct = default)
    {
        State = ControllerState.Default;
        return RunUntilInputNeededAsync(ct);
    }

    public async Task SupplyInputAsync(string input, CancellationToken ct = default)
    {
        if (State != ControllerState.ReadInput)
            throw new InvalidOperationException($"Kontroler nie czeka na wejście (stan {State}).");

        _ctx.ReadBuffer = (input ?? string.Empty).Trim();
        if (_ctx.ReadBuffer.Length == 0)
            return;   // pusty bufor: zostajemy w ReadInput

        State = ControllerState.Dispatch;
        await RunUntilInputNeededAsync(ct);
    }

    /// <summary>Menu strzałkowe dla bieżącego kontekstu. Gdy się nie uda (np. błąd bazy), zostaje wpisywanie komend.</summary>
    public async Task<Menu?> GetMenuAsync(CancellationToken ct = default)
    {
        try
        {
            return await menus.BuildAsync(_ctx, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }

    /// <summary>Przechodzi kolejne stany, aż trzeba poczekać na użytkownika albo nastąpi wyjście.</summary>
    private async Task RunUntilInputNeededAsync(CancellationToken ct)
    {
        while (State is not (ControllerState.ReadInput or ControllerState.Exiting))
        {
            ct.ThrowIfCancellationRequested();
            State = await StepAsync(ct);
        }
    }

    private async Task<ControllerState> StepAsync(CancellationToken ct)
    {
        switch (State)
        {
            case ControllerState.Default:
                _ctx.SetFrame(FrameKind.Default);
                return Render();

            case ControllerState.ReadInput:
                return ControllerState.ReadInput;   // wejście dostarcza widok przez SupplyInputAsync

            case ControllerState.Dispatch:
                return Dispatch();

            case ControllerState.Execute:
                return await ExecuteAsync(ct);

            case ControllerState.RenderFrame:
                return Render();

            default:
                return ControllerState.Exiting;
        }
    }

    private ControllerState Dispatch()
    {
        if (!commands.TryResolve(_ctx.ReadBuffer, out var resolved))
        {
            _ctx.SetFrame(FrameKind.IncorrectInput, _ctx.ReadBuffer);
            return ControllerState.RenderFrame;
        }

        if (resolved.Attribute.RequiresDb && !manager.IsDbSet)
        {
            _ctx.SetFrame(FrameKind.NoDbSet);
            return ControllerState.RenderFrame;
        }

        _ctx.PendingCommand = resolved;
        return ControllerState.Execute;
    }

    private async Task<ControllerState> ExecuteAsync(CancellationToken ct)
    {
        var resolved = _ctx.PendingCommand!;
        _ctx.PendingCommand = null;

        CommandRegistry.CommandResult result;
        try
        {
            result = await resolved.Command.ExecuteAsync(resolved.Invocation, _ctx, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            result = CommandRegistry.CommandResult.Show(FrameKind.Error, ex.Message);
        }

        if (result.Exit)
            return ControllerState.Exiting;

        _ctx.SetFrame(result.Frame, result.Model, result.FromHistory);
        return ControllerState.RenderFrame;
    }

    /// <summary>Ramki nakładane na poprzedni ekran zamiast go zastępować.</summary>
    private static bool IsOverlay(FrameKind kind) => kind == FrameKind.IncorrectInput;

    /// <summary>Komunikaty: pokazywane w miejsce ekranu, ale nie trafiają do historii cofania.</summary>
    private static bool IsMessage(FrameKind kind) => kind is
        FrameKind.Connected or FrameKind.BuildingNotFound or FrameKind.RoomNotFound or
        FrameKind.NoDbSet or FrameKind.NoBuildingChosen or FrameKind.Error;

    private ControllerState Render()
    {
        IRenderable frame;
        if (IsOverlay(_ctx.PendingFrame))
        {
            // błędne polecenie: poprzedni ekran zostaje, a komunikat pojawia się pod nim, tuż nad promptem
            var (previousKind, previousModel) = _ctx.PreviousFrame;
            var previous = frames.Generate(previousKind, previousModel);
            frame = new Rows(previous, frames.Generate(_ctx.PendingFrame, _ctx.PendingModel));
        }
        else
        {
            frame = frames.Generate(_ctx.PendingFrame, _ctx.PendingModel);
            _ctx.PreviousFrame = (_ctx.PendingFrame, _ctx.PendingModel);

            if (IsMessage(_ctx.PendingFrame))
                _ctx.ShowingMessage = true;
            else if (!_ctx.PendingFromHistory)
                _ctx.NavigateTo(_ctx.PendingFrame, _ctx.PendingModel);
        }

        view.Clear();
        view.WriteFrame(frame);
        return ControllerState.ReadInput;
    }
}
