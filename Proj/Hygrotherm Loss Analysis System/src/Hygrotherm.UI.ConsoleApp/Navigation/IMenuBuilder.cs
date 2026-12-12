using Hygrotherm.UI.ConsoleApp.Controllers;

namespace Hygrotherm.UI.ConsoleApp.Navigation;

/// <summary>Buduje menu odpowiednie dla bieżącego stanu sesji (brak bazy / budynek / pokój).</summary>
public interface IMenuBuilder
{
    Task<Menu> BuildAsync(ControllerContext context, CancellationToken ct = default);
}
