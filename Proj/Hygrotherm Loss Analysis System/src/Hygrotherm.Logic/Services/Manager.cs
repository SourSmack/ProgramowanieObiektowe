using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Dto;
using Hygrotherm.Logic.Extensions;
using Hygrotherm.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.Logic.Services;

/// <summary>Business Logic Layer: jedyny punkt wejścia UI do danych. Zwraca DTO, nigdy encje.</summary>
public class Manager(IDataManager data, IStatisticsService statistics, IAnalysisService analysis) : IManager
{
    public bool IsDbSet => data.IsDbSet;
    public DataSourceKind? ActiveSource => data.ActiveSource;

    public Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default) =>
        data.ConnectAsync(options, ct);

    public async Task<IReadOnlyList<BuildingSummaryDto>> ListBuildingsAsync(CancellationToken ct = default) =>
        (await data.ListBuildingsAsync(ct)).Select(b => b.ToSummaryDto()).ToList();

    public async Task<BuildingDto?> FetchBuildingAsync(int id, CancellationToken ct = default)
    {
        var building = await data.FetchBuildingAsync(id, ct);
        if (building is null)
            return null;

        // ostatni przelot każdego pokoju i jego średnie: tylko lekkie dane, bez analizy
        var latestScanIds = data.QueryScans()
            .Where(s => s.Room!.BuildingId == id)
            .GroupBy(s => s.RoomId)
            .Select(g => g.Max(s => s.Id));

        var snapshots = await data.QueryMeasurements()
            .Where(m => latestScanIds.Contains(m.ScanSessionId))
            .GroupBy(m => new { m.ScanSession!.RoomId, m.ScanSession.StartedAt })
            .Select(g => new RoomSnapshot(g.Key.RoomId, g.Average(m => m.TemperatureC), g.Average(m => m.RelativeHumidity), g.Key.StartedAt))
            .ToListAsync(ct);

        return building.ToDto(snapshots.ToDictionary(s => s.RoomId));
    }

    public async Task<RoomDetailsDto?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default)
    {
        var room = await data.FetchRoomAsync(buildingId, roomId, ct);
        if (room is null)
            return null;

        var latestScan = await data.QueryScans()
            .Where(s => s.RoomId == roomId)
            .OrderByDescending(s => s.StartedAt).ThenByDescending(s => s.Id)
            .Include(s => s.Measurements)
            .FirstOrDefaultAsync(ct);

        var samples = latestScan?.Measurements.Select(m => m.ToSample()).ToList() ?? [];
        var snapshot = latestScan is null || samples.Count == 0
            ? null
            : new RoomSnapshot(roomId, samples.Average(s => s.TemperatureC), samples.Average(s => s.RelativeHumidity), latestScan.StartedAt);

        return new RoomDetailsDto(
            room.ToDto(snapshot),
            buildingId,
            room.Building?.Name ?? string.Empty,
            room.Bounds.SizeX, room.Bounds.SizeY, room.Bounds.SizeZ,
            samples.Select(s => s.ToSpotDto(room.Name)).ToList());
    }

    public async Task<IReadOnlyList<ScanResultDto>?> ScanAsync(int buildingId, int? roomId, CancellationToken ct = default)
    {
        var scans = await data.ScanAndStoreAsync(buildingId, roomId, ct: ct);
        return scans?.Select(s => s.ToScanResultDto()).ToList();
    }

    public Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default) =>
        analysis.AnalyzeAsync(request, ct);

    public Task<IReadOnlyList<RoomRankingDto>> RankRoomsAsync(RankingKind kind, int top, CancellationToken ct = default) =>
        statistics.RankAsync(data.QueryMeasurements(), kind, top, ct);
}
