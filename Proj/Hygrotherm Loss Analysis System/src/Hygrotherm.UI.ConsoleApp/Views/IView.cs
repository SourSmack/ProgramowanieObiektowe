using Hygrotherm.UI.ConsoleApp.Controllers;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Views;

/// <summary>
/// Widok. Wyjście: kontroler każe narysować ramkę (<see cref="WriteFrame"/>).
/// Wejście: widok sam czyta użytkownika i dostarcza komendy przez API kontrolera (<see cref="IController"/>).
/// </summary>
public interface IView
{
    void WriteFrame(IRenderable frame);

    void Clear();

    /// <summary>
    /// Pętla wejścia: menu z <see cref="IController.GetMenuAsync"/>, wybór użytkownika,
    /// <see cref="IController.SupplyInputAsync"/>, aż <see cref="IController.IsRunning"/> będzie fałszem.
    /// </summary>
    Task RunAsync(IController controller, CancellationToken ct = default);
}
