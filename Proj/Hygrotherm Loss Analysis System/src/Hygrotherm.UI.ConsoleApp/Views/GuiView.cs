using Hygrotherm.UI.ConsoleApp.Controllers;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Views;

/// <summary>Miejsce na przyszły widok graficzny (XOR z ConsoleView). Kontroler nie wymaga zmian.</summary>
public class GuiView : IView
{
    private const string Message = "Widok GUI nie jest jeszcze zaimplementowany.";

    public void WriteFrame(IRenderable frame) => throw new NotSupportedException(Message);
    public Task RunAsync(IController controller, CancellationToken ct = default) => throw new NotSupportedException(Message);
    public void Clear() => throw new NotSupportedException(Message);
}
