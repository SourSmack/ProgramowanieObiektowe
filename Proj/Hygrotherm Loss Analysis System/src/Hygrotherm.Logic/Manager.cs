using Hygrotherm.DAL;
using Hygrotherm.Logic.Analysis;
using Hygrotherm.Logic.Statistics;
using Microsoft.EntityFrameworkCore;
using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Statistics;

namespace Hygrotherm.Logic;

// Business Logic Layer: jedyny punkt wejścia UI do danych.
public class Manager(IDataManager data, StatisticsService statistics, AnalysisService analysis) : IManager
{
    public bool IsDbSet => data.IsDbSet;
    public DataManager.DataSourceOptions? ActiveSource => data.ActiveSource;

    public Task<bool> ConnectAsync(DataManager.DataSourceOptions source, string? target = null, CancellationToken ct = default) =>
        data.ConnectAsync(source, target, ct);

    public Task<IReadOnlyList<Building>> ListBuildingsAsync(CancellationToken ct = default) =>
        data.ListBuildingsAsync(ct);

    public async Task<Building?> FetchBuildingAsync(int id, CancellationToken ct = default)
    {
        var building = await data.FetchBuildingAsync(id, ct);
        if (building is not null)
            await this.AttachLatestScansAsync(building.Rooms, ct);
        return building;
    }

    public async Task<Room?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default)
    {
        var room = await data.FetchRoomAsync(buildingId, roomId, ct);
        if (room is not null)
            await this.AttachLatestScansAsync([room], ct);
        return room;
    }

    public Task<Building> AddBuildingAsync(Building building, CancellationToken ct = default) =>
        data.AddBuildingAsync(building, ct);

    public Task<Room?> AddRoomAsync(int buildingId, Room room, CancellationToken ct = default) =>
        data.AddRoomAsync(buildingId, room, ct);

    public Task<bool> RemoveBuildingAsync(int id, CancellationToken ct = default) => data.RemoveBuildingAsync(id, ct);

    public Task<bool> RemoveRoomAsync(int buildingId, int roomId, CancellationToken ct = default) =>
        data.RemoveRoomAsync(buildingId, roomId, ct);

    public Task<IReadOnlyList<ScanSession>?> ScanAsync(int buildingId, int? roomId, CancellationToken ct = default) =>
        data.ScanAndStoreAsync(buildingId, roomId, ct: ct);

    public Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default) =>
        analysis.AnalyzeAsync(request, ct);

    public Task<IReadOnlyList<RoomRanking>> RankRoomsAsync(RankingKind kind, int top,
        CancellationToken ct = default) =>
        statistics.RankAsync(data.QueryMeasurements(), kind, top, ct);

    // Do każdego pokoju dołącza tylko jego ostatni skan z pomiarami (jedno zapytanie).
    // Z niego pokój sam liczy ostatni odczyt (Room.LastTemperatureC), a budynek średnią.
    private async Task AttachLatestScansAsync(ICollection<Room> rooms, CancellationToken ct)
    {
        var roomIds = rooms.Select(r => r.Id).ToList();
        var latestIds = data.QueryScans()
            .Where(s => roomIds.Contains(s.RoomId))
            .GroupBy(s => s.RoomId)
            .Select(g => g.Max(s => s.Id));

        var scans = (await data.QueryScans()
                .Where(s => latestIds.Contains(s.Id))
                .Include(s => s.Measurements)
                .ToListAsync(ct))
            .ToLookup(s => s.RoomId);

        foreach (var room in rooms)
        {
            room.Scans = scans[room.Id].ToList();
            foreach (var scan in room.Scans)
                scan.Room = room;
        }
    }
}
