namespace Hygrotherm.Model.Core;

/// <summary>Generyczny budynek złożony z pokoi dowolnego typu.</summary>
public interface IBuilding<TRoom>
{
    int Id { get; }
    string Name { get; }

    IReadOnlyList<TRoom> GetRooms();
    TRoom? GetRoom(int id);
}
