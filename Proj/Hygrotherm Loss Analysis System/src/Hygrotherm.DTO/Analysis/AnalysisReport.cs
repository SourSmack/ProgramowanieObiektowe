namespace Hygrotherm.DTO.Analysis;

/// <summary>
/// Ciężki raport zwracany tylko na żądanie (komenda analyze).
/// Wypełniane są wyłącznie sekcje zamówione w <see cref="AnalysisRequest.Parts"/>.
/// </summary>
public class AnalysisReport(AnalysisRequest request, string buildingName)
{
    public AnalysisRequest Request { get; } = request;
    public string BuildingName { get; } = buildingName;
    public DateTime GeneratedAt { get; } = DateTime.Now;
    public int SampleCount { get; set; }

    public StatisticsSection? Statistics { get; set; }
    public ExtremesSection? Extremes { get; set; }
    public ChartsSection? Charts { get; set; }
    public MoldRiskSection? MoldRisk { get; set; }
    public LossSection? Losses { get; set; }

    public List<string> Recommendations { get; } = new();
}
