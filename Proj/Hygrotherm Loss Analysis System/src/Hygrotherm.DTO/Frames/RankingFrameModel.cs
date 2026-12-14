using Hygrotherm.DTO.Statistics;

namespace Hygrotherm.DTO.Frames;

public record RankingFrameModel(RankingKind Kind, IReadOnlyList<RoomRanking> Rows);
