using Hygrotherm.DAL.Options;
using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Dto;

namespace Hygrotherm.Logic.Interfaces;

/// <summary>Fasada logiki biznesowej dla UI. Zwraca wyłącznie DTO.</summary>
public interface IManager
{
    bool IsDbSet { get; }
    DataSourceKind? ActiveSource { get; }

    Task<bool> ConnectAsync(DataSourceOptions options, CancellationToken ct = default);
    Task<IReadOnlyList<BuildingSummaryDto>> ListBuildingsAsync(CancellationToken ct = default);
    Task<BuildingDto?> FetchBuildingAsync(int id, CancellationToken ct = default);
    Task<RoomDetailsDto?> FetchRoomAsync(int buildingId, int roomId, CancellationToken ct = default);
    Task<IReadOnlyList<ScanResultDto>?> ScanAsync(int buildingId, int? roomId, CancellationToken ct = default);
    Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<RoomRankingDto>> RankRoomsAsync(RankingKind kind, int top, CancellationToken ct = default);
}
