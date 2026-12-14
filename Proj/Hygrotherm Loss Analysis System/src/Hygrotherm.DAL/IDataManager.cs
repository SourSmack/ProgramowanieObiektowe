using Hygrotherm.DTO.Entities;

namespace Hygrotherm.DAL;

/// <summary>API warstwy danych dla Logic.</summary>
public interface IDataManager : IDisposable
{
    bool IsDbSet { get; }
    DataManager.DataSourceOptions? ActiveSource { get; }

    /// <param name="target">Dla LocalDb: plik SQLite albo ":memory:[nazwa]"; null = domyślny plik.</param>
    Task<bool> ConnectAsync(DataManager.DataSourceOptions source, string? target = null, CancellationToken ct = default);

    // fetch (z aktywnej bazy)
    Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default);
    Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default);
    Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    IQueryable<Measurement> QueryMeasurements();
    IQueryable<ScanSession> QueryScans();

    // dodaj / usuń
    Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default);
    /// <returns>Dodany pokój albo null, gdy budynek nie istnieje.</returns>
    Task<Room?> AddRoomAsync(int buildingId, Room room, CancellationToken ct = default);
    Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default);
    Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default);

    // dron -> store
    /// <returns>Zapisane przeloty albo null, gdy budynek lub pokój nie istnieje.</returns>
    Task<IReadOnlyList<ScanSession>?> ScanAndStoreAsync(int buildingId, int? roomId, double gridStepM = 1.0,
        CancellationToken ct = default);
}
