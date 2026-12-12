using Hygrotherm.UI.ConsoleApp.Navigation;

namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>
/// Publiczne API kontrolera dla widoku. Zależność jest odwrócona: to widok czyta wejście użytkownika
/// i dostarcza je kontrolerowi, a kontroler odpowiada, rysując ramkę przez <see cref="Views.IView.WriteFrame"/>.
/// </summary>
public interface IController
{
    /// <summary>Fałsz po komendzie "exit": widok kończy wtedy swoją pętlę.</summary>
    bool IsRunning { get; }

    /// <summary>Tekst zachęty dla wpisywania komend, np. "[InMemory | budynek 1] > ".</summary>
    string Prompt { get; }

    /// <summary>Menu strzałkowe dla bieżącego kontekstu (null, gdy nie da się go zbudować; wtedy zostaje wpisywanie).</summary>
    Task<Menu?> GetMenuAsync(CancellationToken ct = default);

    /// <summary>
    /// Dostarcza jedną komendę (wpisaną albo wybraną z menu). Kontroler przechodzi
    /// Dispatch → Execute → RenderFrame i wraca do oczekiwania na kolejne wejście.
    /// </summary>
    Task SupplyInputAsync(string input, CancellationToken ct = default);
}
