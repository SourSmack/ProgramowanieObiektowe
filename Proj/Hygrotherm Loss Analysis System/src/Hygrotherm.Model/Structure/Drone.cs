namespace Hygrotherm.Model.Structure;

/// <summary>Dron pomiarowy: jedyne źródło danych w systemie.</summary>
public class Drone : EntityBase
{
    public string SerialNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    public ICollection<ScanSession> Scans { get; set; } = new List<ScanSession>();
}
