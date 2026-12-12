using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Model.Structure;

public class Building : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public GeoLocation Location { get; set; }
    public int Floors { get; set; }
    public int YearBuilt { get; set; }
    public double HeatedAreaM2 { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
