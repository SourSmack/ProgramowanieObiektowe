namespace Hygrotherm.DTO.Analysis;

public record AnalysisRequest(
    int BuildingId,
    AnalysisParts Parts,
    int? RoomId = null,
    DateTime? From = null,
    DateTime? To = null);
