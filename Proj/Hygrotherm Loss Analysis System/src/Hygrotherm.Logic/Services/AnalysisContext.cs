using Hygrotherm.Logic.Domain;
using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.Logic.Services;

/// <summary>
/// Dane wspólne dla budowniczych sekcji raportu. Próbki są ładowane leniwie i tylko raz,
/// więc sekcje liczone w całości w bazie (np. same wykresy) w ogóle ich nie pobierają.
/// </summary>
public class AnalysisContext(Building building, IQueryable<Measurement> query)
{
    private House? _house;

    public Building Building { get; } = building;
    public IQueryable<Measurement> Query { get; } = query;

    public async Task<House> GetHouseAsync(CancellationToken ct = default)
    {
        if (_house is not null)
            return _house;

        var rows = await Query
            .Select(m => new { m.ScanSession!.RoomId, m.Position, m.Timestamp, m.TemperatureC, m.RelativeHumidity })
            .ToListAsync(ct);

        var byRoom = rows.ToLookup(r => r.RoomId, r => new HygroSample(r.Position, r.Timestamp, r.TemperatureC, r.RelativeHumidity));

        var rooms = Building.Rooms
            .OrderBy(r => r.Floor).ThenBy(r => r.Id)
            .Select(r => new HygrothermalRoom(r.Id, r.Name, r.Floor, r.Bounds, r.TargetTemperatureC, byRoom[r.Id]));

        return _house = new House(Building.Id, Building.Name, Building.Location, rooms);
    }
}
