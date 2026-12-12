namespace Hygrotherm.Model.Structure;

/// <summary>Jeden przelot drona nad pokojem: siatka punktów pomiarowych co <see cref="GridStepM"/>.</summary>
public class ScanSession : EntityBase
{
    public int DroneId { get; set; }
    public Drone? Drone { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public DateTime StartedAt { get; set; }
    public DateTime FinishedAt { get; set; }
    public double GridStepM { get; set; }

    public ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();
}
