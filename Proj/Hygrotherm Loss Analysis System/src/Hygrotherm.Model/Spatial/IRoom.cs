namespace Hygrotherm.Model.Spatial;

/// <summary>
/// Generyczny pokój z próbkami przestrzennymi. Selektor <c>Func&lt;TSample,double&gt;</c>
/// zastępuje wariadyczne "Args..." ze szkicu, więc ten sam kontrakt obsłuży temperaturę,
/// wilgotność albo dowolną inną wielkość.
/// </summary>
public interface IRoom<TSample> where TSample : ISpatialSample
{
    int Id { get; }
    string Name { get; }
    BoundingBox3D Bounds { get; }
    IReadOnlyList<TSample> Samples { get; }

    TSample Highest(Func<TSample, double> selector);
    TSample Lowest(Func<TSample, double> selector);
    double Median(Func<TSample, double> selector);
    IEnumerable<TSample> Get(Point3D point, double radius);
}
