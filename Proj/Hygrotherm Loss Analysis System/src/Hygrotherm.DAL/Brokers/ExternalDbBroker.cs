using Hygrotherm.DTO.Entities;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Docelowa zewnętrzna baza (serwer z API). Na razie tylko szkielet: kontrakt jest gotowy,
/// więc podmiana nie wymaga zmian w pozostałych warstwach.
/// </summary>
public class ExternalDbBroker : DbBroker
{
    private const string NotReady = "Zewnętrzna baza danych nie jest jeszcze zaimplementowana.";

    public override DataManager.DataSourceOptions Source => DataManager.DataSourceOptions.ExternalDb;

    protected override Task<bool> OnConnectAsync(string? target, CancellationToken ct) =>
        throw new NotImplementedException(NotReady);

    public override IQueryable<Building> FetchBuildings() => throw new NotImplementedException(NotReady);
    public override IQueryable<Room> FetchRooms() => throw new NotImplementedException(NotReady);
    public override Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override IQueryable<ScanSession> QueryScans() => throw new NotImplementedException(NotReady);
    public override IQueryable<Measurement> QueryMeasurements() => throw new NotImplementedException(NotReady);
    public override Task StoreScanAsync(ScanSession scan, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override Task<Room> AddRoomAsync(Room room, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public override Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
}
