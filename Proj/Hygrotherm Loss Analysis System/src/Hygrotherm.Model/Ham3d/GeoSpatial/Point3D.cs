namespace Hygrotherm.Model.Spatial;

/// <summary>Punkt w lokalnym układzie współrzędnych pokoju (metry).</summary>
public readonly record struct Point3D(double X, double Y, double Z)
{
    public static Point3D Origin => new(0, 0, 0);

    public override string ToString() => $"({X:F1}; {Y:F1}; {Z:F1})";
}
