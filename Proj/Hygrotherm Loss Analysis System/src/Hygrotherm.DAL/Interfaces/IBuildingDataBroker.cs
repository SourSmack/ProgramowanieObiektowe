using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Interfaces;

/// <summary>
/// Baza danych budynków. Implementacje są wymienne (XOR): lokalna EF albo zewnętrzna.
/// Każda obsługuje zarówno odczyt (fetch), jak i zapis (store).
/// </summary>
public interface IBuildingDataBroker : IDataBroker
{
    // fetch
    IQueryable<Building> FetchBuildings();
    IQueryable<Room> FetchRooms();
    Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default);
    Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    IQueryable<ScanSession> QueryScans();
    IQueryable<Measurement> QueryMeasurements();

    // store
    Task StoreScanAsync(ScanSession scan, CancellationToken ct = default);
    Task StoreBuildingAsync(Building building, CancellationToken ct = default);
}
