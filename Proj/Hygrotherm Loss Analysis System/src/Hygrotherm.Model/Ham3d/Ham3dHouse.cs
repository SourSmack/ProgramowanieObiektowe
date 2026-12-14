using System.Text;
using Hygrotherm.Model.Core;
using Hygrotherm.Model.Ham3d.EnvironmentalMeasurements;
using Hygrotherm.Model.Ham3d.GeoSpatial;

namespace Hygrotherm.Model.Ham3d;

/// <summary>Budynek złożony z pokoi HAM (powiązanie TRoom = Ham3dRoom).</summary>
public class Ham3dHouse(int id, string name, GeoLocation location, IEnumerable<Ham3dRoom> rooms) : IBuilding<Ham3dRoom>
{
    private readonly List<Ham3dRoom> _rooms = rooms.ToList();

    public int Id { get; } = id;
    public string Name { get; } = name;
    public GeoLocation Location { get; } = location;

    public IReadOnlyList<Ham3dRoom> GetRooms() => _rooms;
    public Ham3dRoom? GetRoom(int id) => _rooms.FirstOrDefault(r => r.Id == id);

    public IEnumerable<HamSample> AllSamples => _rooms.SelectMany(r => r.Samples);

    public override string ToString()
    {
        var sb = new StringBuilder($"{Name} [{Location}], pokoje: {_rooms.Count}");
        foreach (var room in _rooms)
            sb.AppendLine().Append($"  - {room.Name} (piętro {room.Floor}, próbek: {room.Samples.Count})");
        return sb.ToString();
    }
}
