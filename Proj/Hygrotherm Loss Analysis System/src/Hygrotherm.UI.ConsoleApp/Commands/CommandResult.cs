using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Commands;

/// <summary>Wynik komendy: którą ramkę pokazać, albo czy zakończyć pętlę.</summary>
public record CommandResult(FrameKind Frame, object? Model = null, bool Exit = false, bool FromHistory = false)
{
    /// <summary>Ponowne pokazanie ekranu z historii (cofnięcie): nie trafia drugi raz na stos.</summary>
    public static CommandResult Restore(FrameKind frame, object? model) => new(frame, model, FromHistory: true);
    public static CommandResult Show(FrameKind frame, object? model = null) => new(frame, model);
    public static CommandResult Quit() => new(FrameKind.Default, Exit: true);
    public static CommandResult Usage(string usage) => new(FrameKind.IncorrectInput, $"Użycie: {usage}");
}
