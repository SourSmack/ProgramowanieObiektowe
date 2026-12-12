using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Docelowa zewnętrzna baza (serwer z API). Na razie tylko szkielet: kontrakt jest gotowy,
/// więc podmiana nie wymaga zmian w pozostałych warstwach.
/// </summary>
public class ExternalApiBuildingDataBroker : DataBrokerBase, IBuildingDataBroker
{
    private const string NotReady = "Zewnętrzna baza danych nie jest jeszcze zaimplementowana.";

    protected override Task<bool> OnConnectAsync(DataSourceOptions options, CancellationToken ct) =>
        throw new NotImplementedException(NotReady);

    public IQueryable<Building> FetchBuildings() => throw new NotImplementedException(NotReady);
    public IQueryable<Room> FetchRooms() => throw new NotImplementedException(NotReady);
    public Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public IQueryable<ScanSession> QueryScans() => throw new NotImplementedException(NotReady);
    public IQueryable<Measurement> QueryMeasurements() => throw new NotImplementedException(NotReady);
    public Task StoreScanAsync(ScanSession scan, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
    public Task StoreBuildingAsync(Building building, CancellationToken ct = default) => throw new NotImplementedException(NotReady);
}
