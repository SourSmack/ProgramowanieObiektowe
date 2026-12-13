using Hygrotherm.Model.Ham3d;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.Model.Ham3d.GeoSpatial;
using Microsoft.EntityFrameworkCore;
using Hygrotherm.DTO.Entities;

namespace Hygrotherm.Logic.Analysis;

// Dane wspólne dla budowniczych sekcji raportu. Próbki są ładowane leniwie i tylko raz,
// więc sekcje liczone w całości w bazie (np. same wykresy) w ogóle ich nie pobierają.
public class AnalysisContext(Building building, IQueryable<Measurement> query)
{
    private Ham3dHouse? _house;

    public Building Building { get; } = building;
    public IQueryable<Measurement> Query { get; } = query;

    public async Task<Ham3dHouse> GetHouseAsync(CancellationToken ct = default)
    {
        if (_house is not null)
            return _house;

        // encja Measurement zawiera próbkę HamSample: EF buduje ją z wiersza, a pokój dostaje ten sam obiekt
        var rows = await Query
            .AsNoTracking()
            .Select(m => new { m.ScanSession!.RoomId, m.Sample })
            .ToListAsync(ct);

        var byRoom = rows.ToLookup(r => r.RoomId, r => r.Sample);

        var rooms = Building.Rooms
            .OrderBy(r => r.Floor).ThenBy(r => r.Id)
            .Select(r => new Ham3dRoom(r.Id, r.Name, r.Floor, r.Bounds, r.TargetTemperatureC, byRoom[r.Id]));

        return _house = new Ham3dHouse(Building.Id, Building.Name, Building.Location, rooms);
    }
}
