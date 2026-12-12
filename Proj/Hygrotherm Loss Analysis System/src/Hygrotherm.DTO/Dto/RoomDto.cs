using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

/// <summary>Pokój z ostatnim zmierzonym stanem (średnia z ostatniego przelotu drona).</summary>
public record RoomDto(
    [property: DisplayColumn("Id", Order = 0)] int Id,
    [property: DisplayColumn("Pokój", Order = 1)] string Name,
    [property: DisplayColumn("Piętro", Order = 2)] int Floor,
    [property: DisplayColumn("Kubatura m³", Format = "F1", Order = 3)] double VolumeM3,
    [property: DisplayColumn("Cel °C", Format = "F1", Order = 4)] double TargetTemperatureC,
    [property: DisplayColumn("Ostatnio °C", Format = "F1", Order = 5)] double? LastTemperatureC,
    [property: DisplayColumn("Ostatnio RH %", Format = "F0", Order = 6)] double? LastHumidity,
    [property: DisplayColumn("Ostatni skan", Format = "yyyy-MM-dd HH:mm", Order = 7)] DateTime? LastScanAt);
