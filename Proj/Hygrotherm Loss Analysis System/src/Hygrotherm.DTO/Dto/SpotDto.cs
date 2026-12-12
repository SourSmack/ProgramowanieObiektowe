using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

/// <summary>Punkt pomiarowy w przestrzeni pokoju.</summary>
public record SpotDto(
    [property: DisplayColumn("Pokój", Order = 0)] string RoomName,
    [property: DisplayColumn("X", Format = "F1", Order = 1)] double X,
    [property: DisplayColumn("Y", Format = "F1", Order = 2)] double Y,
    [property: DisplayColumn("Z", Format = "F1", Order = 3)] double Z,
    [property: DisplayColumn("°C", Format = "F1", Order = 4)] double TemperatureC,
    [property: DisplayColumn("RH %", Format = "F0", Order = 5)] double RelativeHumidity,
    [property: DisplayColumn("Kiedy", Format = "MM-dd HH:mm", Order = 6)] DateTime Timestamp);
