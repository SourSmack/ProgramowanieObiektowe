using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Model.Structure;

/// <summary>Pojedynczy pomiar drona w punkcie XYZ pokoju.</summary>
public class Measurement : EntityBase
{
    public int ScanSessionId { get; set; }
    public ScanSession? ScanSession { get; set; }

    public DateTime Timestamp { get; set; }
    public double TemperatureC { get; set; }
    public double RelativeHumidity { get; set; }
    public Point3D Position { get; set; }
}
