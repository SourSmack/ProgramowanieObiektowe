using Hygrotherm.UI.ConsoleApp.Commands;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Hygrotherm.UI.ConsoleApp.Frames;
using Hygrotherm.UI.ConsoleApp.Navigation;
using Hygrotherm.UI.ConsoleApp.Views;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hygrotherm.UI.ConsoleApp;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddHygrothermConsoleUi(this IServiceCollection services)
    {
        services.AddSingleton(AnsiConsole.Console);
        services.AddSingleton<IView, ConsoleView>();
        services.AddSingleton<IFrameGenerator, SpectreFrameGenerator>();
        services.AddSingleton<IMenuBuilder, MenuBuilder>();
        services.AddSingleton(sp => new CommandRegistry().DiscoverFrom(typeof(Controller).Assembly, sp));
        services.AddSingleton<Controller>();
        return services;
    }
}
