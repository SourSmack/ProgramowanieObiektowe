using Microsoft.EntityFrameworkCore;
using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Statistics;

namespace Hygrotherm.Logic.Statistics;

// Zapytania LINQ GroupBy po pomiarach. Bezstanowy: wyniki to wspólne DTO (RoomStats, RoomRanking, ...).
public class StatisticsService
{
    public async Task<IReadOnlyList<RoomStats>> PerRoomAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => new { m.ScanSession!.RoomId, m.ScanSession.Room!.Name, m.ScanSession.Room.Floor })
            .OrderBy(g => g.Key.Floor).ThenBy(g => g.Key.RoomId)   // sortowanie przed projekcją: EF tłumaczy je do SQL
            .Select(g => new RoomStats(
                g.Key.RoomId, g.Key.Name, g.Key.Floor,
                g.Average(m => m.Sample.Metric.TemperatureC),
                g.Min(m => m.Sample.Metric.TemperatureC),
                g.Max(m => m.Sample.Metric.TemperatureC),
                g.Average(m => m.Sample.Metric.RelativeHumidity),
                g.Max(m => m.Sample.Metric.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FloorStats>> PerFloorAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.ScanSession!.Room!.Floor)
            .OrderBy(g => g.Key)
            .Select(g => new FloorStats(
                g.Key,
                g.Select(m => m.ScanSession!.RoomId).Distinct().Count(),
                g.Average(m => m.Sample.Metric.TemperatureC),
                g.Average(m => m.Sample.Metric.RelativeHumidity),
                g.Max(m => m.Sample.Metric.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<HourlyProfile>> PerHourOfDayAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.Sample.Timestamp.Hour)
            .OrderBy(g => g.Key)
            .Select(g => new HourlyProfile(g.Key, g.Average(m => m.Sample.Metric.TemperatureC), g.Average(m => m.Sample.Metric.RelativeHumidity), g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DailyStats>> DailyTrendAsync(IQueryable<Measurement> query, CancellationToken ct = default) =>
        await query
            .GroupBy(m => m.Sample.Timestamp.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyStats(
                g.Key,
                g.Average(m => m.Sample.Metric.TemperatureC),
                g.Min(m => m.Sample.Metric.TemperatureC),
                g.Average(m => m.Sample.Metric.RelativeHumidity),
                g.Count()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<RoomRanking>> RankAsync(IQueryable<Measurement> query, RankingKind kind, int top,
        CancellationToken ct = default)
    {
        var grouped = query
            .GroupBy(m => new { BuildingName = m.ScanSession!.Room!.Building!.Name, RoomName = m.ScanSession.Room.Name })
            .Select(g => new
            {
                g.Key.BuildingName,
                g.Key.RoomName,
                Temperature = g.Average(m => m.Sample.Metric.TemperatureC),
                Humidity = g.Average(m => m.Sample.Metric.RelativeHumidity)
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
            .Select((r, i) => new RoomRanking(i + 1, r.BuildingName, r.RoomName, r.Temperature, r.Humidity))
            .ToList();
    }
}
