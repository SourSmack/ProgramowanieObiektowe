using Hygrotherm.DTO.Dto;

namespace Hygrotherm.UI.ConsoleApp.Frames;

public record RankingFrameModel(RankingKind Kind, IReadOnlyList<RoomRankingDto> Rows);
