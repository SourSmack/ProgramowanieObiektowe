using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

public record RoomRankingDto(
    [property: DisplayColumn("#", Order = 0)] int Position,
    [property: DisplayColumn("Budynek", Order = 1)] string BuildingName,
    [property: DisplayColumn("Pokój", Order = 2)] string RoomName,
    [property: DisplayColumn("Śr. °C", Format = "F1", Order = 3)] double AvgTemperatureC,
    [property: DisplayColumn("Śr. RH %", Format = "F0", Order = 4)] double AvgHumidity);
