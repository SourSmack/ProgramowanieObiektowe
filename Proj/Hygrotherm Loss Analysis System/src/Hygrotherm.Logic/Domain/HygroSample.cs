using Hygrotherm.Model.Spatial;

namespace Hygrotherm.Logic.Domain;

/// <summary>Próbka higrotermiczna: temperatura i wilgotność w punkcie XYZ.</summary>
public record HygroSample(Point3D Position, DateTime Timestamp, double TemperatureC, double RelativeHumidity) : ISpatialSample;
