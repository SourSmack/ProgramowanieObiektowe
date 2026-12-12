using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;

namespace Hygrotherm.DAL.Brokers;

/// <summary>Wspólna logika połączenia dla wszystkich brokerów (wzorzec Template Method).</summary>
public abstract class DataBrokerBase : IDataBroker
{
    public bool IsConnected { get; protected set; }

    public async Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default)
    {
        IsConnected = false;
        IsConnected = await OnConnectAsync(options, ct);
        return IsConnected;
    }

    protected abstract Task<bool> OnConnectAsync(DataSourceOptions options, CancellationToken ct);

    protected void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException($"{GetType().Name}: brak połączenia ze źródłem danych.");
    }

    public virtual void Dispose() => GC.SuppressFinalize(this);
}
