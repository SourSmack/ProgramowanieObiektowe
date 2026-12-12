using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

/// <summary>Statystyki pokoju (wynik GroupBy po pokoju).</summary>
public record RoomStatsDto(
    [property: DisplayColumn("Id", Order = 0)] int RoomId,
    [property: DisplayColumn("Pokój", Order = 1)] string RoomName,
    [property: DisplayColumn("Piętro", Order = 2)] int Floor,
    [property: DisplayColumn("Śr. °C", Format = "F1", Order = 3)] double AvgTemperatureC,
    [property: DisplayColumn("Min °C", Format = "F1", Order = 4)] double MinTemperatureC,
    [property: DisplayColumn("Max °C", Format = "F1", Order = 5)] double MaxTemperatureC,
    [property: DisplayColumn("Śr. RH %", Format = "F0", Order = 6)] double AvgHumidity,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 7)] double MaxHumidity,
    [property: DisplayColumn("Pomiary", Order = 8)] int Count);

/// <summary>Statystyki piętra (wynik GroupBy po piętrze).</summary>
public record FloorStatsDto(
    [property: DisplayColumn("Piętro", Order = 0)] int Floor,
    [property: DisplayColumn("Pokoje", Order = 1)] int RoomCount,
    [property: DisplayColumn("Śr. °C", Format = "F1", Order = 2)] double AvgTemperatureC,
    [property: DisplayColumn("Śr. RH %", Format = "F0", Order = 3)] double AvgHumidity,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 4)] double MaxHumidity,
    [property: DisplayColumn("Pomiary", Order = 5)] int Count);

/// <summary>Profil dobowy (wynik GroupBy po godzinie).</summary>
public record HourlyProfileDto(int Hour, double AvgTemperatureC, double AvgHumidity, int Count);

/// <summary>Trend dzienny (wynik GroupBy po dacie).</summary>
public record DailyStatsDto(DateTime Day, double AvgTemperatureC, double MinTemperatureC, double AvgHumidity, int Count);
