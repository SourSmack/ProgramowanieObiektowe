using Hygrotherm.DTO.Attributes;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.DTO.Entities;

/// <summary>
/// Pokój. NIE trzyma wszystkich pomiarów: Logic dołącza do <see cref="Scans"/> tylko ostatni skan,
/// z którego pokój sam liczy ostatni odczyt.
/// </summary>
public class Room : EntityBase
{
    [DisplayColumn("Id", Order = 0)]
    public override int Id { get; set; }

    [DisplayColumn("Pokój", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [DisplayColumn("Piętro", Order = 2)]
    public int Floor { get; set; }

    public BoundingBox3D Bounds { get; set; }

    [DisplayColumn("Cel °C", Format = "F1", Order = 4)]
    public double TargetTemperatureC { get; set; } = 21.0;

    public int BuildingId { get; set; }
    public Building? Building { get; set; }

    public ICollection<ScanSession> Scans { get; set; } = new List<ScanSession>();

    // --- wyliczone ---

    [DisplayColumn("Kubatura m³", Format = "F1", Order = 3)]
    public double VolumeM3 => Bounds.Volume;

    public ScanSession? LatestScan => Scans.Where(s => s.Measurements.Count > 0).MaxBy(s => s.FinishedAt);

    [DisplayColumn("Ostatnio °C", Format = "F1", Order = 5)]
    public double? LastTemperatureC => LatestScan?.AvgTemperatureC;

    [DisplayColumn("Ostatnio RH %", Format = "F0", Order = 6)]
    public double? LastHumidity => LatestScan?.AvgHumidity;

    [DisplayColumn("Ostatni skan", Format = "yyyy-MM-dd HH:mm", Order = 7)]
    public DateTime? LastScanAt => LatestScan?.FinishedAt;
}
