using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Statistics;

/// <summary>Statystyki piętra (wynik GroupBy po piętrze).</summary>
public record FloorStats(
    [property: DisplayColumn("Piętro", Order = 0)] int Floor,
    [property: DisplayColumn("Pokoje", Order = 1)] int RoomCount,
    [property: DisplayColumn("Śr. °C", Format = "F1", Order = 2)] double AvgTemperatureC,
    [property: DisplayColumn("Śr. RH %", Format = "F0", Order = 3)] double AvgHumidity,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 4)] double MaxHumidity,
    [property: DisplayColumn("Pomiary", Order = 5)] int Count);
