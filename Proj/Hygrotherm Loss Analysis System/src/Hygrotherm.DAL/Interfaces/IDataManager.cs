using Hygrotherm.DAL.Options;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Interfaces;

public interface IDataManager : IDisposable
{
    bool IsDbSet { get; }
    DataSourceKind? ActiveSource { get; }
    Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default);

    // fetch (z aktywnej bazy)
    Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default);
    Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default);
    Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    IQueryable<Measurement> QueryMeasurements();
    IQueryable<ScanSession> QueryScans();

    // dron -> store
    /// <returns>Zapisane przeloty albo null, gdy budynek lub pokój nie istnieje.</returns>
    Task<IReadOnlyList<ScanSession>?> ScanAndStoreAsync(int buildingId, int? roomId, double gridStepM = 1.0, CancellationToken ct = default);
}
