using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.DAL.Seed;

namespace Hygrotherm.DAL.Brokers;

public class BuildingDataBrokerFactory(int seedDays = SampleData.DefaultDays) : IBuildingDataBrokerFactory
{
    public IBuildingDataBroker Create(DataSourceKind kind) => kind switch
    {
        DataSourceKind.LocalSqlite or DataSourceKind.InMemory => new EfBuildingDataBroker(seedDays),
        DataSourceKind.ExternalApi => new ExternalApiBuildingDataBroker(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
    };
}
