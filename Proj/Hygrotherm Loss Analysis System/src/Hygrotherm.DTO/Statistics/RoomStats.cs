using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Statistics;

/// <summary>Statystyki pokoju (wynik GroupBy po pokoju).</summary>
public record RoomStats(
    [property: DisplayColumn("Id", Order = 0)] int RoomId,
    [property: DisplayColumn("Pokój", Order = 1)] string RoomName,
    [property: DisplayColumn("Piętro", Order = 2)] int Floor,
    [property: DisplayColumn("Śr. °C", Format = "F1", Order = 3)] double AvgTemperatureC,
    [property: DisplayColumn("Min °C", Format = "F1", Order = 4)] double MinTemperatureC,
    [property: DisplayColumn("Max °C", Format = "F1", Order = 5)] double MaxTemperatureC,
    [property: DisplayColumn("Śr. RH %", Format = "F0", Order = 6)] double AvgHumidity,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 7)] double MaxHumidity,
    [property: DisplayColumn("Pomiary", Order = 8)] int Count);
