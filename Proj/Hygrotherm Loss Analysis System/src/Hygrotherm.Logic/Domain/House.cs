using System.Text;
using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Logic.Domain;

/// <summary>Budynek złożony z pokoi higrotermicznych (powiązanie TRoom = HygrothermalRoom).</summary>
public class House(int id, string name, GeoLocation location, IEnumerable<HygrothermalRoom> rooms) : IBuilding<HygrothermalRoom>
{
    private readonly List<HygrothermalRoom> _rooms = rooms.ToList();

    public int Id { get; } = id;
    public string Name { get; } = name;
    public GeoLocation Location { get; } = location;

    public IReadOnlyList<HygrothermalRoom> GetRooms() => _rooms;
    public HygrothermalRoom? GetRoom(int id) => _rooms.FirstOrDefault(r => r.Id == id);

    public IEnumerable<HygroSample> AllSamples => _rooms.SelectMany(r => r.Samples);

    public override string ToString()
    {
        var sb = new StringBuilder($"{Name} [{Location}], pokoje: {_rooms.Count}");
        foreach (var room in _rooms)
            sb.AppendLine().Append($"  - {room.Name} (piętro {room.Floor}, próbek: {room.Samples.Count})");
        return sb.ToString();
    }
}
