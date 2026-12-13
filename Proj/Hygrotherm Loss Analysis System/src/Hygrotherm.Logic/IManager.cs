using Hygrotherm.DAL;
using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Statistics;

namespace Hygrotherm.Logic;

// Fasada logiki biznesowej dla UI. Zwraca DTO (encje z wyliczonymi właściwościami) albo typy serwisów.
public interface IManager
{
    bool IsDbSet { get; }
    DataManager.DataSourceOptions? ActiveSource { get; }

    Task<bool> ConnectAsync(DataManager.DataSourceOptions source, string? target = null, CancellationToken ct = default);
    Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default);
    // Budynek z pokojami; każdy pokój ma załadowany tylko ostatni skan (do ostatnich odczytów).
    Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default);
    // Pokój z budynkiem i ostatnim skanem (pomiary do mapy cieplnej).
    Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default);
    // Zwraca: Dodany pokój albo null, gdy budynek nie istnieje.
    Task<Room?> AddRoomAsync(int buildingId, Room room, CancellationToken ct = default);
    // Usuwa budynek z pokojami i wszystkimi pomiarami.
    Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default);
    // Usuwa pokój z jego pomiarami.
    Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    Task<IReadOnlyList<ScanSession>?> ScanAsync(int buildingId, int? roomId, CancellationToken ct = default);
    Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<RoomRanking>> RankRoomsAsync(RankingKind kind, int top, CancellationToken ct = default);
}
