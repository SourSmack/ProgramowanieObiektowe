namespace Hygrotherm.Model.Ham3d.GeoSpatial;

/// <summary>Punkt w lokalnym układzie współrzędnych pokoju (metry).</summary>
public readonly record struct Point3D
{
    // Konstruktor bezparametrowy jest potrzebny EF Core dla zagnieżdżonych typów złożonych.
    public Point3D() { }

    public Point3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }

    public static Point3D Origin => new(0, 0, 0);

    public double DistanceTo(Point3D other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        var dz = Z - other.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public void Deconstruct(out double x, out double y, out double z) => (x, y, z) = (X, Y, Z);

    public override string ToString() => $"({X:F1}; {Y:F1}; {Z:F1})";
}
