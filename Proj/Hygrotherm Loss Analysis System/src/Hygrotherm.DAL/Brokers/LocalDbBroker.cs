using Hygrotherm.DAL.Database;
using Hygrotherm.DAL.Database.Seed;
using Hygrotherm.DTO.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Lokalna baza przez EF Core: SQLite w pliku albo w pamięci (":memory:[nazwa]"). Obie wersje przez te same migracje.
/// Broker sam trzyma DbContext i wystawia z niego API.
/// </summary>
public class LocalDbBroker(int seedDays = SampleData.DefaultDays) : DbBroker
{
    public const string DefaultFile = "hygrotherm.db";
    public const string MemoryPrefix = ":memory:";

    private HamDbContext? _context;
    private SqliteConnection? _memoryConnection;   // trzyma bazę w pamięci przy życiu

    public override DataManager.DataSourceOptions Source => DataManager.DataSourceOptions.LocalDb;

    private HamDbContext Db
    {
        get
        {
            EnsureConnected();
            return _context!;
        }
    }

    // Nowy kontekst powstaje, zanim zamknie się stary, więc nieudane połączenie zostawia poprzednią bazę.
    protected override async Task<bool> OnConnectAsync(string? target, CancellationToken ct)
    {
        target = string.IsNullOrWhiteSpace(target) ? DefaultFile : target.Trim();

        SqliteConnection? memory = null;
        HamDbContext? context = null;
        try
        {
            if (target.StartsWith(MemoryPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var name = target[MemoryPrefix.Length..];
                memory = new SqliteConnection(
                    $"Data Source={(name.Length > 0 ? name : "hygrotherm")};Mode=Memory;Cache=Shared");
                await memory.OpenAsync(ct);
                context = new HamDbContext(HamDbContext.CreateOptions(memory, seedDays));
            }
            else
            {
                context = new HamDbContext(HamDbContext.CreateOptions($"Data Source={target}", seedDays));
            }

            await context.Database.MigrateAsync(ct);   // migracje + HasData + UseAsyncSeeding
        }
        catch
        {
            context?.Dispose();
            memory?.Dispose();
            throw;
        }

        Close();
        _context = context;
        _memoryConnection = memory;
        return true;
    }

    public override IQueryable<Building> FetchBuildings() => Db.Buildings.AsNoTracking();

    public override IQueryable<Room> FetchRooms() => Db.Rooms.AsNoTracking();

    public override async Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default)
    {
        var building = await FetchBuildings().FirstOrDefaultAsync(b => b.Id == id, ct);
        if (building is not null)
            building.Rooms = await FetchRooms().Where(r => r.BuildingId == id).OrderBy(r => r.Id).ToListAsync(ct);
        return building;
    }

    public override async Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default)
    {
        var room = await FetchRooms().FirstOrDefaultAsync(r => r.Id == roomId && r.BuildingId == buildingId, ct);
        if (room is not null)
            room.Building = await FetchBuildings().FirstOrDefaultAsync(b => b.Id == buildingId, ct);
        return room;
    }

    public override IQueryable<ScanSession> QueryScans() => Db.ScanSessions.AsNoTracking();

    public override IQueryable<Measurement> QueryMeasurements() => Db.Measurements.AsNoTracking();

    public override async Task StoreScanAsync(ScanSession scan, CancellationToken ct = default)
    {
        var room = scan.Room;
        scan.Room = null;   // pokój już jest w bazie: zapisujemy tylko przelot i pomiary
        try
        {
            Db.ScanSessions.Add(scan);
            await Db.SaveChangesAsync(ct);
        }
        finally
        {
            Db.ChangeTracker.Clear();
            scan.Room = room;
        }
    }

    public override async Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default)
    {
        Db.Buildings.Add(building);
        await Db.SaveChangesAsync(ct);
        Db.ChangeTracker.Clear();
        return building;
    }

    public override async Task<Room> AddRoomAsync(Room room, CancellationToken ct = default)
    {
        room.Building = null;
        Db.Rooms.Add(room);
        await Db.SaveChangesAsync(ct);
        Db.ChangeTracker.Clear();
        return room;
    }

    // Jedno DELETE; pokoje, przeloty i pomiary usuwa kaskada w bazie.
    public override async Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default) =>
        await Db.Buildings.Where(b => b.Id == id).ExecuteDeleteAsync(ct) > 0;

    public override async Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default) =>
        await Db.Rooms.Where(r => r.Id == roomId && r.BuildingId == buildingId).ExecuteDeleteAsync(ct) > 0;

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
