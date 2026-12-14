using Hygrotherm.DTO.Attributes;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.DTO.Entities;

/// <summary>Budynek. Wyliczone właściwości (bez settera) nie trafiają do bazy.</summary>
public class Building : EntityBase
{
    [DisplayColumn("Id", Order = 0)]
    public override int Id { get; set; }

    [DisplayColumn("Nazwa", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [DisplayColumn("Adres", Order = 2)]
    public string Address { get; set; } = string.Empty;

    public GeoLocation Location { get; set; }
    public int Floors { get; set; }
    public int YearBuilt { get; set; }
    public double HeatedAreaM2 { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();

    // --- wyliczone ---

    [DisplayColumn("Pokoje", Order = 3)]
    public int RoomCount => Rooms.Count;

    /// <summary>Średnia z ostatnich odczytów pokoi (tylko pokoje z załadowanym skanem).</summary>
    public double? CurrentAvgTemperature => AverageOf(r => r.LastTemperatureC);

    public double? CurrentAvgHumidity => AverageOf(r => r.LastHumidity);

    private double? AverageOf(Func<Room, double?> selector)
    {
        var values = Rooms.Select(selector).OfType<double>().ToList();
        return values.Count > 0 ? values.Average() : null;
    }
}
