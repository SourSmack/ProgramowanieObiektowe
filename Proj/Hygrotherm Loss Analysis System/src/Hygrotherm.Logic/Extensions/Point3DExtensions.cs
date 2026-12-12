using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Logic.Extensions;

public static class Point3DExtensions
{
    public static double DistanceTo(this Point3D a, Point3D b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        var dz = a.Z - b.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}
