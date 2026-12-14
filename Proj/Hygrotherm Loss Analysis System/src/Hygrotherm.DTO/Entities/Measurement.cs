using Hygrotherm.DTO.Attributes;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;

namespace Hygrotherm.DTO.Entities;

/// <summary>
/// Pojedynczy pomiar drona. Kompozycja zamiast interfejsu: encja ZAWIERA próbkę modułu Ham3d
/// (<see cref="Sample"/>, typ złożony EF), więc Ham3dRoom dostaje ten sam obiekt, który EF zbudował z wiersza.
/// </summary>
public class Measurement : EntityBase
{
    public int ScanSessionId { get; set; }
    public ScanSession? ScanSession { get; set; }

    public HamSample Sample { get; set; } = new();

    // --- wyliczone (skróty do tabel; w zapytaniach LINQ używaj Sample.*) ---

    [DisplayColumn("X", Format = "F1", Order = 0)]
    public double X => Sample.Position.X;

    [DisplayColumn("Y", Format = "F1", Order = 1)]
    public double Y => Sample.Position.Y;

    [DisplayColumn("Z", Format = "F1", Order = 2)]
    public double Z => Sample.Position.Z;

    [DisplayColumn("°C", Format = "F1", Order = 3)]
    public double TemperatureC => Sample.Metric.TemperatureC;

    [DisplayColumn("RH %", Format = "F0", Order = 4)]
    public double RelativeHumidity => Sample.Metric.RelativeHumidity;

    [DisplayColumn("Kiedy", Format = "MM-dd HH:mm", Order = 5)]
    public DateTime Timestamp => Sample.Timestamp;
}
