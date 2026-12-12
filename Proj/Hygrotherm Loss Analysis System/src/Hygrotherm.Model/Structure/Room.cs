using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Model.Structure;

public class Room : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public int Floor { get; set; }
    public BoundingBox3D Bounds { get; set; }
    public double TargetTemperatureC { get; set; } = 21.0;

    public int BuildingId { get; set; }
    public Building? Building { get; set; }

    public ICollection<ScanSession> Scans { get; set; } = new List<ScanSession>();
}
