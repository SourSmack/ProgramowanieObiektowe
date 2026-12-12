using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL;

/// <summary>
/// Łączy dwa źródła: dron (dane na żywo) i aktywną bazę (lokalna XOR zewnętrzna).
/// Dron nigdy nie zapisuje bezpośrednio: <see cref="ScanAndStoreAsync"/> pobiera przelot
/// i zapisuje go do tej samej bazy, z której później czytamy.
/// </summary>
public class DataManager(IBuildingDataBrokerFactory brokerFactory, ISensorDataBroker drone) : IDataManager
{
    /// <summary>Dron to urządzenie zewnętrzne; na razie łącze jest symulowane.</summary>
    private static readonly DataSourceOptions DroneLink = new(DataSourceKind.ExternalApi, "drone://local");

    private IBuildingDataBroker? _database;

    public bool IsDbSet => _database?.IsConnected == true;
    public DataSourceKind? ActiveSource { get; private set; }

    public async Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default)
    {
        var candidate = brokerFactory.Create(options.Kind);
        try
        {
            if (!await candidate.ConnectAsync(options, ct))
            {
                candidate.Dispose();
                return false;
            }
        }
        catch
        {
            candidate.Dispose();   // poprzednia baza zostaje aktywna
            throw;
        }

        _database?.Dispose();
        _database = candidate;
        ActiveSource = options.Kind;
        return true;
    }

    private IBuildingDataBroker Database =>
        IsDbSet ? _database! : throw new InvalidOperationException("Nie wybrano bazy danych.");

    public async Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default)
    {
        var buildings = await Database.FetchBuildings().OrderBy(b => b.Id).ToListAsync(ct);
        var rooms = (await Database.FetchRooms().ToListAsync(ct)).ToLookup(r => r.BuildingId);
        foreach (var building in buildings)
            building.Rooms = rooms[building.Id].OrderBy(r => r.Id).ToList();
        return buildings;
    }

    public Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default) =>
        Database.FetchBuildingAsync(id, ct);

    public Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default) =>
        Database.FetchRoomAsync(buildingId, roomId, ct);

    public IQueryable<Measurement> QueryMeasurements() => Database.QueryMeasurements();

    public IQueryable<ScanSession> QueryScans() => Database.QueryScans();

    public async Task<IReadOnlyList<ScanSession>?> ScanAndStoreAsync(int buildingId, int? roomId, double gridStepM = 1.0,
        CancellationToken ct = default)
    {
        var building = await Database.FetchBuildingAsync(buildingId, ct);
        if (building is null)
            return null;

        var rooms = roomId is null
            ? building.Rooms.OrderBy(r => r.Id).ToList()
            : building.Rooms.Where(r => r.Id == roomId).ToList();
        if (rooms.Count == 0)
            return null;

        if (!drone.IsConnected)
            await drone.ConnectAsync(DroneLink, ct);

        var stored = new List<ScanSession>();
        foreach (var room in rooms)
        {
            var scan = await drone.ScanRoomAsync(room, gridStepM, ct);   // 1. dron mierzy
            await Database.StoreScanAsync(scan, ct);                     // 2. zapis do aktywnej bazy
            scan.Room = room;
            stored.Add(scan);
        }
        return stored;
    }

    public void Dispose()
    {
        _database?.Dispose();
        drone.Dispose();
        GC.SuppressFinalize(this);
    }
}
