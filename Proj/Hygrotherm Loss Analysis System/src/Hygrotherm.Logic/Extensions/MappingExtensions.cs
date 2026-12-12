using Hygrotherm.DTO.Dto;
using Hygrotherm.Logic.Domain;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.Logic.Extensions;

/// <summary>Ostatni stan pokoju: średnia z ostatniego przelotu drona.</summary>
public record RoomSnapshot(int RoomId, double TemperatureC, double Humidity, DateTime ScannedAt);

/// <summary>Mapowanie encji na DTO (Model → DTO).</summary>
public static class MappingExtensions
{
    public static BuildingSummaryDto ToSummaryDto(this Building building) =>
        new(building.Id, building.Name, building.Address, building.Rooms.Count);

    public static BuildingDto ToDto(this Building building, IReadOnlyDictionary<int, RoomSnapshot> snapshots)
    {
        var rooms = building.Rooms
            .OrderBy(r => r.Floor).ThenBy(r => r.Id)
            .Select(r => r.ToDto(snapshots.GetValueOrDefault(r.Id)))
            .ToList();

        var withData = snapshots.Values.ToList();
        return new BuildingDto(
            building.Id, building.Name, building.Address, building.Rooms.Count,
            building.Floors, building.YearBuilt, building.HeatedAreaM2, building.Location.ToString(),
            rooms,
            withData.Count > 0 ? withData.Average(s => s.TemperatureC) : null,
            withData.Count > 0 ? withData.Average(s => s.Humidity) : null);
    }

    public static RoomDto ToDto(this Room room, RoomSnapshot? snapshot = null) =>
        new(room.Id, room.Name, room.Floor, room.Bounds.Volume, room.TargetTemperatureC,
            snapshot?.TemperatureC, snapshot?.Humidity, snapshot?.ScannedAt);

    public static HygroSample ToSample(this Measurement m) =>
        new(m.Position, m.Timestamp, m.TemperatureC, m.RelativeHumidity);

    public static SpotDto ToSpotDto(this HygroSample s, string roomName) =>
        new(roomName, s.Position.X, s.Position.Y, s.Position.Z, s.TemperatureC, s.RelativeHumidity, s.Timestamp);

    public static ScanResultDto ToScanResultDto(this ScanSession scan) =>
        new(scan.Room?.Name ?? $"Pokój {scan.RoomId}",
            scan.Measurements.Count,
            scan.Measurements.Min(m => m.TemperatureC),
            scan.Measurements.Max(m => m.TemperatureC),
            scan.Measurements.Max(m => m.RelativeHumidity),
            scan.FinishedAt);
}
