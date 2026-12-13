using Hygrotherm.DAL.Context;
using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.DAL.Seed;
using Hygrotherm.Model.Structure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL.Brokers;

/// <summary>Lokalna baza przez EF Core: SQLite w pliku albo w pamięci. Obie wersje przez te same migracje.</summary>
public class EfBuildingDataBroker(int seedDays = SampleData.DefaultDays) : DataBrokerBase, IBuildingDataBroker
{
    private HygroDbContext? _context;
    private SqliteConnection? _memoryConnection;   // trzyma bazę w pamięci przy życiu

    private HygroDbContext Db
    {
        get
        {
            EnsureConnected();
            return _context!;
        }
    }

    protected override async Task<bool> OnConnectAsync(DataSourceOptions options, CancellationToken ct)
    {
        if (options.Kind == DataSourceKind.ExternalApi)
            throw new ArgumentException("EfBuildingDataBroker obsługuje tylko bazy lokalne.", nameof(options));

        Close();

        if (options.Kind == DataSourceKind.InMemory)
        {
            _memoryConnection = new SqliteConnection(options.ConnectionString);
            await _memoryConnection.OpenAsync(ct);
        }

        _context = new HygroDbContext(HygroDbContext.CreateOptions(options, seedDays, _memoryConnection));
        await _context.Database.MigrateAsync(ct);   // migracje + HasData + UseAsyncSeeding
        return true;
    }

    public IQueryable<Building> FetchBuildings() => Db.Buildings.AsNoTracking();

    public IQueryable<Room> FetchRooms() => Db.Rooms.AsNoTracking();

    // Budynek i pokoje ładujemy dwoma zapytaniami zamiast Include: provider InMemory
    // nie obsługuje typów złożonych (GeoLocation, BoundingBox3D) w zapytaniach z Include.
    public async Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default)
    {
        var building = await FetchBuildings().FirstOrDefaultAsync(b => b.Id == id, ct);
        if (building is not null)
            building.Rooms = await FetchRooms().Where(r => r.BuildingId == id).OrderBy(r => r.Id).ToListAsync(ct);
        return building;
    }

    public async Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default)
    {
        var room = await FetchRooms().FirstOrDefaultAsync(r => r.Id == roomId && r.BuildingId == buildingId, ct);
        if (room is not null)
            room.Building = await FetchBuildings().FirstOrDefaultAsync(b => b.Id == buildingId, ct);
        return room;
    }

    public IQueryable<ScanSession> QueryScans() => Db.ScanSessions.AsNoTracking();

    public IQueryable<Measurement> QueryMeasurements() => Db.Measurements.AsNoTracking();

    public async Task StoreScanAsync(ScanSession scan, CancellationToken ct = default)
    {
        Db.ScanSessions.Add(scan);
        await Db.SaveChangesAsync(ct);
        Db.ChangeTracker.Clear();
    }

    public async Task StoreBuildingAsync(Building building, CancellationToken ct = default)
    {
        Db.Buildings.Update(building);
        await Db.SaveChangesAsync(ct);
        Db.ChangeTracker.Clear();
    }

    private void Close()
    {
        _context?.Dispose();
        _context = null;
        _memoryConnection?.Dispose();
        _memoryConnection = null;
    }

    public override void Dispose()
    {
        Close();
        IsConnected = false;
        base.Dispose();
    }
}
