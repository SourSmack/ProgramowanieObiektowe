using Hygrotherm.DTO.Entities;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Baza danych budynków. Implementacje są wymienne (XOR): lokalna albo zewnętrzna.
/// Wspólna logika połączenia (wzorzec Template Method) i API fetch / store.
/// </summary>
public abstract class DbBroker : IBroker
{
    public abstract DataManager.DataSourceOptions Source { get; }
    public bool IsConnected { get; protected set; }

    public async Task<bool> ConnectAsync(string? target = null, CancellationToken ct = default)
    {
        IsConnected = await OnConnectAsync(target, ct) || IsConnected;
        return IsConnected;
    }

    /// <returns>true, gdy połączono z nowym celem; przy porażce poprzednie połączenie zostaje.</returns>
    protected abstract Task<bool> OnConnectAsync(string? target, CancellationToken ct);

    // fetch
    public abstract IQueryable<Building> FetchBuildings();
    public abstract IQueryable<Room> FetchRooms();
    public abstract Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default);
    public abstract Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    public abstract IQueryable<ScanSession> QueryScans();
    public abstract IQueryable<Measurement> QueryMeasurements();

    // store
    public abstract Task StoreScanAsync(ScanSession scan, CancellationToken ct = default);
    public abstract Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default);
    public abstract Task<Room> AddRoomAsync(Room room, CancellationToken ct = default);
    public abstract Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default);
    public abstract Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default);

    protected void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException($"{GetType().Name}: brak połączenia z bazą danych.");
    }

    public virtual void Dispose() => GC.SuppressFinalize(this);
}
