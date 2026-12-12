namespace Hygrotherm.DTO.Dto;

/// <summary>Budynek z pokojami i ostatnimi odczytami. Nadal lekki: bez analiz.</summary>
public record BuildingDto(
    int Id,
    string Name,
    string Address,
    int RoomCount,
    int Floors,
    int YearBuilt,
    double HeatedAreaM2,
    string Location,
    IReadOnlyList<RoomDto> Rooms,
    double? CurrentAvgTemperature,
    double? CurrentAvgHumidity) : BuildingSummaryDto(Id, Name, Address, RoomCount);
