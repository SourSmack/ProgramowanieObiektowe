namespace Hygrotherm.Model.Ham3d.GeoSpatial;

/// <summary>Prostopadłościan opisujący pokój w jego lokalnym układzie współrzędnych.</summary>
public readonly record struct BoundingBox3D
{
    // Konstruktor bezparametrowy jest potrzebny EF Core dla zagnieżdżonych typów złożonych.
    public BoundingBox3D() { }

    public BoundingBox3D(Point3D min, Point3D max)
    {
        Min = min;
        Max = max;
    }

    public Point3D Min { get; init; }
    public Point3D Max { get; init; }

    public double SizeX => Max.X - Min.X;
    public double SizeY => Max.Y - Min.Y;
    public double SizeZ => Max.Z - Min.Z;

    public double FloorArea => SizeX * SizeY;
    public double Volume => FloorArea * SizeZ;

    public Point3D Center => new((Min.X + Max.X) / 2, (Min.Y + Max.Y) / 2, (Min.Z + Max.Z) / 2);

    public bool Contains(Point3D p) =>
        p.X >= Min.X && p.X <= Max.X &&
        p.Y >= Min.Y && p.Y <= Max.Y &&
        p.Z >= Min.Z && p.Z <= Max.Z;

    /// <summary>Pokój o wymiarach w metrach, zaczepiony w początku układu.</summary>
    public static BoundingBox3D FromSize(double x, double y, double z) => new(Point3D.Origin, new Point3D(x, y, z));
}
