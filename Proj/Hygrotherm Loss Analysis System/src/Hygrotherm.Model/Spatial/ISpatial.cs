namespace Hygrotherm.Model.Spatial;

/// <summary>Obiekt, który ma położenie w przestrzeni pokoju.</summary>
public interface ISpatial
{
    Point3D Position { get; }
}
