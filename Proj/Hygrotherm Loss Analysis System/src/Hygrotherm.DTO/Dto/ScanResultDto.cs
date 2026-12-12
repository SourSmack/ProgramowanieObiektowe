using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

/// <summary>Podsumowanie przelotu drona po zapisaniu go w bazie.</summary>
public record ScanResultDto(
    [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
    [property: DisplayColumn("Punkty", Order = 1)] int PointCount,
    [property: DisplayColumn("Min °C", Format = "F1", Order = 2)] double MinTemperatureC,
    [property: DisplayColumn("Max °C", Format = "F1", Order = 3)] double MaxTemperatureC,
    [property: DisplayColumn("Max RH %", Format = "F0", Order = 4)] double MaxHumidity,
    [property: DisplayColumn("Czas", Format = "HH:mm:ss", Order = 5)] DateTime FinishedAt);
