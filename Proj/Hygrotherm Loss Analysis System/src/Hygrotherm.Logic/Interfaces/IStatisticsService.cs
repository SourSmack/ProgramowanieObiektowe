using Hygrotherm.DTO.Dto;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.Logic.Interfaces;

/// <summary>Zapytania LINQ z grupowaniem, wykonywane po stronie bazy.</summary>
public interface IStatisticsService
{
    Task<IReadOnlyList<RoomStatsDto>> PerRoomAsync(IQueryable<Measurement> query, CancellationToken ct = default);
    Task<IReadOnlyList<FloorStatsDto>> PerFloorAsync(IQueryable<Measurement> query, CancellationToken ct = default);
    Task<IReadOnlyList<HourlyProfileDto>> PerHourOfDayAsync(IQueryable<Measurement> query, CancellationToken ct = default);
    Task<IReadOnlyList<DailyStatsDto>> DailyTrendAsync(IQueryable<Measurement> query, CancellationToken ct = default);
    Task<IReadOnlyList<RoomRankingDto>> RankAsync(IQueryable<Measurement> query, RankingKind kind, int top, CancellationToken ct = default);
}
