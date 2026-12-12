using Hygrotherm.DAL.Options;

namespace Hygrotherm.DAL.Interfaces;

/// <summary>Wspólny kontrakt każdego brokera danych: bazy i drona.</summary>
public interface IDataBroker : IDisposable
{
    bool IsConnected { get; }
    Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default);
}
