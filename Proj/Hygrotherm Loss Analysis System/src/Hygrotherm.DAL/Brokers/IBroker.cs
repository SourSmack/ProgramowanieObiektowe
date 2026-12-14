namespace Hygrotherm.DAL.Brokers;

/// <summary>Wspólny kontrakt każdego brokera: dron, lokalna baza, zewnętrzna baza.</summary>
public interface IBroker : IDisposable
{
    /// <summary>Źródło obsługiwane przez brokera; DataManager wybiera po nim brokera z listy.</summary>
    DataManager.DataSourceOptions Source { get; }
    bool IsConnected { get; }
    Task<bool> ConnectAsync(string? target = null, CancellationToken ct = default);
}
