using Hygrotherm.DAL.Brokers;
using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL;

/// <summary>
/// Agreguje wszystkich brokerów (z DI) i pamięta, z którą bazą jest połączony (lokalna XOR zewnętrzna).
/// Bez fabryki: <see cref="ConnectAsync"/> wybiera z listy brokera o danym <see cref="IBroker.Source"/>.
/// Dron NIGDY nie zapisuje do bazy sam: <see cref="ScanAndStoreAsync"/> pobiera przelot
/// i zapisuje go do tej samej bazy, z której później czytamy.
/// </summary>
public class DataManager(IEnumerable<IBroker> brokers) : IDataManager
{
    /// <summary>Jedna wartość = jeden broker. Każdy broker zwraca swoją w <see cref="IBroker.Source"/>.</summary>
    public enum DataSourceOptions
    {
        Drone,
        LocalDb,
        ExternalDb
    }

    private readonly IReadOnlyList<IBroker> _brokers = brokers.ToList();
    private DbBroker? _db;

    public bool IsDbSet => _db?.IsConnected == true;
    public DataSourceOptions? ActiveSource => IsDbSet ? _db!.Source : null;

    public async Task<bool> ConnectAsync(DataSourceOptions source, string? target = null, CancellationToken ct = default)
    {
        var broker = _brokers.FirstOrDefault(b => b.Source == source)
                     ?? throw new InvalidOperationException($"Brak brokera dla źródła {source}.");

        if (broker is not DbBroker db)
            throw new ArgumentException($"Źródło {source} nie jest bazą danych.", nameof(source));

        if (!await db.ConnectAsync(target, ct))
            return false;   // poprzednia baza zostaje aktywna

        if (_db is not null && !ReferenceEquals(_db, db))
            _db.Dispose();
        _db = db;
        return true;
    }

    private DbBroker Db => IsDbSet ? _db! : throw new InvalidOperationException("Nie wybrano bazy danych.");

    private DroneBroker Drone => _brokers.OfType<DroneBroker>().FirstOrDefault()
                                 ?? throw new InvalidOperationException("Brak brokera drona.");

    public async Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default)
    {
        var buildings = await Db.FetchBuildings().OrderBy(b => b.Id).ToListAsync(ct);
        var rooms = (await Db.FetchRooms().ToListAsync(ct)).ToLookup(r => r.BuildingId);
        foreach (var building in buildings)
            building.Rooms = rooms[building.Id].OrderBy(r => r.Id).ToList();
        return buildings;
    }

    public Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default) => Db.FetchBuildingAsync(id, ct);

    public Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default) =>
        Db.FetchRoomAsync(buildingId, roomId, ct);

    public IQueryable<Measurement> QueryMeasurements() => Db.QueryMeasurements();

    public IQueryable<ScanSession> QueryScans() => Db.QueryScans();

    public Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default) =>
        Db.AddBuildingAsync(building, ct);

    public async Task<Room?> AddRoomAsync(int buildingId, Room room, CancellationToken ct = default)
    {
        if (!await Db.FetchBuildings().AnyAsync(b => b.Id == buildingId, ct))
            return null;

        room.BuildingId = buildingId;
        return await Db.AddRoomAsync(room, ct);
    }

    public Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default) => Db.RemoveBuildingAsync(id, ct);

    public Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default) =>
        Db.RemoveRoomAsync(buildingId, roomId, ct);

    public async Task<IReadOnlyList<ScanSession>?> ScanAndStoreAsync(int buildingId, int? roomId, double gridStepM = 1.0,
        CancellationToken ct = default)
    {
        var building = await Db.FetchBuildingAsync(buildingId, ct);
        if (building is null)
            return null;

        var rooms = roomId is null
            ? building.Rooms.OrderBy(r => r.Id).ToList()
            : building.Rooms.Where(r => r.Id == roomId).ToList();
        if (rooms.Count == 0)
            return null;

        var drone = Drone;
        if (!drone.IsConnected)
            await drone.ConnectAsync(ct: ct);

        var stored = new List<ScanSession>();
        foreach (var room in rooms)
        {
            var scan = await drone.ScanRoomAsync(room, gridStepM, ct);   // 1. dron mierzy
            await Db.StoreScanAsync(scan, ct);                           // 2. zapis do aktywnej bazy
            stored.Add(scan);
        }
        return stored;
    }

    public void Dispose()
    {
        foreach (var broker in _brokers)
            broker.Dispose();
        GC.SuppressFinalize(this);
    }
}
