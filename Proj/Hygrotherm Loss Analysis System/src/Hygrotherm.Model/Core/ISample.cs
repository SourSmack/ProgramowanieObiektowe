namespace Hygrotherm.Model.Spatial;

/// <summary>Próbka zmierzona w konkretnym miejscu i czasie.</summary>
public interface ISpatialSample : ISpatial
{
    DateTime Timestamp { get; }
}
