using Hygrotherm.DTO.Attributes;
using Hygrotherm.DTO.Statistics;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;

namespace Hygrotherm.DTO.Analysis;

/// <summary>
/// Raport zwracany tylko na żądanie (komenda analyze).
/// Wypełniane są wyłącznie sekcje zamówione w <see cref="AnalysisRequest.Parts"/>, reszta = null.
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

    public record StatisticsSection(
        IReadOnlyList<RoomStats> PerRoom,
        IReadOnlyList<FloorStats> PerFloor,
        double MedianTemperatureC,
        double TemperatureStdDev,
        double MedianHumidity);

    public record ExtremesSection(
        ExtremesSection.Spot Hottest,
        ExtremesSection.Spot Coldest,
        ExtremesSection.Spot Driest,
        ExtremesSection.Spot Wettest)
    {
        /// <summary>Punkt pomiarowy w przestrzeni pokoju.</summary>
        public record Spot(
            [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
            HamSample Sample)
        {
            [DisplayColumn("X", Format = "F1", Order = 1)] public double X => Sample.Position.X;
            [DisplayColumn("Y", Format = "F1", Order = 2)] public double Y => Sample.Position.Y;
            [DisplayColumn("Z", Format = "F1", Order = 3)] public double Z => Sample.Position.Z;
            [DisplayColumn("°C", Format = "F1", Order = 4)] public double TemperatureC => Sample.Metric.TemperatureC;
            [DisplayColumn("RH %", Format = "F0", Order = 5)] public double RelativeHumidity => Sample.Metric.RelativeHumidity;
            [DisplayColumn("Kiedy", Format = "MM-dd HH:mm", Order = 6)] public DateTime Timestamp => Sample.Timestamp;
        }
    }

    public record ChartSeries(string Title, string Unit, IReadOnlyList<ChartSeries.Point> Points)
    {
        public record Point(string Label, double Value);
    }

    public record ChartsSection(IReadOnlyList<ChartSeries> Series);

    public record MoldRiskSection(
        IReadOnlyList<MoldRiskSection.RoomRisk> RiskyRooms,
        int RiskySampleCount,
        int TotalSampleCount)
    {
        public record RoomRisk(
            [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
            [property: DisplayColumn("Max RH %", Format = "F0", Order = 1)] double MaxHumidity,
            [property: DisplayColumn("Min zapas do p. rosy K", Format = "F1", Order = 2)] double MinDewPointMargin,
            [property: DisplayColumn("Ryzykowne pomiary %", Format = "F0", Order = 3)] double RiskySharePercent);
    }

    public record LossSection(
        IReadOnlyList<LossSection.RoomLoss> PerRoom,
        double EstimatedAnnualLossKWh,
        double EstimatedAnnualCostPln,
        double PotentialSavingsPln)
    {
        public record RoomLoss(
            [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
            [property: DisplayColumn("Niedogrzanie K", Format = "F1", Order = 1)] double DeficitK,
            [property: DisplayColumn("Rozrzut w pokoju K", Format = "F1", Order = 2)] double SpreadK,
            [property: DisplayColumn("Strata kWh/rok", Format = "F0", Order = 3)] double AnnualLossKWh);
    }
}
