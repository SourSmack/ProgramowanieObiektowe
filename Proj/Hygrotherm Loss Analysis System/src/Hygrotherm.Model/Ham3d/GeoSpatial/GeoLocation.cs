namespace Hygrotherm.Model.Ham3d.GeoSpatial;

/// <summary>Położenie budynku na mapie (WGS84).</summary>
public readonly record struct GeoLocation(double Latitude, double Longitude)
{
    public override string ToString() => $"{Latitude:F5}, {Longitude:F5}";
}
