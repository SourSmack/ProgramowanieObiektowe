namespace Hygrotherm.DTO.Analysis;

/// <summary>Zamówienie raportu: budynek, opcjonalnie pokój i okres oraz części do policzenia.</summary>
public record AnalysisRequest(
    int BuildingId,
    AnalysisRequest.Part Parts,
    int? RoomId = null,
    DateTime? From = null,
    DateTime? To = null)
{
    /// <summary>Które części raportu policzyć. Niezamówione sekcje zostają null.</summary>
    [Flags]
    public enum Part
    {
        None = 0,
        Statistics = 1,
        Extremes = 2,
        Charts = 4,
        MoldRisk = 8,
        Losses = 16,
        All = Statistics | Extremes | Charts | MoldRisk | Losses
    }
}
