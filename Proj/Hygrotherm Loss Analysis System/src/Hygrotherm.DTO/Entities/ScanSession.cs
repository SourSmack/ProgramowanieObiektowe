using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Entities;

/// <summary>Jeden przelot drona nad pokojem: siatka punktów pomiarowych co <see cref="GridStepM"/>.</summary>
public class ScanSession : EntityBase
{
    public int DroneId { get; set; }
    public Drone? Drone { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public DateTime StartedAt { get; set; }

    [DisplayColumn("Czas", Format = "HH:mm:ss", Order = 5)]
    public DateTime FinishedAt { get; set; }

    public double GridStepM { get; set; }

    public ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();

    // --- wyliczone ---

    [DisplayColumn("Pokój", Order = 0)]
    public string RoomName => Room?.Name ?? $"Pokój {RoomId}";

    [DisplayColumn("Punkty", Order = 1)]
    public int PointCount => Measurements.Count;

    [DisplayColumn("Min °C", Format = "F1", Order = 2)]
    public double MinTemperatureC => Of(m => m.TemperatureC, Enumerable.Min);

    [DisplayColumn("Max °C", Format = "F1", Order = 3)]
    public double MaxTemperatureC => Of(m => m.TemperatureC, Enumerable.Max);

    [DisplayColumn("Max RH %", Format = "F0", Order = 4)]
    public double MaxHumidity => Of(m => m.RelativeHumidity, Enumerable.Max);

    public double AvgTemperatureC => Of(m => m.TemperatureC, Enumerable.Average);
    public double AvgHumidity => Of(m => m.RelativeHumidity, Enumerable.Average);

    private double Of(Func<Measurement, double> selector, Func<IEnumerable<double>, double> aggregate) =>
        Measurements.Count > 0 ? aggregate(Measurements.Select(selector)) : double.NaN;
}
