using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp;
using Hygrotherm.UI.ConsoleApp.Commands;
using Hygrotherm.UI.ConsoleApp.Commands.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.Tests.UI;

public class CommandRegistryTests
{
    [Theory]
    [InlineData("hottest 3", typeof(RankCommand))]
    [InlineData("ab Dom; ul. Polna 1", typeof(EditBuildingsCommand))]
    [InlineData("rr 2 tak", typeof(EditRoomsCommand))]
    [InlineData("db memory", typeof(ConnectCommand))]
    [InlineData("<", typeof(BackCommand))]
    public void Resolves_CommandsByReflection(string input, Type expected)
    {
        using var provider = new ServiceCollection().AddHygrothermCore(0).AddHygrothermConsoleUi().BuildServiceProvider();
        var registry = provider.GetRequiredService<CommandRegistry>();

        Assert.True(registry.TryResolve(input, out var resolved));
        Assert.IsType(expected, resolved.Command);
        Assert.False(registry.TryResolve("nieznana", out _));
    }
}
