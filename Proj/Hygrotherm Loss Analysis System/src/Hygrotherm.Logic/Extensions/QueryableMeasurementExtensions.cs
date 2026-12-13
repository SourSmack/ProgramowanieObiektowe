using Hygrotherm.DTO.Entities;


namespace Hygrotherm.Logic.Extensions;

// Filtry na IQueryable: EF tłumaczy je na WHERE w SQL.
public static class QueryableMeasurementExtensions
{
    public static IQueryable<Measurement> ForBuilding(this IQueryable<Measurement> query, int buildingId) =>
        query.Where(m => m.ScanSession!.Room!.BuildingId == buildingId);

    public static IQueryable<Measurement> ForRoom(this IQueryable<Measurement> query, int? roomId) =>
        roomId is null ? query : query.Where(m => m.ScanSession!.RoomId == roomId);

    public static IQueryable<Measurement> InPeriod(this IQueryable<Measurement> query, DateTime? from, DateTime? to)
    {
        if (from is not null) query = query.Where(m => m.Sample.Timestamp >= from);
        if (to is not null) query = query.Where(m => m.Sample.Timestamp <= to);
        return query;
    }
}
