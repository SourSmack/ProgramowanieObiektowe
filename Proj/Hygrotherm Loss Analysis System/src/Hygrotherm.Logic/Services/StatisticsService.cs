using Hygrotherm.DTO.Dto;
using Hygrotherm.Logic.Interfaces;
using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.Logic.Services;

public class StatisticsService : IStatisticsService
{
    public async Task<IReadOnlyList<RoomStatsDto>> PerRoomAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => new { m.ScanSession!.RoomId, m.ScanSession.Room!.Name, m.ScanSession.Room.Floor })
            .OrderBy(g => g.Key.Floor).ThenBy(g => g.Key.RoomId)   // sortowanie przed projekcją: EF tłumaczy je do SQL
            .Select(g => new RoomStatsDto(
                g.Key.RoomId, g.Key.Name, g.Key.Floor,
                g.Average(m => m.TemperatureC),
                g.Min(m => m.TemperatureC),
                g.Max(m => m.TemperatureC),
                g.Average(m => m.RelativeHumidity),
                g.Max(m => m.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FloorStatsDto>> PerFloorAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.ScanSession!.Room!.Floor)
            .OrderBy(g => g.Key)
            .Select(g => new FloorStatsDto(
                g.Key,
                g.Select(m => m.ScanSession!.RoomId).Distinct().Count(),
                g.Average(m => m.TemperatureC),
                g.Average(m => m.RelativeHumidity),
                g.Max(m => m.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<HourlyProfileDto>> PerHourOfDayAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.Timestamp.Hour)
            .OrderBy(g => g.Key)
            .Select(g => new HourlyProfileDto(g.Key, g.Average(m => m.TemperatureC), g.Average(m => m.RelativeHumidity), g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DailyStatsDto>> DailyTrendAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.Timestamp.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyStatsDto(
                g.Key,
                g.Average(m => m.TemperatureC),
                g.Min(m => m.TemperatureC),
                g.Average(m => m.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<RoomRankingDto>> RankAsync(IQueryable<Measurement> query, RankingKind kind, int top,
        CancellationToken ct = default)
    {
        var grouped = query
            .GroupBy(m => new { BuildingName = m.ScanSession!.Room!.Building!.Name, RoomName = m.ScanSession.Room.Name })
            .Select(g => new
            {
                g.Key.BuildingName,
                g.Key.RoomName,
                Temperature = g.Average(m => m.TemperatureC),
                Humidity = g.Average(m => m.RelativeHumidity)
            });

        var ordered = kind switch
        {
            RankingKind.Hottest => grouped.OrderByDescending(r => r.Temperature),
            RankingKind.Coldest => grouped.OrderBy(r => r.Temperature),
            RankingKind.Driest => grouped.OrderBy(r => r.Humidity),
            RankingKind.Wettest => grouped.OrderByDescending(r => r.Humidity),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

        var rows = await ordered.Take(top).ToListAsync(ct);
        return rows
            .Select((r, i) => new RoomRankingDto(i + 1, r.BuildingName, r.RoomName, r.Temperature, r.Humidity))
            .ToList();
    }
}
