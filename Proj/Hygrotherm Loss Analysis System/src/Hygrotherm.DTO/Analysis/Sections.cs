using Hygrotherm.DTO.Attributes;
using Hygrotherm.DTO.Dto;

namespace Hygrotherm.DTO.Analysis;

public record StatisticsSection(
    IReadOnlyList<RoomStatsDto> PerRoom,
    IReadOnlyList<FloorStatsDto> PerFloor,
    double MedianTemperatureC,
    double TemperatureStdDev,
    double MedianHumidity);

public record ExtremesSection(SpotDto Hottest, SpotDto Coldest, SpotDto Driest, SpotDto Wettest);

public record ChartPoint(string Label, double Value);

public record ChartSeries(string Title, string Unit, IReadOnlyList<ChartPoint> Points);

public record ChartsSection(IReadOnlyList<ChartSeries> Series);

public record RoomRiskDto(
    [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 1)] double MaxHumidity,
    [property: DisplayColumn("Min zapas do p. rosy K", Format = "F1", Order = 2)] double MinDewPointMargin,
    [property: DisplayColumn("Ryzykowne pomiary %", Format = "F0", Order = 3)] double RiskySharePercent);

public record MoldRiskSection(IReadOnlyList<RoomRiskDto> RiskyRooms, int RiskySampleCount, int TotalSampleCount);

public record RoomLossDto(
    [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
    [property: DisplayColumn("Niedogrzanie K", Format = "F1", Order = 1)] double DeficitK,
    [property: DisplayColumn("Rozrzut w pokoju K", Format = "F1", Order = 2)] double SpreadK,
    [property: DisplayColumn("Strata kWh/rok", Format = "F0", Order = 3)] double AnnualLossKWh);

public record LossSection(
    IReadOnlyList<RoomLossDto> PerRoom,
    double EstimatedAnnualLossKWh,
    double EstimatedAnnualCostPln,
    double PotentialSavingsPln);
