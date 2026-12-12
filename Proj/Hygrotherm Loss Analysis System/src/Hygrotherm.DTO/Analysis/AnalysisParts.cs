namespace Hygrotherm.DTO.Analysis;

/// <summary>Które części raportu policzyć. Niezamówione sekcje zostają null.</summary>
[Flags]
public enum AnalysisParts
{
    None = 0,
    Statistics = 1,
    Extremes = 2,
    Charts = 4,
    MoldRisk = 8,
    Losses = 16,
    All = Statistics | Extremes | Charts | MoldRisk | Losses
}
