using Hygrotherm.DAL;
using Hygrotherm.DAL.Brokers;
using Hygrotherm.Logic;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.Tests.Infrastructure;

/// <summary>Kontener DI z bazą SQLite ":memory:" (każdy test dostaje własną, nazwaną bazę).</summary>
public static class TestData
{
    public static async Task<(ServiceProvider Provider, IManager Manager)> ConnectedAsync(int seedDays = 1)
    {
        var provider = new ServiceCollection().AddHygrothermCore(seedDays).BuildServiceProvider();
        var manager = provider.GetRequiredService<IManager>();
        var ok = await manager.ConnectAsync(DataManager.DataSourceOptions.LocalDb,
            LocalDbBroker.MemoryPrefix + "test-" + Guid.NewGuid().ToString("N"));
        Assert.True(ok);
        return (provider, manager);
    }
}
