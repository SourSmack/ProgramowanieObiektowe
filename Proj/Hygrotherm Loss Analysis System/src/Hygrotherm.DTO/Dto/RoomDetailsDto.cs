namespace Hygrotherm.DTO.Dto;

/// <summary>Szczegóły pokoju: punkty ostatniego skanu, z których UI rysuje mapę cieplną.</summary>
public record RoomDetailsDto(
    RoomDto Room,
    int BuildingId,
    string BuildingName,
    double SizeX,
    double SizeY,
    double SizeZ,
    IReadOnlyList<SpotDto> LatestScan);
